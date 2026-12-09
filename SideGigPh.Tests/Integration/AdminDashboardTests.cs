using System.Net;
using System.Net.Http.Json;
using SideGigPh.AzureSQL;
using SideGigPh.Contracts;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Tests.Integration.Support;

namespace SideGigPh.Tests.Integration;

/// <summary>
/// The operator site's reads on the real API and database (<c>ops/stats</c>, <c>ops/users</c>, <c>ops/seekers</c>,
/// <c>ops/workers</c>, <c>ops/error-reports</c>, <c>ops/other-jobs</c>, <c>ops/job-posts</c>): new people show up in the lists and the counts, contact details
/// come masked, and nobody but an operator gets anything.
/// </summary>
[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class AdminDashboardTests(ApiTestHost api)
{
    private HttpClient Operator => api.Client(api.Tokens.For(ApiTestHost.AdminUid));

    private async Task<string> SeekerProfileAsync(string name)
    {
        var uid = $"admin-seeker-{Guid.NewGuid():N}";
        var now = DateTimeOffset.UtcNow;
        using var saved = await api.Client(api.Tokens.For(uid)).PutAsJsonAsync("users/me",
            new UserDto(uid, name, null, $"{name.ToLowerInvariant()}@example.com", Wire.Taglish, Wire.Seeker, null, now, now), ApiJson.Default.UserDto);
        saved.IsSuccessStatusCode.Should().BeTrue();
        return uid;
    }

    [IntegrationFact]
    public async Task APublishedWorker_IsInTheWorkersList_WithTheNumberMasked()
    {
        var worker = await TestPhone.WorkerReadyToPublishAsync(api, "Ramil");
        await worker.Pro.PublishAsync();

        var page = (await Operator.GetFromJsonAsync($"ops/workers?search={worker.Uid}", ApiJson.Default.AdminWorkerPageDto))!;

        var row = page.Items.Should().ContainSingle().Subject;
        page.Total.Should().Be(1);
        (row.Live, row.TradeId, row.RatePesos, row.WorkPhotos, row.HasPhoto).Should().Be((true, "aircon", 800, 2, true));
        row.Trade.Should().NotBeNullOrEmpty();
        row.Towns.Should().NotBeNullOrEmpty();
        row.Phone.Should().NotBe(worker.PhoneNumber).And.EndWith(worker.PhoneNumber![^4..]);
        (await Operator.GetFromJsonAsync($"ops/workers?search={worker.Uid}&filter=not-live", ApiJson.Default.AdminWorkerPageDto))!
            .Items.Should().BeEmpty();
        (await Operator.GetFromJsonAsync($"ops/workers?search={worker.Uid}&filter=aircon", ApiJson.Default.AdminWorkerPageDto))!
            .Items.Should().ContainSingle();
    }

    [IntegrationFact]
    public async Task ANewHousehold_IsInTheUsersAndSeekersLists_WithTheEmailMasked()
    {
        var uid = await SeekerProfileAsync("Nena");

        var users = (await Operator.GetFromJsonAsync($"ops/users?search={uid}&role=seeker", ApiJson.Default.AdminUserPageDto))!;
        var user = users.Items.Should().ContainSingle().Subject;
        (user.Role, user.Language, user.HasListing).Should().Be((Wire.Seeker, Wire.Taglish, false));
        user.Email.Should().Be("n•••@example.com");
        (await Operator.GetFromJsonAsync($"ops/users?search={uid}&role=professional", ApiJson.Default.AdminUserPageDto))!.Items.Should().BeEmpty();

        var seekers = (await Operator.GetFromJsonAsync($"ops/seekers?search={uid}", ApiJson.Default.AdminSeekerPageDto))!;
        var seeker = seekers.Items.Should().ContainSingle().Subject;
        (seeker.Name, seeker.Posts, seeker.Chats).Should().Be(("Nena", 0, 0));
    }

    [IntegrationFact]
    public async Task Pages_AreKeptWithinTheLimit()
    {
        await SeekerProfileAsync("Paging");

        var page = (await Operator.GetFromJsonAsync($"ops/users?take={AdminLists.MaxTake + 50}&skip=-3", ApiJson.Default.AdminUserPageDto))!;

        page.Items.Count.Should().BeInRange(1, AdminLists.MaxTake);
        page.Total.Should().BeGreaterThanOrEqualTo(page.Items.Count);
    }

    [IntegrationFact]
    public async Task Stats_CountTodaysSignUps_ByPhilippineDay()
    {
        var before = (await Operator.GetFromJsonAsync("ops/stats", ApiJson.Default.AdminStatsDto))!;
        await SeekerProfileAsync("Counted");

        var after = (await Operator.GetFromJsonAsync("ops/stats", ApiJson.Default.AdminStatsDto))!;

        after.Users.Total.Should().Be(before.Users.Total + 1);
        after.Users.Seekers.Should().Be(before.Users.Seekers + 1);
        after.SignUps.Should().HaveCount(AdminStore.SignUpDays);
        after.SignUps[^1].Day.Should().Be(DateOnly.FromDateTime(after.At.ToOffset(AdminStore.Manila).Date));
        after.SignUps[^1].Seekers.Should().BeGreaterThanOrEqualTo(1);
        after.Languages.Should().Contain(l => l.Id == Wire.Taglish && l.Label == "Taglish");
    }

    [IntegrationFact]
    public async Task ErrorReports_AreListedNewestFirst_WithTheInstallCut()
    {
        var marker = $"admin-list-{Guid.NewGuid():N}";
        var installId = Guid.NewGuid().ToString();
        var sent = await new TestPhone(api, "Crashy").Get<IErrorReportRepository>().SendAsync(installId,
            new DeviceStamp("1.0 (7)", "48466c9", "beta", "android 14", "samsung SM-A155F"),
            [new ErrorReport(ErrorKind.Crash, "SideGigPh.Maui.Test", marker, "System.Exception: boom", "/seeker", null, 2,
                DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow)]);
        sent.Should().BeTrue();

        var page = (await Operator.GetFromJsonAsync($"ops/error-reports?search={marker}", ApiJson.Default.AdminErrorReportPageDto))!;

        var report = page.Items.Should().ContainSingle().Subject;
        (report.Kind, report.Count, report.Channel, report.Install).Should().Be((ErrorKinds.Crash, 2, AppChannels.Beta, installId[..8]));
        (await Operator.GetFromJsonAsync($"ops/error-reports?search={marker}&filter=prod", ApiJson.Default.AdminErrorReportPageDto))!.Items.Should().BeEmpty();
        (await Operator.GetFromJsonAsync($"ops/error-reports?search={marker}&filter=crash", ApiJson.Default.AdminErrorReportPageDto))!.Items.Should().ContainSingle();
    }

    [IntegrationFact]
    public async Task OtherJobNotes_AreListedNewestFirst_WithTheTradeAndWho()
    {
        var marker = $"gate-{Guid.NewGuid():N}"[..30];
        var uid = await SeekerProfileAsync("Nora");
        var client = api.Client(api.Tokens.For(uid));
        foreach (var note in new[]
                 {
                     new OtherJobRequest("construction", Wire.Seeker, $"{marker} sliding gate"),
                     new OtherJobRequest(OtherWork.TradeId, Wire.Professional, $"{marker} pool cleaning"),
                 })
        {
            using var sent = await client.PostAsJsonAsync("other-jobs", note, ApiJson.Default.OtherJobRequest);
            sent.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        var page = (await Operator.GetFromJsonAsync($"ops/other-jobs?search={marker}", ApiJson.Default.AdminOtherJobPageDto))!;

        page.Total.Should().Be(2);
        page.Items.Select(n => (n.Text, n.TradeId, n.Trade, n.Side, n.Uid, n.Name)).Should().Equal(
            ($"{marker} pool cleaning", OtherWork.TradeId, "Others", Wire.Professional, uid, "Nora"),
            ($"{marker} sliding gate", "construction", "Construction", Wire.Seeker, uid, "Nora"));
        (await Operator.GetFromJsonAsync($"ops/other-jobs?search={marker}&filter=seeker", ApiJson.Default.AdminOtherJobPageDto))!
            .Items.Should().ContainSingle().Which.TradeId.Should().Be("construction");
        (await Operator.GetFromJsonAsync($"ops/other-jobs?search={marker}&filter={OtherWork.TradeId}", ApiJson.Default.AdminOtherJobPageDto))!
            .Items.Should().ContainSingle().Which.Side.Should().Be(Wire.Professional);
        (await Operator.GetFromJsonAsync($"ops/other-jobs?search={marker}&sort=joined&desc=false", ApiJson.Default.AdminOtherJobPageDto))!
            .Items[0].Text.Should().EndWith("sliding gate");
    }

    [IntegrationFact]
    public async Task JobPosts_ShowWhoWhatWhenAndThePhotos_NewestFirst()
    {
        var marker = $"post-{Guid.NewGuid():N}"[..30];
        var uid = await SeekerProfileAsync("Luz");
        var client = api.Client(api.Tokens.For(uid));
        var photo = Convert.ToHexStringLower(Guid.NewGuid().ToByteArray()) + Convert.ToHexStringLower(Guid.NewGuid().ToByteArray());
        var needed = JobPostRules.PhilippineToday(DateTimeOffset.UtcNow).AddDays(3);
        var posts = new List<JobPostDto>();
        foreach (var request in new[]
                 {
                     new NewJobPostRequest("aircon", "aircon-cleaning", $"{marker} tumutulo ang aircon", 1500, "angono",
                         PhotoIds: [photo], BudgetMinPesos: 800, NeededOn: needed, Title: "Aircon leaking"),
                     new NewJobPostRequest("aircon", "aircon-cleaning", $"{marker} linis lang", 900, "taytay", Title: "Linis aircon"),
                 })
        {
            using var posted = await client.PostAsJsonAsync("job-posts", request, ApiJson.Default.NewJobPostRequest);
            posted.StatusCode.Should().Be(HttpStatusCode.OK, await posted.Content.ReadAsStringAsync());
            posts.Add((await posted.Content.ReadFromJsonAsync(ApiJson.Default.JobPostDto))!);
        }

        var page = (await Operator.GetFromJsonAsync($"ops/job-posts?search={marker}", ApiJson.Default.AdminJobPostPageDto))!;

        page.Total.Should().Be(2);
        page.Items.Select(p => p.Id).Should().Equal(posts[1].Id, posts[0].Id);
        var first = page.Items[1];
        (first.Title, first.Status, first.TradeId, first.TownId, first.NeededOn, first.BudgetPesos, first.BudgetMinPesos)
            .Should().Be(("Aircon leaking", JobPostStatuses.Open, "aircon", "angono", (DateOnly?)needed, 1500, (int?)800));
        (first.SeekerUid, first.SeekerName, first.Offers, first.Picked).Should().Be((uid, "Luz", 0, false));
        first.Description.Should().Contain("tumutulo");
        first.Trade.Should().NotBeNullOrEmpty();
        first.Service.Should().NotBeNullOrEmpty();
        first.Town.Should().Be("Angono");
        first.PhotoUrls.Should().ContainSingle().Which.Should().Be(posts[0].Photos[0].Url);
        page.Items[0].PhotoUrls.Should().BeEmpty();

        (await Operator.GetFromJsonAsync($"ops/job-posts?search={marker}&filter={JobPostStatuses.Hidden}", ApiJson.Default.AdminJobPostPageDto))!
            .Items.Should().BeEmpty();
        (await Operator.GetFromJsonAsync($"ops/job-posts?search={marker}&filter=aircon", ApiJson.Default.AdminJobPostPageDto))!
            .Total.Should().Be(2);
        (await Operator.GetFromJsonAsync($"ops/job-posts?search={marker}&sort=budget&desc=false", ApiJson.Default.AdminJobPostPageDto))!
            .Items[0].BudgetPesos.Should().Be(900);
        (await Operator.GetFromJsonAsync($"ops/job-posts?search={posts[0].Id}", ApiJson.Default.AdminJobPostPageDto))!
            .Items.Should().Contain(p => p.Id == posts[0].Id);
    }

    [IntegrationTheory]
    [InlineData("ops/stats")]
    [InlineData("ops/users")]
    [InlineData("ops/seekers")]
    [InlineData("ops/workers")]
    [InlineData("ops/error-reports")]
    [InlineData("ops/other-jobs")]
    [InlineData("ops/job-posts")]
    public async Task OnlyOperators_GetAnything(string route)
    {
        using var signedOut = await api.Client().GetAsync(route);
        signedOut.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        using var someone = await api.Client(api.Tokens.For($"not-admin-{Guid.NewGuid():N}")).GetAsync(route);
        someone.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await someone.Content.ReadFromJsonAsync(ApiJson.Default.ApiError))!.Error.Should().Be(ApiErrors.NotAdmin);
    }
}
