using Microsoft.AspNetCore.Components;
using SideGigPh.Contracts;

namespace SideGigPh.Admin.Components.JobPost.Views;

/// <summary>An opened post row: the whole description, when, where and the budget, and every photo (a click opens it full size in a new tab).</summary>
public partial class JobPostDetail
{
    [Parameter, EditorRequired] public AdminJobPostDto Post { get; set; } = default!;
}
