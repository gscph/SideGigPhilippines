using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>
/// An open chat's picked jobs with the other person, as both chat pages show them: the card shows <see cref="Newest"/>,
/// and while it waits on the other side a fresh <see cref="PickedJobWatch"/> re-reads it from the latest state, so a
/// read started before the person's own Mark done never undoes it. One per opened chat; dispose it when the chat closes.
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
    /// Call and Text show, as the last read said (it comes with the picked jobs, so a chat opens on one read). The page
    /// never holds the number: <see cref="PickedContact"/> reads it on each tap.
    /// </summary>
    public bool CanContact { get; private set; }

    /// <summary>
    /// Reads the picked jobs and whether Call and Text show, and starts watching them (when the chat opens). A failed
    /// read opens on no card and no Call or Text; the next message or the watch reads again.
    /// </summary>
    public async Task LoadAsync()
    {
        var read = await board.PickedWithAsync(otherUid) ?? PickedJobs.None;
        CanContact = read.CanContact;
        Set(read.Jobs);
    }

    /// <summary>A new message may come with a pick made meanwhile; a failed read (null) or no jobs leaves the card as it is.</summary>
    public async Task RefreshAsync()
    {
        if (await board.PickedWithAsync(otherUid) is { Jobs.Count: > 0 } read)
        {
            CanContact = read.CanContact;
            Set(read.Jobs);
        }
    }

    /// <summary>The card's own change (Mark done, a rating): the newest job as the server answered.</summary>
    public void Changed(PickedJob job) => Set([job, .. Jobs.Skip(1)]);

    /// <summary>The card called the newest job off.</summary>
    public void Cancelled() => Set([.. Jobs.Skip(1)]);

    public void Dispose()
    {
        _disposed = true;
        _watch?.Dispose();
    }

    private void Set(IReadOnlyList<PickedJob> jobs)
    {
        if (_disposed)
        {
            return; // the chat closed while a read was on its way
        }

        Jobs = jobs;
        updated?.Invoke(jobs);
        _watch?.Dispose();
        PickedJobWatch? watch = null;
        watch = _watch = PickedJobWatch.Start(board, visibility, otherUid, jobs, changed => onPage(() =>
        {
            if (ReferenceEquals(watch, _watch))
            {
                Set(changed); // else a newer state replaced this watch: its last read is stale
            }
        }), clock);
    }
}
