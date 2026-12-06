using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using SideGigPh.Contracts;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Api;
using SideGigPh.Tests.TestSupport;

namespace SideGigPh.Tests.Unit.Adapters;

/// <summary>
/// The app's HTTP layer (<c>Services/Api/</c>) against a pretend API. It must send the sign-in token, turn every
/// server answer into what the pages expect (phone taken, photo taken…), show "nothing" instead of
/// crashing when offline, and not ask the server again for data it read moments ago (battery and data cost).
/// </summary>
public class ApiAdapterTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 13, 8, 0, 0, TimeSpan.Zero);

    private static string Json<T>(T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> type) => JsonSerializer.Serialize(value, type);

    private static ListingDto ListingDto(string id = "pro-1") => new(
        id, "Maria", "+639171234567", "aircon", "rizal", ["aircon-cleaning"], ["taytay"], "1-3", 450, null, [], null);

    private static string Error(string code) => Json(new ApiError(code), ApiJson.Default.ApiError);

    // --- Listings ---------------------------------------------------------------

    private const string FirstPage = "GET search/professionals?categoryId=aircon&skip=0&take=4";

    private static ProfessionalSearchQuery Query(string? areaId = null, string? cityId = null) => new("aircon", areaId, null, cityId, null);

    private static string Page(params SearchHitDto[] hits) =>
        Json(new SearchPageDto([.. hits], hits.Count(h => h.ServesTown), hits.Count(h => !h.ServesTown), false), ApiJson.Default.SearchPageDto);

    private static SearchHitDto Hit(string id = "pro-1", bool inTown = true) => new(ListingDto(id), true, inTown, true, false);

    [Fact]
    public async Task Search_SendsTheTokenAndTheWholeSearch_AndReadsOnePage()
    {
        var server = new StubServer();
        server.Answer("GET search/professionals?categoryId=aircon&areaId=rizal&serviceId=aircon-cleaning&cityId=taytay&budgetId=500-1000&skip=4&take=4",
            HttpStatusCode.OK, Page(Hit("pro-1"), Hit("pro-2", inTown: false)));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        var page = await repo.SearchAsync(new ProfessionalSearchQuery("aircon", "rizal", "aircon-cleaning", "taytay", "500-1000"), skip: 4);

        page.Count.Should().Be(2);
        page.Total.Should().Be(2);
        server.Requests.Single().Token.Should().Be($"token-for-{TestData.WorkerUid}");
    }

    [Fact]
    public async Task Search_LowestPriceFirst_SendsTheSort_AndAboveBudgetComesBack()
    {
        var server = new StubServer();
        server.Answer("GET search/professionals?categoryId=aircon&sort=price&skip=0&take=4", HttpStatusCode.OK,
            Page(new SearchHitDto(ListingDto(), true, true, false, AboveBudget: true)));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        var page = await repo.SearchAsync(new ProfessionalSearchQuery("aircon", null, null, null, null, Order: SearchOrder.LowestPrice), skip: 0);

        page.InTown.Single().AboveBudget.Should().BeTrue("over the budget still shows, only lower");
    }

    [Fact]
    public async Task Search_Again_WithinTheFreshWindow_MakesNoRequest_AndFillsTheListingCache()
    {
        var server = new StubServer();
        server.Answer(FirstPage, HttpStatusCode.OK, Page(Hit()));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        await repo.SearchAsync(Query(), 0);
        await repo.SearchAsync(Query(), 0);
        var profile = await repo.GetByIdAsync("pro-1");

        server.Requests.Should().ContainSingle("the second search and the profile come from memory");
        profile!.Id.Should().Be("pro-1");
    }

    [Fact]
    public async Task Search_NextPage_IsItsOwnRequest()
    {
        var server = new StubServer();
        server.Answer(FirstPage, HttpStatusCode.OK, Page(Hit()));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        await repo.SearchAsync(Query(), 0);
        await repo.SearchAsync(Query(), 4);

        server.CountOf("GET search/professionals?categoryId=aircon&skip=4&take=4").Should().Be(1);
    }

    [Fact]
    public async Task Search_Offline_ShowsNothingInsteadOfCrashing()
    {
        var server = new StubServer { Offline = true };
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.SearchAsync(Query(), 0)).Should().Be(SearchResult.Empty);
    }

    [Fact]
    public async Task Search_FailedRead_IsNotCached_SoTheNextTryAsksAgain()
    {
        var server = new StubServer();
        server.Answer(FirstPage, HttpStatusCode.InternalServerError, Error(ApiErrors.Exception));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.SearchAsync(Query(), 0)).Should().Be(SearchResult.Empty);
        await repo.SearchAsync(Query(), 0);

        server.CountOf(FirstPage).Should().Be(2);
    }

    [Fact]
    public async Task GetById_Missing_IsNull_AndNotCached()
    {
        var server = new StubServer();
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.GetByIdAsync("nobody")).Should().BeNull();
        (await repo.GetByIdAsync("nobody")).Should().BeNull();

        server.CountOf("GET professionals/nobody").Should().Be(2, "a listing may be published any moment");
    }

    [Fact]
    public async Task GetById_Found_IsCached()
    {
        var server = new StubServer();
        server.Answer("GET professionals/pro-1", HttpStatusCode.OK, Json(ListingDto(), ApiJson.Default.ListingDto));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.GetByIdAsync("pro-1")).Should().NotBeNull();
        await repo.GetByIdAsync("pro-1");

        server.CountOf("GET professionals/pro-1").Should().Be(1);
    }

    [Fact]
    public async Task OwnDraft_IsTheLiveListingWithPhotoIds_ReadFresh()
    {
        var server = new StubServer();
        var live = ListingDto() with
        {
            ProfilePhoto = new PhotoDto("p1", "https://x/p1.jpg"),
            WorkPhotos = [new PhotoDto("w2", "https://x/w2.jpg"), new PhotoDto("w1", "https://x/w1.jpg")],
            OtherWork = null,
        };
        server.Answer("GET professionals/pro-1", HttpStatusCode.OK, Json(live, ApiJson.Default.ListingDto));
        var repo = new ApiProfessionalProfileRepository(server.Client());
        await repo.GetByIdAsync("pro-1"); // kept, but the restore still asks the server

        var draft = (await repo.GetOwnDraftAsync("pro-1"))!;

        server.CountOf("GET professionals/pro-1").Should().Be(2);
        server.CountOf("GET professionals/me/references").Should().Be(0, "references were dropped: nothing more to read");
        draft.CategoryId.Should().Be("aircon");
        draft.AreaId.Should().Be("rizal");
        draft.ServiceIds.Should().Equal("aircon-cleaning");
        draft.CityIds.Should().Equal("taytay");
        draft.ExperienceId.Should().Be("1-3");
        draft.RatePesos.Should().Be(450);
        draft.ProfilePhotoId.Should().Be("p1");
        draft.WorkPhotoIds.Should().Equal("w2", "w1");
        draft.PublishedAt.Should().BeNull("the restore decides that, not the adapter");
    }

    [Fact]
    public async Task OwnDraft_NoListing_IsNull()
    {
        var server = new StubServer();
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.GetOwnDraftAsync("nobody")).Should().BeNull();
    }

    [Fact]
    public async Task OwnDraft_Offline_Throws_SoItNeverLooksLikeNoListing()
    {
        var repo = new ApiProfessionalProfileRepository(new StubServer { Offline = true }.Client());

        var read = () => repo.GetOwnDraftAsync("pro-1");

        (await read.Should().ThrowAsync<HttpRequestException>()).Which.StatusCode.Should().BeNull();
    }

    [Fact]
    public async Task Publish_Ok_IsPublished_AndClearsTheCaches()
    {
        var server = new StubServer();
        server.Answer(FirstPage, HttpStatusCode.OK, Page());
        server.Answer("PUT professionals/me", HttpStatusCode.OK, Json(ListingDto(), ApiJson.Default.ListingDto));
        var repo = new ApiProfessionalProfileRepository(server.Client());
        await repo.SearchAsync(Query(), 0);

        var result = await repo.PublishAsync(TestData.ReadyDraft().ToListing(TestData.WorkerUid));
        await repo.SearchAsync(Query(), 0);

        result.Should().Be(PublishResult.Published);
        server.CountOf(FirstPage).Should().Be(2, "a new listing must show in the next search");
        var sent = JsonSerializer.Deserialize(server.Requests.Single(r => r.Route == "PUT professionals/me").Body!, ApiJson.Default.PublishListingRequest)!;
        sent.CategoryId.Should().Be("aircon");
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict, ApiErrors.PhoneTaken, PublishResult.PhoneTaken)]
    [InlineData(HttpStatusCode.Conflict, ApiErrors.PhotoInUse, PublishResult.PhotoInUse)]
    [InlineData((HttpStatusCode)429, ApiErrors.TooManyRequests, PublishResult.TooManyTries)]
    [InlineData(HttpStatusCode.BadRequest, ApiErrors.SelfieRequired, PublishResult.SelfieNeeded)]
    public async Task Publish_Refused_TellsThePageWhy(HttpStatusCode status, string code, PublishResult expected)
    {
        var server = new StubServer();
        server.Answer("PUT professionals/me", status, Error(code));
        var repo = new ApiProfessionalProfileRepository(server.Client());

        (await repo.PublishAsync(TestData.ReadyDraft().ToListing())).Should().Be(expected);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, "{\"error\":\"invalid-cityIds\"}")]
    [InlineData(HttpStatusCode.Conflict, "not json")]
    [InlineData(HttpStatusCode.Forbidden, "{\"error\":\"phone-required\"}")]
    public async Task Publish_OtherRefusals_Throw_SoThePageSaysItDidNotPublish(HttpStatusCode status, string body)
    {
        var server = new StubServer();
        server.Answer("PUT professionals/me", status, body);
        var repo = new ApiProfessionalProfileRepository(server.Client());

        var publish = () => repo.PublishAsync(TestData.ReadyDraft().ToListing());

        (await publish.Should().ThrowAsync<HttpRequestException>()).Which.StatusCode.Should().Be(status);
    }

    [Fact]
    public async Task Remove_DeletesTheCallersListing()
    {
        var server = new StubServer();
        server.Answer("DELETE professionals/me", HttpStatusCode.NoContent);
        var repo = new ApiProfessionalProfileRepository(server.Client());

        await repo.RemoveAsync(TestData.WorkerUid);

        server.Requests.Should().ContainSingle().Which.Route.Should().Be("DELETE professionals/me");
    }

    // --- Photos -------------------------------------------------------------------

    private static ApiPhotoStore Photos(StubServer server) => new(server.Client(), server.Options, NullLogger<ApiPhotoStore>.Instance);

    [Fact]
    public async Task PhotoUpload_ReturnsTheServersId_AndShowsItsUrl()
    {
        var server = new StubServer();
        var id = TestData.PhotoId(7);
        server.Answer("POST photos", HttpStatusCode.OK, Json(new PhotoDto(id, "https://blob/photos/x.jpg"), ApiJson.Default.PhotoDto));
        var photos = Photos(server);

        (await photos.SaveAsync([1, 2, 3])).Should().Be(id);
        (await photos.GetUrlAsync(id)).Should().Be("https://blob/photos/x.jpg");
        (await photos.GetUrlAsync("other")).Should().Be($"{FakePhotoStore.BaseUrl}other.jpg", "older photos show from the public container");
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "{}")]
    [InlineData(HttpStatusCode.TooManyRequests, "{}")]
    [InlineData(HttpStatusCode.Unauthorized, "{}")]
    [InlineData(HttpStatusCode.OK, "null")]
    [InlineData(HttpStatusCode.OK, "{broken")]
    public async Task PhotoUpload_ServerProblem_IsAServerError_NotNoInternet(HttpStatusCode status, string body)
    {
        var server = new StubServer();
        server.Answer("POST photos", status, body);

        var upload = () => Photos(server).SaveAsync([1]);

        (await upload.Should().ThrowAsync<PhotoStoreException>()).Which.Failure.Should().Be(PhotoStoreFailure.ServerError,
            "the server answered: the internet works, and the same photo may get through later");
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.RequestEntityTooLarge)]
    [InlineData(HttpStatusCode.UnsupportedMediaType)]
    public async Task PhotoUpload_PhotoTheServerCantUse_IsRejected(HttpStatusCode status)
    {
        var server = new StubServer();
        server.Answer("POST photos", status, "{\"error\":\"broken-image\"}");

        var upload = () => Photos(server).SaveAsync([1]);

        (await upload.Should().ThrowAsync<PhotoStoreException>()).Which.Failure.Should().Be(PhotoStoreFailure.Rejected);
    }

    [Fact]
    public async Task PhotoUpload_Offline_IsNoInternet()
    {
        var upload = () => Photos(new StubServer { Offline = true }).SaveAsync([1]);

        var failure = (await upload.Should().ThrowAsync<PhotoStoreException>()).Which;
        failure.Failure.Should().Be(PhotoStoreFailure.NoInternet);
        failure.InnerException.Should().BeOfType<HttpRequestException>();
    }

    [Fact]
    public async Task PhotoDelete_Failing_NeverStopsTheUsersChange()
    {
        var refused = new StubServer();
        refused.Answer("DELETE photos/abc", HttpStatusCode.Forbidden);
        var offline = new StubServer { Offline = true };

        await Photos(refused).Invoking(p => p.DeleteAsync("abc")).Should().NotThrowAsync();
        await Photos(offline).Invoking(p => p.DeleteAsync("abc")).Should().NotThrowAsync();
        refused.Requests.Should().ContainSingle();
    }

    // --- Chats --------------------------------------------------------------------

    private static ChatDto ChatDto(string lastMessageId = "m1") => new(
        "pro-1_seeker-1", "pro-1", "seeker-1", "Maria", "Ana", "aircon-cleaning", "taytay", "today", "under-500",
        new MessageDto(lastMessageId, "pro-1_seeker-1", "seeker-1", Wire.Text, "Hi po", At), null, null, At);

    [Fact]
    public async Task Chats_InboxChatAndMessages_AreRead()
    {
        var server = new StubServer();
        server.Answer("GET chats?side=seeker&take=30", HttpStatusCode.OK, Json(new List<ChatDto> { ChatDto() }, ApiJson.Default.ListChatDto));
        server.Answer("GET chats/pro-1_seeker-1", HttpStatusCode.OK, Json(ChatDto(), ApiJson.Default.ChatDto));
        server.Answer("GET chats/pro-1_seeker-1/messages?take=20", HttpStatusCode.OK,
            Json(new List<MessageDto> { ChatDto().LastMessage, ChatDto().LastMessage with { Id = "m2", Kind = Wire.Call, Text = null } }, ApiJson.Default.ListMessageDto));
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);

        (await chats.GetInboxAsync("seeker-1", ChatSide.Seeker)).Should().ContainSingle().Which.LastMessage.Text.Should().Be("Hi po");
        (await chats.GetAsync("pro-1_seeker-1"))!.ServiceId.Should().Be("aircon-cleaning");
        (await chats.GetMessagesAsync("pro-1_seeker-1")).Select(m => m.Kind).Should().Equal(ChatMessageKind.Text, ChatMessageKind.Call);
    }

    // The Seeker's Inbox comes with each worker's listing (one answer, not one read per chat), and those listings are
    // kept where the profile looks: opening a worker from the Inbox asks the server nothing more.
    [Fact]
    public async Task SeekerInbox_BringsEachWorkersListing_SoOpeningTheirProfileAsksNothingMore()
    {
        var server = new StubServer();
        server.Answer("GET chats?side=seeker&take=30", HttpStatusCode.OK, Json(new List<ChatDto>
        {
            ChatDto() with { Professional = ListingDto("pro-1") },
            ChatDto() with { Id = "pro-2_seeker-1", ProfessionalId = "pro-2" }, // took their listing down
        }, ApiJson.Default.ListChatDto));
        var kept = new KeptListings();
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance, kept: kept);
        var profiles = new ApiProfessionalProfileRepository(server.Client(), kept);

        var inbox = await chats.GetSeekerInboxAsync("seeker-1");

        inbox.Select(row => row.Pro?.Id).Should().Equal("pro-1", null);
        inbox[0].Chat.LastMessage.Text.Should().Be("Hi po");
        (await profiles.GetByIdAsync("pro-1"))!.DisplayName.Should().Be("Maria");
        server.Requests.Select(r => r.Route).Should().Equal("GET chats?side=seeker&take=30");
    }

    [Fact]
    public async Task SeekerInbox_Offline_IsEmpty()
    {
        var chats = new ApiChatRepository(new StubServer { Offline = true }.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);

        (await chats.GetSeekerInboxAsync("seeker-1")).Should().BeEmpty();
    }

    [Fact]
    public async Task Chats_OlderMessages_AskForThePageBeforeTheOldestShown()
    {
        var server = new StubServer();
        server.Answer("GET chats/pro-1_seeker-1/messages?take=20&before=m-1", HttpStatusCode.OK,
            Json(new List<MessageDto> { ChatDto().LastMessage with { Id = "m-0" } }, ApiJson.Default.ListMessageDto));
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);

        (await chats.GetMessagesAsync("pro-1_seeker-1", "m-1")).Should().ContainSingle().Which.Id.Should().Be("m-0");
    }

    [Fact]
    public async Task Chats_Offline_ShowEmptyInbox()
    {
        var chats = new ApiChatRepository(new StubServer { Offline = true }.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);

        (await chats.GetInboxAsync("p", ChatSide.Professional)).Should().BeEmpty();
        (await chats.GetAsync("x")).Should().BeNull();
        (await chats.GetMessagesAsync("x")).Should().BeEmpty();
    }

    [Fact]
    public async Task Chats_Send_ReturnsTheChatAsSaved()
    {
        var server = new StubServer();
        server.Answer("POST chats/pro-1_seeker-1/messages", HttpStatusCode.OK, Json(ChatDto("m9"), ApiJson.Default.ChatDto));
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);
        var chat = ChatDto().ToModel();

        var saved = await chats.SendAsync(chat, chat.LastMessage with { Id = "m9" });

        saved.LastMessage.Id.Should().Be("m9");
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, "null")]
    [InlineData(HttpStatusCode.Forbidden, "{\"error\":\"forbidden\"}")]
    public async Task Chats_SendRefusedOrEmpty_Throws_SoThePageSaysItDidNotSend(HttpStatusCode status, string body)
    {
        var server = new StubServer();
        server.Answer("POST chats/pro-1_seeker-1/messages", status, body);
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance);
        var chat = ChatDto().ToModel();

        await chats.Invoking(c => c.SendAsync(chat, chat.LastMessage)).Should().ThrowAsync<HttpRequestException>();
    }

    [Fact]
    public async Task Chats_MarkReadFailing_IsHarmless()
    {
        var refused = new StubServer();
        var offline = new StubServer { Offline = true };

        await new ApiChatRepository(refused.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance)
            .Invoking(c => c.MarkReadAsync("x", ChatSide.Professional)).Should().NotThrowAsync();
        await new ApiChatRepository(offline.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance)
            .Invoking(c => c.MarkReadAsync("x", ChatSide.Professional)).Should().NotThrowAsync();
        refused.Requests.Single().Route.Should().Be("POST chats/x/read?side=professional");
    }

    [Fact]
    public async Task Chats_DeleteMine_CallsTheServer()
    {
        var server = new StubServer();
        server.Answer("DELETE chats/mine", HttpStatusCode.NoContent);

        await new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance).DeleteForPersonAsync("me");

        server.CountOf("DELETE chats/mine").Should().Be(1);
    }

    // The open chat checks for a new message every few seconds (a test clock stands in for the wait): the first
    // check finds nothing new and stays quiet, the second finds the new message.
    [Fact]
    public async Task Chats_Watch_StaysQuietUntilANewMessage_ThenReportsIt()
    {
        var server = new StubServer();
        server.Answer("GET chats/pro-1_seeker-1", HttpStatusCode.OK, Json(ChatDto("m1"), ApiJson.Default.ChatDto));
        var clock = new ManualClock();
        var chats = new ApiChatRepository(server.Client(), new AppVisibility(), NullLogger<ApiChatRepository>.Instance, clock);
        var reported = new List<string>();
        var arrived = new TaskCompletionSource<Chat>();

        using (chats.Watch("pro-1_seeker-1", "m1", chat =>
        {
            reported.Add(chat.LastMessage.Id);
            arrived.TrySetResult(chat);
        }))
        {
            clock.Advance(ApiChatRepository.WatchInterval);
            var waited = TimeSpan.Zero;
            while (server.CountOf("GET chats/pro-1_seeker-1") == 0 && waited < TimeSpan.FromSeconds(5))
            {
                await Task.Delay(20);
                waited += TimeSpan.FromMilliseconds(20);
            }

            server.Answer("GET chats/pro-1_seeker-1", HttpStatusCode.OK, Json(ChatDto("m2"), ApiJson.Default.ChatDto));
            clock.Advance(ApiChatRepository.WatchInterval);
            await arrived.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }

        reported.Should().Equal("m2");
    }

    // A phone left on a chat with the screen off doesn't keep polling; it checks again once the app is back.
    [Fact]
    public async Task Chats_Watch_SkipsChecksWhileTheAppIsHidden()
    {
        var server = new StubServer();
        server.Answer("GET chats/pro-1_seeker-1", HttpStatusCode.OK, Json(ChatDto("m2"), ApiJson.Default.ChatDto));
        var visibility = new AppVisibility();
        visibility.Set(false);
        var clock = new ManualClock();
        var chats = new ApiChatRepository(server.Client(), visibility, NullLogger<ApiChatRepository>.Instance, clock);
        var arrived = new TaskCompletionSource<Chat>();

        using (chats.Watch("pro-1_seeker-1", "m1", chat => arrived.TrySetResult(chat)))
        {
            clock.Advance(ApiChatRepository.WatchInterval);
            await Task.Delay(100);
            server.CountOf("GET chats/pro-1_seeker-1").Should().Be(0, "a hidden app makes no requests");

            visibility.Set(true);
            clock.Advance(ApiChatRepository.WatchInterval);
            (await arrived.Task.WaitAsync(TimeSpan.FromSeconds(5))).LastMessage.Id
                .Should().Be("m2", "the first check after the app comes back finds the new message");
        }
    }

    // --- Reviews and profile ----------------------------------------------------------

    [Fact]
    public async Task Reviews_ReadSaveAndDelete()
    {
        var server = new StubServer();
        var dto = new ReviewDto("pro-1", "seeker-1", "Ana", 5, null, "aircon-cleaning", At, At);
        server.Answer("GET reviews?professionalId=pro-1", HttpStatusCode.OK, Json(new List<ReviewDto> { dto }, ApiJson.Default.ListReviewDto));
        server.Answer("GET reviews?seekerId=seeker-1", HttpStatusCode.OK, "[]");
        server.Answer("PUT reviews", HttpStatusCode.NoContent);
        server.Answer("DELETE reviews/mine", HttpStatusCode.NoContent);
        var reviews = new ApiReviewRepository(server.Client());

        var about = await reviews.GetForProfessionalAsync("pro-1");
        (await reviews.GetBySeekerAsync("seeker-1")).Should().BeEmpty();
        await reviews.SaveAsync(about[0]);
        await reviews.DeleteForPersonAsync("seeker-1");

        about.Single().Id.Should().Be("pro-1_seeker-1");
        server.CountOf("PUT reviews").Should().Be(1);
        server.CountOf("DELETE reviews/mine").Should().Be(1);
    }

    [Fact]
    public async Task Reviews_SaveRefused_Throws()
    {
        var server = new StubServer();
        server.Answer("PUT reviews", HttpStatusCode.Forbidden, Error(ApiErrors.NoChat));
        var review = new Review("x", "pro-1", "s", "Ana", 5, null, null, At);

        await new ApiReviewRepository(server.Client()).Invoking(r => r.SaveAsync(review)).Should().ThrowAsync<HttpRequestException>();
    }

    private static ApiUserRepository Users(StubServer server, FakeIdentity? identity = null) =>
        new(server.Client(), identity ?? new FakeIdentity(TestData.Worker()));

    [Fact]
    public async Task Profile_GetSaveDelete()
    {
        var server = new StubServer();
        var dto = new UserDto("uid", "Juan", null, null, Wire.English, Wire.Seeker, null, At, At);
        server.Answer("GET users/me", HttpStatusCode.OK, Json(dto, ApiJson.Default.UserDto));
        server.Answer("PUT users/me", HttpStatusCode.OK, Json(dto, ApiJson.Default.UserDto));
        server.Answer("DELETE users/me", HttpStatusCode.NoContent);
        var users = Users(server);

        var profile = await users.GetAsync("uid");
        await users.SaveAsync(profile!);
        await users.DeleteAsync("uid");

        profile!.Role.Should().Be(UserRole.Seeker);
        server.Requests.Select(r => r.Route).Should().Equal("GET users/me", "PUT users/me", "DELETE users/me");
    }

    [Fact]
    public async Task Device_IsSentAsTokenAndPlatform()
    {
        var server = new StubServer();
        server.Answer("PUT users/me/devices", HttpStatusCode.NoContent);

        await Users(server).SaveDeviceAsync("fcm-1", Wire.Ios);

        var request = server.Requests.Single();
        request.Route.Should().Be("PUT users/me/devices");
        request.Body.Should().Be("""{"token":"fcm-1","platform":"ios"}""");
    }

    [Fact]
    public async Task Device_ServerRefuses_Throws()
    {
        var server = new StubServer();
        server.Answer("PUT users/me/devices", HttpStatusCode.BadRequest);

        var save = () => Users(server).SaveDeviceAsync("fcm-1", Wire.Android);

        await save.Should().ThrowAsync<Exception>();
    }

    // The layouts register the phone each time the tabs open, and a Seeker's message asks again: the server already has
    // the same account and token, so only a change (new token, another account, the server forgot it) goes out.
    [Fact]
    public async Task Device_IsSentOncePerAccountAndToken_AndAgainWhenEitherChangesOrTheServerForgotIt()
    {
        var server = new StubServer();
        server.Answer("PUT users/me/devices", HttpStatusCode.NoContent);
        server.Answer("DELETE users/me", HttpStatusCode.NoContent);
        var identity = new FakeIdentity(TestData.Worker());
        var users = Users(server, identity);

        await users.SaveDeviceAsync("fcm-1", Wire.Android);
        await users.SaveDeviceAsync("fcm-1", Wire.Android);
        await users.SaveDeviceAsync("fcm-1", Wire.Android);
        server.CountOf("PUT users/me/devices").Should().Be(1);

        await users.SaveDeviceAsync("fcm-2", Wire.Android); // Firebase gave the phone a new token
        identity.User = TestData.SeekerUser();
        await users.SaveDeviceAsync("fcm-2", Wire.Android); // another account on this phone takes it
        await users.DeleteAsync(TestData.SeekerUid);         // the server forgets the person's phones with the profile
        await users.SaveDeviceAsync("fcm-2", Wire.Android);

        server.CountOf("PUT users/me/devices").Should().Be(4);
    }

    [Fact]
    public async Task Device_NotTaken_IsSentAgainNextTime()
    {
        var server = new StubServer();
        server.Answer("PUT users/me/devices", HttpStatusCode.BadRequest);
        var users = Users(server);
        await users.Invoking(u => u.SaveDeviceAsync("fcm-1", Wire.Android)).Should().ThrowAsync<Exception>();

        server.Answer("PUT users/me/devices", HttpStatusCode.NoContent);
        await users.SaveDeviceAsync("fcm-1", Wire.Android);

        server.CountOf("PUT users/me/devices").Should().Be(2);
    }

    [Fact]
    public async Task Profile_NotSavedYet_IsNull()
    {
        (await Users(new StubServer()).GetAsync("uid")).Should().BeNull();
    }

    [Fact]
    public async Task NotSignedIn_SendsNoToken()
    {
        var server = new StubServer();
        var client = new ApiClient(server.Options, new FakeIdentity(null), NullLogger<ApiClient>.Instance);

        using var _ = await client.SendAsync(HttpMethod.Get, "users/me");

        server.Requests.Single().Token.Should().BeNull();
    }

    // --- Job posts and the operator ---------------------------------------------------

    // A chat opens on one read: the picked jobs say whether Call and Text show (the number itself is read on a tap).
    [Fact]
    public async Task PickedJobs_ComeWithWhetherCallAndTextShow_AndAFailedReadShowsNone()
    {
        var server = new StubServer();
        server.Answer("GET picked-jobs/seeker-1", HttpStatusCode.OK, Json(
            new PickedJobsDto([new PickedJobDto(7, "aircon-cleaning", 900, At, false, false, false)], CanContact: true), ApiJson.Default.PickedJobsDto));

        var read = await new ApiJobPostRepository(server.Client()).GetPickedJobsAsync("seeker-1");

        read.CanContact.Should().BeTrue();
        read.Jobs.Should().ContainSingle().Which.PostId.Should().Be(7);
        server.Requests.Should().ContainSingle();
        (await new ApiJobPostRepository(new StubServer { Offline = true }.Client()).GetPickedJobsAsync("seeker-1")).Should().Be(PickedJobs.None);
    }

    [Fact]
    public async Task Offers_BringEachWorkersListing_SoOpeningTheirProfileAsksNothingMore_UntilAJobIsMarkedDone()
    {
        var server = new StubServer();
        server.Answer("GET job-posts/7/offers", HttpStatusCode.OK, Json(new List<JobOfferDto>
        {
            new(3, 7, ListingDto("pro-3"), 650, "Bukas", JobOfferStatuses.Sent, false, 2, At),
        }, ApiJson.Default.ListJobOfferDto));
        server.Answer("POST picked-jobs/7/done", HttpStatusCode.OK, Json(new PickedJobDto(7, "aircon-cleaning", 650, At, true, true, true), ApiJson.Default.PickedJobDto));
        server.Answer("GET professionals/pro-3", HttpStatusCode.OK, Json(ListingDto("pro-3") with { CompletedJobs = 1 }, ApiJson.Default.ListingDto));
        var kept = new KeptListings();
        var posts = new ApiJobPostRepository(server.Client(), kept);
        var profiles = new ApiProfessionalProfileRepository(server.Client(), kept);

        (await posts.GetOffersAsync(7)).Should().ContainSingle().Which.Pro.Id.Should().Be("pro-3");
        (await profiles.GetByIdAsync("pro-3"))!.CompletedJobs.Should().Be(0);
        server.CountOf("GET professionals/pro-3").Should().Be(0);

        await posts.MarkDoneAsync(7);

        (await profiles.GetByIdAsync("pro-3"))!.CompletedJobs.Should().Be(1, "a completed job counts on the worker's profile at once");
    }

    [Fact]
    public async Task OperatorCheck_IsTheServersAnswer_AndAFailedReadIsUnknown()
    {
        var server = new StubServer();
        server.Answer("GET ops/me", HttpStatusCode.OK, Json(new AdminStatusDto(true), ApiJson.Default.AdminStatusDto));

        (await new ApiBadgeReviewRepository(server.Client()).IsOperatorAsync()).Should().BeTrue();
        (await new ApiBadgeReviewRepository(new StubServer { Offline = true }.Client()).IsOperatorAsync())
            .Should().BeNull("unknown, so it is asked again next time");
    }

    // The warm-up stays quiet while the server answered within its window (ServerWarmup): any answer counts, even a
    // refusal, and a request that got none leaves the time as it was.
    [Fact]
    public async Task LastAnswerAt_IsTheServersLastAnswer_AndNoAnswerLeavesIt()
    {
        var server = new StubServer();
        var client = server.Client();
        client.LastAnswerAt.Should().BeNull();

        using (await client.SendAsync(HttpMethod.Get, "users/me"))
        {
        }

        var answered = client.LastAnswerAt;
        answered.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        server.Offline = true;
        await client.Invoking(c => c.SendAsync(HttpMethod.Get, "users/me")).Should().ThrowAsync<HttpRequestException>();
        client.LastAnswerAt.Should().Be(answered);
    }

    // MauiProgram calls AddSideGigPhApi: every port must resolve, with the API photo store replacing the on-device one.
    [Fact]
    public void AddSideGigPhApi_RegistersEveryPort()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IIdentityProvider>(new FakeIdentity(null))
            .AddSideGigPhApi(new StubServer().Options)
            .BuildServiceProvider();

        services.GetRequiredService<IPhotoStore>().Should().BeOfType<ApiPhotoStore>();
        services.GetRequiredService<IProfessionalProfileRepository>().Should().BeOfType<ApiProfessionalProfileRepository>();
        services.GetRequiredService<IUserRepository>().Should().BeOfType<ApiUserRepository>();
        services.GetRequiredService<IChatRepository>().Should().BeOfType<ApiChatRepository>();
        services.GetRequiredService<IReviewRepository>().Should().BeOfType<ApiReviewRepository>();
    }
}
