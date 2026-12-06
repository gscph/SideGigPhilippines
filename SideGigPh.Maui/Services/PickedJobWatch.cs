using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>
/// Keeps an open chat's picked-job card current. Marking a job done sends no chat message, so the chat poll never sees
/// it: while the card waits on the other side, this re-reads the picked jobs every <see cref="Interval"/> and reports
/// when they, or whether Call and Text show, changed (an empty answer too: the other side called the pick off), until
/// the newest one is completed or the page disposes it. Skipped while the app is hidden (<see cref="AppVisibility"/>); a failed read (offline) is
/// ignored until the next tick.
/// </summary>
public sealed class PickedJobWatch : IDisposable
{
    /// <summary>How often a waiting card checks whether the other side marked the job done.</summary>
    public static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private readonly CancellationTokenSource _stop = new();

    private PickedJobWatch(Func<Task<PickedJobs?>> read, Func<bool> visible, PickedJobs current,
        Func<PickedJobs, Task> changed, TimeProvider clock) =>
        _ = RunAsync(read, visible, current, changed, clock, _stop.Token);

    /// <summary>Watches the picked jobs between the caller and <paramref name="otherUid"/>, starting from <paramref name="current"/>.</summary>
    public static PickedJobWatch Start(JobBoard board, AppVisibility visibility, string otherUid, PickedJobs current,
        Func<PickedJobs, Task> changed, TimeProvider? clock = null) =>
        new(() => board.PickedWithAsync(otherUid), () => visibility.IsVisible, current, changed, clock ?? TimeProvider.System);

    /// <summary>Whether the newest job still waits on someone (nothing to watch once it is completed or there is none).</summary>
    public static bool IsWaiting(IReadOnlyList<PickedJob> jobs) => jobs.FirstOrDefault() is { IsCompleted: false };

    public void Dispose() => _stop.Cancel();

    private static bool Same(PickedJobs a, PickedJobs b) => a.CanContact == b.CanContact && a.Jobs.SequenceEqual(b.Jobs);

    private static async Task RunAsync(Func<Task<PickedJobs?>> read, Func<bool> visible, PickedJobs current,
        Func<PickedJobs, Task> changed, TimeProvider clock, CancellationToken stop)
    {
        try
        {
            using var timer = new PeriodicTimer(Interval, clock);
            while (IsWaiting(current.Jobs) && await timer.WaitForNextTickAsync(stop))
            {
                if (!visible())
                {
                    continue;
                }

                if (await read() is { } now && !Same(now, current) && !stop.IsCancellationRequested)
                {
                    current = now;
                    await changed(now);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Disposed: the chat page closed.
        }
    }
}
