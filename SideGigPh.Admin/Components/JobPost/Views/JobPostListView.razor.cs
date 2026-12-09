using Microsoft.AspNetCore.Components;
using MudBlazor;
using SideGigPh.Admin.Components.Shared;
using SideGigPh.Admin.Extensions;
using SideGigPh.Admin.Services;
using SideGigPh.Contracts;

namespace SideGigPh.Admin.Components.JobPost.Views;

/// <summary>
/// The households' posts, newest first: the first photo, the title over the job and the start of the description, who
/// posted (linked to their row in All users), when they need it, where, the budget, offers and status. A row opens to the
/// whole description and every photo (<see cref="JobPostDetail"/>). Search and filter stay in the address (<c>?search=&amp;filter=</c>).
/// </summary>
public partial class JobPostListView
{
    [Inject] public required JobPostService Posts { get; set; }
    [Inject] public required ReferenceService Reference { get; set; }
    [Inject] public required NavigationManager Navigation { get; set; }

    [Parameter] public string? Search { get; set; }
    [Parameter] public string? Filter { get; set; }

    private MudDataGrid<AdminJobPostDto> _grid = default!;
    private string? _search;
    private string _filter = "";
    private IReadOnlyList<FilterChoice> _filters = JobPostService.Always;
    private int? _total;
    private string? _error;
    private DateTimeOffset _now = DateTimeOffset.UtcNow;

    protected override async Task OnInitializedAsync()
    {
        _search = Search;
        _filter = Filter ?? "";
        _filters = [.. JobPostService.Always, .. (await Reference.TradesAsync()).Select(t => new FilterChoice(t.Id, t.English))];
    }

    private async Task<GridData<AdminJobPostDto>> LoadAsync(GridState<AdminJobPostDto> state, CancellationToken cancellationToken)
    {
        _error = null;
        _now = DateTimeOffset.UtcNow;
        try
        {
            var data = await Posts.GetPostsAsync(state, _search, _filter, cancellationToken);
            _total = data.TotalItems;
            return data;
        }
        catch (AdminApiException ex)
        {
            _error = ex.Message;
            _total = null;
            return ListPaging.Empty<AdminJobPostDto>();
        }
    }

    /// <summary>The poster's row in All users (Households lists only accounts last on the household side).</summary>
    private static string SeekerLink(AdminJobPostDto post) => $"{AdminRoutes.Users}?search={Uri.EscapeDataString(post.SeekerUid)}";

    private Task OnSearchAsync(string search)
    {
        _search = search;
        return ReloadAsync();
    }

    private Task OnFilterAsync(string filter)
    {
        _filter = filter;
        return ReloadAsync();
    }

    private Task ReloadAsync()
    {
        Navigation.KeepInAddress(("search", _search), ("filter", _filter));
        return _grid.ReloadServerData();
    }
}
