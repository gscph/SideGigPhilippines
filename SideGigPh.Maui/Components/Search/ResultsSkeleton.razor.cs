using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Search;

/// <summary>What the search results show while they load (search page, the Seeker interview's last step).</summary>
public partial class ResultsSkeleton : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;
}
