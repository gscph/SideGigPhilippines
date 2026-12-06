using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>
/// An open chat's picked jobs with the other person, as both chat pages show them: the card shows <see cref="Newest"/>,
/// and while it waits on the other side a fresh <see cref="PickedJobWatch"/> re-reads it from the latest state, so a
/// read started before the person's own Mark done never undoes it. Each read also says whether Call and Text show
/// (<see cref="CanContact"/>), so a pick made or called off by either side moves the card and Call and Text together,
/// with no extra read. One per opened chat; dispose it when the chat closes.
/// </summary>
/// <param name="onPage">Runs a change on the page's renderer and redraws it (the page's <c>InvokeAsync</c> + <c>StateHasChanged</c>).</param>
/// <param name="updated">Called with every new state (the Seeker's page lets them review once any job is completed).</param>
public sealed class PickedJobsTracker(JobBoard board, AppVisibility visibility, string otherUid, Func<Action, Task> onPage,
    Action<IReadOnlyList<PickedJob>>? updated = null, TimeProvider? clock = null) : IDisposable
{
    private PickedJobWatch? _watch;
    private bool _disposed;

    /// <summary>Newest first, as the server answered.</summary>
    public IReadOnlyList<PickedJob> Jobs { get; private set; } = [];

    /// <summary>The job the card shows (null when no offer was ever picked between the two).</summary>
    public PickedJob? Newest => Jobs.FirstOrDefault();

    /// <summary>
    /// Call and Text show, as the last read said (a pick links the two, nobody blocked, the other has a number). The page
    /// never holds the number: <see cref="PickedContact"/> reads it on each tap.
    /// </summary>
    public bool CanContact { get; private set; }

    /// <summary>
    /// Reads the picked jobs and whether Call and Text show, and starts watching them (when the chat opens). A failed
    /// read opens on no card and no Call or Text; the next message or the watch reads again.
    /// </summary>
    public async Task LoadAsync() => Set(await board.PickedWithAsync(otherUid) ?? PickedJobs.None);

    /// <summary>
    /// A new message may come with a pick made or called off meanwhile (a cancel sends its reason in the chat): the card
    /// and Call and Text follow the answer, an empty one too; a failed read leaves them as they are.
    /// </summary>
    public async Task RefreshAsync()
    {
        if (await board.PickedWithAsync(otherUid) is { } read)
        {
            Set(read);
        }
    }

    /// <summary>The card's own change (Mark done, a rating): the newest job as the server answered.</summary>
    public void Changed(PickedJob job) => Set(new PickedJobs([job, .. Jobs.Skip(1)], CanContact));

    /// <summary>The card called the newest job off: with no other pick left, Call and Text go with it.</summary>
    public void Cancelled()
    {
        IReadOnlyList<PickedJob> left = [.. Jobs.Skip(1)];
        Set(new PickedJobs(left, CanContact && left.Count > 0));
    }

    public void Dispose()
    {
        _disposed = true;
        _watch?.Dispose();
    }

    private void Set(PickedJobs read)
    {
        if (_disposed)
        {
            return; // the chat closed while a read was on its way
        }

        Jobs = read.Jobs;
        CanContact = read.CanContact;
        updated?.Invoke(read.Jobs);
        _watch?.Dispose();
        PickedJobWatch? watch = null;
        watch = _watch = PickedJobWatch.Start(board, visibility, otherUid, read, changed => onPage(() =>
        {
            if (ReferenceEquals(watch, _watch))
            {
                Set(changed); // else a newer state replaced this watch: its last read is stale
            }
        }), clock);
    }
}
