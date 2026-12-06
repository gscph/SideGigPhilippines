using Microsoft.Extensions.Logging;
using SideGigPh.Contracts;
using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services;

/// <summary>
/// The operator's badge review: whether this account may see it, the requests waiting (oldest first), each proof
/// photo on demand, and the decision. A person always decides, comparing the worker's profile photo with the ID by
/// eye (no face matching); what the AI read is only a help. A rejection needs a short reason, which the worker sees.
/// Approving a clearance needs its "valid until" date, read off the paper (<see cref="ClearanceRules"/>): the badge
/// lapses after it.
/// </summary>
public sealed class BadgeReview(IBadgeReviewRepository repository, IIdentityProvider identity, ILogger<BadgeReview> logger)
{
    /// <summary>How many requests a page loads.</summary>
    public const int PageSize = 20;

    /// <summary>The longest reason the worker is shown.</summary>
    public const int MaxReason = 200;

    // The server's answer for the account that asked (who is an operator changes only in the server's settings).
    private (string? Uid, bool IsOperator)? _operator;
    private List<PendingBadge> _pending = [];

    public IReadOnlyList<PendingBadge> Pending => _pending;

    /// <summary>
    /// Whether this account is an operator. The server's answer, yes or no, is kept for the account while the app runs,
    /// so the Me page doesn't ask on every visit; a call that failed is asked again next time, and another account asks
    /// for itself.
    /// </summary>
    public async Task<bool> IsOperatorAsync()
    {
        var uid = (await identity.GetCurrentUserAsync())?.Uid;
        if (_operator is { } known && known.Uid == uid)
        {
            return known.IsOperator;
        }

        if (await repository.IsOperatorAsync() is not { } answer)
        {
            return false;
        }

        _operator = (uid, answer);
        return answer;
    }

    public async Task LoadAsync() => _pending = [.. await repository.PendingAsync(PageSize)];

    /// <summary>The proof photo as an image source, or null when it is gone or didn't load.</summary>
    public async Task<string?> DocumentAsync(PendingBadge request) =>
        await repository.DocumentAsync(request.Id) is { Length: > 0 } bytes ? "data:image/jpeg;base64," + Convert.ToBase64String(bytes) : null;

    /// <summary>A reason the worker will read: trimmed, at most <see cref="MaxReason"/> characters, or null when empty.</summary>
    public static string? CleanReason(string? reason)
    {
        var text = reason?.Trim();
        return string.IsNullOrEmpty(text) ? null : text.Length > MaxReason ? text[..MaxReason] : text;
    }

    /// <summary>
    /// "Sharpness 42" against the photo check's cut-off, rounded: the operator compares it with the photo, which is how
    /// the cut-off gets set from data. Null when the photo wasn't checked.
    /// </summary>
    public static int? Sharpness(PendingBadge request) => request.Photo?.Sharpness is { } value ? (int)Math.Round(value) : null;

    /// <summary>The photo check's blurry cut-off, shown next to the number (the server's own, from the contracts).</summary>
    public const int BlurryBelow = SideGigPh.Contracts.PhotoProblems.BlurryBelow;

    /// <summary>The AI's confidence as a whole percent, or null when nothing read the photo.</summary>
    public static int? ConfidencePercent(PendingBadge request) =>
        request.Scan.Confidence is { } sure ? (int)Math.Round(sure * 100) : null;

    /// <summary>A rejection needs a reason, so the worker knows what to send next time.</summary>
    public static bool CanReject(string? reason) => CleanReason(reason) is not null;

    /// <summary>True when approving <paramref name="request"/> needs a "valid until" date: a clearance.</summary>
    public static bool NeedsValidUntil(PendingBadge request) => request.Badge.Kind == BadgeKind.Clearance;

    /// <summary>
    /// True when <paramref name="request"/> may be approved with <paramref name="validUntil"/>: any badge but a
    /// clearance, or a clearance with a date from today (Philippine time) to a year ahead.
    /// </summary>
    public static bool CanApprove(PendingBadge request, DateOnly? validUntil, DateOnly today) =>
        !NeedsValidUntil(request) || (validUntil is { } until && ClearanceRules.IsValidUntilAllowed(until, today));

    /// <summary>
    /// Sends the decision and takes the request off the list. False when it didn't go through (it stays), or when a
    /// rejection has no reason or a clearance's approval no allowed "valid until". A rejection's <paramref name="code"/>
    /// (blurry, glare, cut off…) is counted to see what goes wrong most; the worker reads only the reason.
    /// </summary>
    public async Task<bool> DecideAsync(PendingBadge request, bool approve, string? reason, RejectCode? code = null, DateOnly? validUntil = null)
    {
        if (approve ? !CanApprove(request, validUntil, JobPostRules.PhilippineToday(DateTimeOffset.UtcNow)) : !CanReject(reason))
        {
            return false;
        }

        try
        {
            await repository.DecideAsync(
                request.Id, approve, approve ? null : CleanReason(reason), approve ? null : code, approve && NeedsValidUntil(request) ? validUntil : null);
            _pending.RemoveAll(item => item.Id == request.Id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Deciding a badge request failed.");
            return false;
        }
    }
}
