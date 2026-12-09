using Microsoft.AspNetCore.Components;

namespace SideGigPh.Admin.Components.Pages;

/// <summary>The households' posts (<see cref="JobPost.Views.JobPostListView"/>), opened with <c>?search=&amp;filter=</c> when given.</summary>
public partial class Posts
{
    [SupplyParameterFromQuery] public string? Search { get; set; }
    [SupplyParameterFromQuery] public string? Filter { get; set; }
}
