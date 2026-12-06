using System.Diagnostics;
using SideGigPh.AzureSQL;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Api;
using SideGigPh.Maui.Services.Search;
using SideGigPh.Tests.TestSupport;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace SideGigPh.Tests.Unit.Performance;

/// <summary>
/// Guards against changes that make the app slow or chatty. The time limits are deliberately generous (10–50×
/// what the code needs today on a laptop), so they only fail when something becomes dramatically slower, never on a
/// busy machine. The cache tests make sure the app doesn't ask the server again for data it just read: every extra
/// request costs a worker's prepaid mobile data and battery.
/// </summary>
public class PerformanceTests
{
    private static List<RankCandidate> ManyWorkers(int count)
    {
        var towns = ReferenceData.Cities.Select(c => c.Id).ToArray();
        int[] rates = [450, 755, 1000, 1500, 2500, 5000];
        var services = ReferenceData.ServicesByCategory["aircon"].Select(s => s.Id).ToArray();
        return Enumerable.Range(0, count).Select(i => TestData.Candidate(TestData.Dto(
            $"Worker {i}",
            cities: [towns[i % towns.Length]],
            services: [services[i % services.Length], services[(i + 3) % services.Length]],
            rate: rates[i % rates.Length],
            reviews: i % 4 == 0 ? null : new ReviewSummary(3 + (i % 20) / 10.0, i % 50)),
            TestData.Signals(received: i % 12, answered: (i % 12) / 2, replyMinutes: i % 7 == 0 ? null : i % 300, activeDaysAgo: i % 40, joinedDaysAgo: i % 400))).ToList();
    }

    [Fact]
    public void Ranking5000Workers_TakesUnderHalfASecond()
    {
        var workers = ManyWorkers(5000);
        var request = new RankRequest("aircon-cleaning", "taytay", "500-1000");
        SearchRanker.Rank(workers, request, TestData.Scales, TestData.RankNow); // warm up

        var clock = Stopwatch.StartNew();
        var result = SearchRanker.Rank(workers, request, TestData.Scales, TestData.RankNow);
        clock.Stop();

        result.InTown.Should().NotBeEmpty();
        clock.Elapsed.Should().BeLessThan(TimeSpan.FromMilliseconds(500));
    }

    [Fact]
    public void Understanding1000Searches_TakesUnderASecond()
    {
        string[] typed = ["tubero barado", "aircon leak", "pa-weld gate", "masahe", "kuryente brownout", "repair", "may anay sa kisame"];
        SearchIntentParser.Parse("warm up");

        var clock = Stopwatch.StartNew();
        for (var i = 0; i < 1000; i++)
        {
            SearchIntentParser.Parse(typed[i % typed.Length]);
        }

        clock.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task SwitchingTabs_WithinFifteenSeconds_DoesNotReloadTheWorkersInbox()
    {
        var app = await FakeApp.ProAsync(TestData.ReadyDraft());
        var readsAfterLoad = app.Chats.InboxReads;

        await app.Pro.RefreshIfStaleAsync();
        await app.Pro.RefreshIfStaleAsync();

        app.Chats.InboxReads.Should().Be(readsAfterLoad);
        app.Reviews.Reads.Should().Be(1);
    }

    [Fact]
    public async Task SwitchingTabs_WithinFifteenSeconds_DoesNotReloadTheSeekersInbox()
    {
        var app = await FakeApp.SeekerAsync();
        var readsAfterLoad = app.Chats.InboxReads;

        await app.Seeker.RefreshIfStaleAsync();

        app.Chats.InboxReads.Should().Be(readsAfterLoad);
    }

    [Fact]
    public async Task BackFromAChat_TheTabsKnowTheyAreLoaded_UntilStartOver()
    {
        // The tab layouts show at once (no blank frame) when the workspace is already loaded.
        var app = await FakeApp.ProAsync(TestData.ReadyDraft());
        var seeker = await FakeApp.SeekerAsync();
        await app.Pro.EnsureLoadedAsync();
        await seeker.Seeker.EnsureLoadedAsync();

        app.Pro.IsLoaded.Should().BeTrue();
        seeker.Seeker.IsLoaded.Should().BeTrue();

        app.Pro.Forget();
        seeker.Seeker.Forget();

        app.Pro.IsLoaded.Should().BeFalse("Start over or sign out loads again through the sign-in check");
        seeker.Seeker.IsLoaded.Should().BeFalse();
    }

    [Fact]
    public async Task AfterStartOver_TheNextTabOpenReadsFresh()
    {
        var app = await FakeApp.ProAsync(TestData.ReadyDraft());
        var seeker = await FakeApp.SeekerAsync();
        app.Pro.Forget();
        seeker.Seeker.Forget();

        await app.Pro.RefreshIfStaleAsync();
        await seeker.Seeker.RefreshIfStaleAsync();

        app.Chats.InboxReads.Should().Be(2);
        seeker.Chats.InboxReads.Should().Be(2);
    }

    // Shortening these makes every screen change cost a request; lengthening them makes new data slow to appear.
    [Fact]
    public void CacheWindows_StayAsDesigned()
    {
        ApiProfessionalProfileRepository.SearchFreshFor.Should().Be(TimeSpan.FromSeconds(60));
        ApiProfessionalProfileRepository.ListingFreshFor.Should().Be(TimeSpan.FromMinutes(5));
        ProWorkspace.ActivityFreshFor.Should().Be(TimeSpan.FromSeconds(15));
        SeekerWorkspace.ActivityFreshFor.Should().Be(TimeSpan.FromSeconds(15));
        ApiChatRepository.WatchInterval.Should().Be(TimeSpan.FromSeconds(5));
        SeekerWorkspace.ReviewsFreshFor.Should().Be(TimeSpan.FromSeconds(60));
        ServerWarmup.IdleAfter.Should().Be(TimeSpan.FromMinutes(5));
        ListingCache.SearchFor.Should().Be(TimeSpan.FromSeconds(30));
    }

    [Fact]
    public void TimedCache_KeepsAnswersForItsWindow_AndForgetsOnRequest()
    {
        var cache = new TimedCache<string>(TimeSpan.FromMinutes(1));
        cache.Set("a", "1");
        cache.Set("b", "2");

        cache.TryGet("a", out var a).Should().BeTrue();
        a.Should().Be("1");

        cache.Remove("a");
        cache.TryGet("a", out _).Should().BeFalse();

        cache.Clear();
        cache.TryGet("b", out _).Should().BeFalse();
    }

    [Fact]
    public void TimedCache_OldAnswer_IsNotUsed()
    {
        var cache = new TimedCache<string>(TimeSpan.Zero);
        cache.Set("a", "1");

        cache.TryGet("a", out _).Should().BeFalse();
    }

    [Fact]
    public async Task ServerSearchCache_ReadsTheDatabaseOnce_UntilAListingChanges()
    {
        var cache = new ListingCache(new MemoryCache(new MemoryCacheOptions()));
        var reads = 0;
        Task<IReadOnlyList<RankCandidate>> Read()
        {
            reads++;
            return Task.FromResult<IReadOnlyList<RankCandidate>>([]);
        }

        await cache.SearchAsync("aircon", "rizal", Read);
        await cache.SearchAsync("aircon", "rizal", Read);
        reads.Should().Be(1);

        cache.Clear();
        await cache.SearchAsync("aircon", "rizal", Read);
        reads.Should().Be(2, "a publish or review clears the cache at once");
    }

    // The Inbox answer carries each worker's listing: 30 chats used to cost 30 more reads.
    [Fact]
    public async Task TheSeekersInbox_BringsItsWorkers_SoItReadsNoListingPerChat()
    {
        var app = await FakeApp.SeekerAsync(before: app =>
        {
            foreach (var name in new[] { "Ana", "Ben", "Carlo" })
            {
                app.Profiles.ById[name.ToLowerInvariant()] = TestData.Listing(name);
                app.Chats.Inbox.Add(TestData.ChatWith(name.ToLowerInvariant(), name.ToLowerInvariant()));
            }

            app.Chats.Inbox.Add(TestData.ChatWith("gone", "gone")); // took their listing down
        });

        app.Seeker.Threads.Select(thread => thread.Pro.Id).Should().Equal("ana", "ben", "carlo");
        app.Profiles.ByIdReads.Should().Be(0);
    }

    // The profile, "Show all reviews" and Back to the profile read a worker's reviews once; the Seeker's own review
    // shows at once.
    [Fact]
    public async Task AWorkersReviews_AreReadOnceForTheirProfileAndItsPages_UntilTheSeekerReviewsThem()
    {
        var pro = TestData.Listing("Ana");
        var app = await FakeApp.SeekerAsync(before: app =>
        {
            app.Profiles.ById[pro.Id] = pro;
            app.Chats.Inbox.Add(TestData.ChatWith(pro.Id, pro.Id, startedAt: DateTimeOffset.Now.AddDays(-2)));
            app.Reviews.AboutPro = [new Review(Chat.IdFor(pro.Id, "someone"), pro.Id, "someone", "Lito", 5, null, null, DateTimeOffset.Now)];
        });

        await app.Seeker.GetReviewsAsync(pro.Id);
        await app.Seeker.GetReviewsAsync(pro.Id);
        await app.Seeker.GetReviewsAsync(pro.Id);
        app.Reviews.Reads.Should().Be(1);

        (await app.Seeker.SubmitReviewAsync(pro, 4, "Ayos", "Maricel")).Should().BeTrue();
        await app.Seeker.GetReviewsAsync(pro.Id);
        app.Reviews.Reads.Should().Be(2, "their profile shows the Seeker's own review at once");
        app.Profiles.Forgotten.Should().Equal([pro.Id], "and the stars on their listing");
    }

    [Fact]
    public async Task NoReviews_IsNotKept_SinceItMayBeAReadThatFailed()
    {
        var app = await FakeApp.SeekerAsync();

        await app.Seeker.GetReviewsAsync("ana");
        await app.Seeker.GetReviewsAsync("ana");

        app.Reviews.Reads.Should().Be(2, "offline, the page's Try again must ask the server");
    }

    private sealed class CountingOperatorCheck : IBadgeReviewRepository
    {
        public bool? Answer { get; set; }

        public int Asked { get; private set; }

        public Task<bool?> IsOperatorAsync()
        {
            Asked++;
            return Task.FromResult(Answer);
        }

        public Task<IReadOnlyList<PendingBadge>> PendingAsync(int take) => Task.FromResult<IReadOnlyList<PendingBadge>>([]);

        public Task<byte[]?> DocumentAsync(long id) => Task.FromResult<byte[]?>(null);

        public Task DecideAsync(long id, bool approve, string? reason, RejectCode? code, DateOnly? validUntil) => Task.CompletedTask;
    }

    // The Me page asks on every visit; the server's answer only changes with its settings.
    [Fact]
    public async Task TheOperatorCheck_IsAskedOncePerAccount_AndAgainAfterAFailedRead()
    {
        var server = new CountingOperatorCheck { Answer = null }; // offline
        var identity = new FakeIdentity(TestData.Worker());
        var review = new BadgeReview(server, identity, NullLogger<BadgeReview>.Instance);

        (await review.IsOperatorAsync()).Should().BeFalse();
        server.Answer = false;
        (await review.IsOperatorAsync()).Should().BeFalse();
        (await review.IsOperatorAsync()).Should().BeFalse();
        (await review.IsOperatorAsync()).Should().BeFalse();
        server.Asked.Should().Be(2, "a failed read is asked again; the server's answer is kept");

        identity.User = TestData.SeekerUser();
        server.Answer = true;
        (await review.IsOperatorAsync()).Should().BeTrue("another account asks for itself");
        server.Asked.Should().Be(3);
    }
}
