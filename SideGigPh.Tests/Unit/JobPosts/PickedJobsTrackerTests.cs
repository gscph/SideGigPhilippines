using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Tests.TestSupport;

namespace SideGigPh.Tests.Unit.JobPosts;

/// <summary>
/// Both chat pages' picked-job card: it shows the newest job, follows the card's own changes, keeps the card on a failed
/// read but drops it when the other side called the pick off, and a watch replaced by a newer state never brings back
/// what it read before.
/// </summary>
public class PickedJobsTrackerTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 17, 9, 0, 0, TimeSpan.Zero);

    private static PickedJob Job(long postId, bool household, bool worker) =>
        new(postId, "plumbing-clog", 1500, At, IAmTheHousehold: false, household, worker);

    private static Task Now(Action change)
    {
        change();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task OnLoad_ItShowsTheNewest_AndTellsThePageEveryState()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [Job(8, false, false), Job(7, true, true)];
        var states = new List<IReadOnlyList<PickedJob>>();
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            states.Add, new ManualClock());

        await tracker.LoadAsync();

        tracker.Newest!.PostId.Should().Be(8);
        states.Should().ContainSingle().Which.Should().HaveCount(2);
    }

    [Fact]
    public async Task TheCardsOwnChange_ReplacesTheNewest_AndCancelDropsIt()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [Job(8, false, false), Job(7, true, true)];
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            clock: new ManualClock());
        await tracker.LoadAsync();

        tracker.Changed(Job(8, false, true));
        tracker.Newest!.DoneByMe.Should().BeTrue();
        tracker.Jobs.Should().HaveCount(2);

        tracker.Cancelled();
        tracker.Newest!.PostId.Should().Be(7);
    }

    [Fact]
    public async Task AFailedRead_KeepsTheCard()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [Job(8, false, false)];
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            clock: new ManualClock());
        await tracker.LoadAsync();

        posts.Fail = true; // offline: the read comes back with nothing to go on
        await tracker.RefreshAsync();

        tracker.Newest!.PostId.Should().Be(8);
    }

    [Fact]
    public async Task APickTheOtherSideCalledOff_TakesTheCardAway()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [Job(8, false, false)];
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            clock: new ManualClock());
        await tracker.LoadAsync();

        // Their cancel's reason arrives in the chat, and the server answers that no pick links the two any more.
        posts.PickedWith["seeker-1"] = [];
        await tracker.RefreshAsync();

        tracker.Newest.Should().BeNull("the card's Mark done and Cancel would only fail now");
    }

    [Fact]
    public async Task APickMadeOrCalledOff_TellsThePageToCheckCallAndText_OnlyThen()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [];
        var checks = 0;
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            clock: new ManualClock(), linkChanged: () => { checks++; return Task.CompletedTask; });
        await tracker.LoadAsync();
        checks.Should().Be(0, "the page checks Call and Text itself when the chat opens");

        // The pick's first message arrives: Call and Text may show now.
        posts.PickedWith["seeker-1"] = [Job(8, false, false)];
        await tracker.RefreshAsync();
        tracker.Changed(Job(8, false, true));
        checks.Should().Be(1, "marking done keeps the two linked");

        // The other side calls it off: the numbers hide again, without reopening the chat.
        posts.PickedWith["seeker-1"] = [];
        await tracker.RefreshAsync();
        checks.Should().Be(2);
    }

    [Fact]
    public async Task TheOtherSidesMarkDone_ReachesTheCard()
    {
        var posts = new FakeJobPosts();
        var clock = new ManualClock();
        posts.PickedWith["seeker-1"] = [Job(8, false, true)];
        var redrawn = new TaskCompletionSource();
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1",
            change => { change(); redrawn.TrySetResult(); return Task.CompletedTask; }, clock: clock);
        await tracker.LoadAsync();

        posts.PickedWith["seeker-1"] = [Job(8, true, true)];
        clock.Advance(PickedJobWatch.Interval);
        await redrawn.Task.WaitAsync(TimeSpan.FromSeconds(5));

        tracker.Newest!.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task AReplacedWatch_DoesNotUndoTheNewerState()
    {
        var posts = new FakeJobPosts();
        var clock = new ManualClock();
        posts.PickedWith["seeker-1"] = [Job(8, false, false)];
        var held = new List<Action>();
        using var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1",
            change => { held.Add(change); return Task.CompletedTask; }, clock: clock);
        await tracker.LoadAsync();

        // The watch reads the worker's Mark done, but the page runs it only after the card's own newer change.
        posts.PickedWith["seeker-1"] = [Job(8, false, true)];
        clock.Advance(PickedJobWatch.Interval);
        await WaitUntil(() => held.Count == 1);
        tracker.Changed(Job(8, true, true));
        held[0]();

        tracker.Newest!.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task OnceDisposed_ALateReadChangesNothing()
    {
        var posts = new FakeJobPosts();
        posts.PickedWith["seeker-1"] = [Job(8, false, false)];
        var tracker = new PickedJobsTracker(new JobBoard(posts, new FakePhotoStore()), new AppVisibility(), "seeker-1", Now,
            clock: new ManualClock());

        tracker.Dispose();
        await tracker.LoadAsync();

        tracker.Newest.Should().BeNull();
    }

    private static async Task WaitUntil(Func<bool> done)
    {
        for (var i = 0; i < 100 && !done(); i++)
        {
            await Task.Delay(20);
        }

        done().Should().BeTrue();
    }
}
