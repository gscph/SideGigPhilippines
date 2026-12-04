using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Seeker;

/// <summary>
/// Seeker home's one search entry, like Airbnb's "Where to? · Anywhere · Any week" pill: "Start your search" over
/// "Any service · Angono · Any time" (the town they'd search in), the same shape as the results' summary pill. It
/// opens the search sheet.
/// </summary>
public partial class SearchPill : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private SeekerWorkspace Workspace { get; set; } = default!;

    private static string Href => SeekerRoutes.Find(SeekerRoutes.Home);

    private string Note => T.HomeNote(Workspace.Answers.TownShown());
}
