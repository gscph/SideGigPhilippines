using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Components.Shared;

/// <summary>
/// A worker's compact card on a household's offers (photo, name, trade, badges, one row of facts, an optional green
/// note). Approved badges (<see cref="BadgeChips"/>) sit right under the name.
/// </summary>
public partial class ProCard : ComponentBase
{
    [Parameter, EditorRequired] public ProfessionalListing Listing { get; set; } = default!;

    /// <summary>The pro's stars, shown when they have reviews.</summary>
    [Parameter] public ReviewSummary? Reviews { get; set; }

    /// <summary>Optional green badge, e.g. "Fits your budget".</summary>
    [Parameter] public string? Highlight { get; set; }
}
