namespace SideGigPh.Maui.Models;

/// <summary>
/// A job post whose offer the household picked, between this person and the one they are chatting with: the job
/// record behind verified reviews. Each side marks it done; both marks make it a completed job.
/// </summary>
/// <param name="IAmTheHousehold">This person posted it (else they are the picked worker).</param>
/// <param name="MyRating">This person's stars for the other one, or null when they haven't rated yet.</param>
/// <param name="CompletedAt">When the second side marked it done (null until both did).</param>
/// <param name="TheyReviewed">The other one reviewed this person since the job was completed (hidden until this person reviews too).</param>
/// <param name="TheirRating">The other one's stars for this person, only once they show (blind reviews, <c>Services/BlindReviews</c>).</param>
/// <param name="MyReviewLocked">This person's review of the other can't be changed any more: both reviews of the job show.</param>
/// <param name="MeetPoint">The exact place the household sent the picked worker (<c>Services/MeetLocation</c>), until the job is called off or done.</param>
/// <param name="MeetSharedAt">When the household sent it.</param>
/// <param name="ServiceName">The job's name as the post had it (an operator's later rename doesn't change it); null: use the config's.</param>
public sealed record PickedJob(
    long PostId,
    string ServiceId,
    int PricePesos,
    DateTimeOffset PickedAt,
    bool IAmTheHousehold,
    bool DoneByHousehold,
    bool DoneByWorker,
    int? MyRating = null,
    DateTimeOffset? CompletedAt = null,
    bool TheyReviewed = false,
    int? TheirRating = null,
    bool MyReviewLocked = false,
    GeoPoint? MeetPoint = null,
    DateTimeOffset? MeetSharedAt = null,
    LocalizedText? ServiceName = null)
{
    /// <summary>Both sides marked it done.</summary>
    public bool IsCompleted => DoneByHousehold && DoneByWorker;

    /// <summary>This person already marked it done.</summary>
    public bool DoneByMe => IAmTheHousehold ? DoneByHousehold : DoneByWorker;
}

/// <summary>
/// What a chat with someone shows when it opens: the picked jobs between the two, newest first, and whether Call and
/// Text show (a pick links them, nobody blocked, the other has a number; the number itself is read only on a tap).
/// </summary>
public sealed record PickedJobs(IReadOnlyList<PickedJob> Jobs, bool CanContact)
{
    /// <summary>No pick between the two, or a read that failed.</summary>
    public static readonly PickedJobs None = new([], false);
}
