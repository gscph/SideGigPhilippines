using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>
/// An open chat's picked jobs with the other person, as both chat pages show them: the card shows <see cref="Newest"/>,
/// and while it waits on the other side a fresh <see cref="PickedJobWatch"/> re-reads it from the latest state, so a
/// read started before the person's own Mark done never undoes it. One per opened chat; dispose it when the chat closes.
/// </summary>
/// <param name="onPage">Runs a change on the page's renderer and redraws it (the page's <c>InvokeAsync</c> + <c>StateHasChanged</c>).</param>
/// <param name="updated">Called with every new state (the Seeker's page lets them review once any job is completed).</param>
/// <param name="linkChanged">
/// Called when a pick starts or stops linking the two after the first read (a pick made, or the last one called off by
/// either side): the page checks again whether Call and Text show.
/// </param>
public sealed class PickedJobsTracker(JobBoard board, AppVisibility visibility, string otherUid, Func<Action, Task> onPage,
    Action<IReadOnlyList<PickedJob>>? updated = null, TimeProvider? clock = null, Func<Task>? linkChanged = null) : IDisposable
{
    private PickedJobWatch? _watch;
    private bool _disposed;
    private bool? _linked;

    /// <summary>Newest first, as the server answered.</summary>
    public IReadOnlyList<PickedJob> Jobs { get; private set; } = [];

    /// <summary>The job the card shows (null when no offer was ever picked between the two).</summary>
    public PickedJob? Newest => Jobs.FirstOrDefault();

    /// <summary>Reads the picked jobs and starts watching them (when the chat opens).</summary>
    public async Task LoadAsync() => Set(await board.PickedJobsAsync(otherUid));

    /// <summary>
    /// A new message may come with a pick made or called off meanwhile (a cancel sends its reason in the chat): the card
    /// follows the answer, an empty one too; a failed read leaves it as it is.
    /// </summary>
    public async Task RefreshAsync()
    {
        if (await board.ReadPickedJobsAsync(otherUid) is { } jobs)
        {
            Set(jobs);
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
        var linked = jobs.Count > 0;
        if (_linked is { } was && was != linked && linkChanged is not null)
        {
            _ = linkChanged();
        }

        _linked = linked;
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
