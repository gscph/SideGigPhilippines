using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Components.Shared;

/// <summary>
/// A pro's key facts side by side: stars (when reviewed), price, services done, experience.
/// </summary>
public partial class ListingFacts : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;

    [Parameter, EditorRequired] public ProfessionalListing Listing { get; set; } = default!;

    [Parameter] public ReviewSummary? Reviews { get; set; }
}
