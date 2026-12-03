using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Search;

/// <summary>What a worker's profile (and its reviews page) shows while it loads, in place of a loading screen.</summary>
public partial class ProfileSkeleton : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;
}
