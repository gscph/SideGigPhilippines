using MudBlazor;
using SideGigPh.Admin.Components.Shared;
using SideGigPh.Admin.Extensions;
using SideGigPh.Admin.Services;
using SideGigPh.Contracts;

namespace SideGigPh.Admin.Components.JobPost;

/// <summary>
/// The households' posts (<c>GET ops/job-posts</c>): who posted, what they need, where, by when, their budget and
/// photos, and how it went (offers, a pick, closed or hidden). Read only: hiding a reported post stays in SQL.
/// </summary>
public sealed class JobPostService(AdminApi api)
{
    /// <summary>The grid's column → the API's sort word; any other column sorts newest first.</summary>
    public static readonly IReadOnlyDictionary<string, string> Sorts = new Dictionary<string, string>
    {
        [nameof(AdminJobPostDto.CreatedAt)] = AdminLists.SortPosted,
        [nameof(AdminJobPostDto.NeededOn)] = AdminLists.SortNeeded,
        [nameof(AdminJobPostDto.BudgetPesos)] = AdminLists.SortBudget,
        [nameof(AdminJobPostDto.Offers)] = AdminLists.SortOffers,
    };

    /// <summary>The filter's choices that are always there: every post or one status; the trades follow.</summary>
    public static readonly IReadOnlyList<FilterChoice> Always =
    [
        new("", "All posts"),
        new(JobPostStatuses.Open, "Open"),
        new(JobPostStatuses.Closed, "Closed"),
        new(JobPostStatuses.Hidden, "Hidden"),
    ];

    /// <summary>A page; <paramref name="filter"/> is a status, a trade id or empty for all.</summary>
    public async Task<GridData<AdminJobPostDto>> GetPostsAsync(GridState<AdminJobPostDto> state, string? search, string? filter, CancellationToken cancellationToken)
    {
        var page = await api.GetAsync($"ops/job-posts?{state.ToAdminQuery(search, Sorts, ("filter", filter))}", ApiJson.Default.AdminJobPostPageDto, cancellationToken);
        return page.Items.ToGridData(page.Total);
    }

    public static Color StatusColor(string status) => status switch
    {
        JobPostStatuses.Open => Color.Primary,
        JobPostStatuses.Hidden => Color.Error,
        _ => Color.Default,
    };

    /// <summary><c>₱800–₱1,500</c>, or <c>up to ₱1,500</c> when only the top was given.</summary>
    public static string Budget(AdminJobPostDto post) =>
        post.BudgetMinPesos is { } from && from > 0 ? $"{from.Pesos()}–{post.BudgetPesos.Pesos()}" : $"up to {post.BudgetPesos.Pesos()}";

    /// <summary><c>Angono · Brgy. San Isidro</c>, or the town alone.</summary>
    public static string Place(AdminJobPostDto post) => post.Barangay is { } barangay ? $"{post.Town} · Brgy. {barangay}" : post.Town;

    /// <summary><c>Fri 12 Dec 2026</c>, or "Any day" when the household gave none.</summary>
    public static string Needed(DateOnly? day) => day is { } d ? d.ToString("ddd d MMM yyyy") : "Any day";

    /// <summary>"today", "tomorrow", "in 3 days", "passed"; null for any day.</summary>
    public static string? NeededIn(DateOnly? day, DateTimeOffset now)
    {
        if (day is not { } d)
        {
            return null;
        }

        var days = d.DayNumber - DateOnly.FromDateTime(now.ToOffset(DateTimeExtensions.Manila).Date).DayNumber;
        return days switch
        {
            < 0 => "passed",
            0 => "today",
            1 => "tomorrow",
            _ => $"in {days} days",
        };
    }
}
