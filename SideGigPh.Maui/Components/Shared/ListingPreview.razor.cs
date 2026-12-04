using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Shared;

/// <summary>
/// "This is how customers will see you": the worker's own search result (<see cref="Search.ResultRow"/>, the row
/// customers really get), alone: no pretend search or gray stand-in rows around it. Used by the interview's
/// preview step, the Ready step and the worker's Me page.
/// </summary>
public partial class ListingPreview : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;

    [Parameter, EditorRequired] public ProfessionalListing Listing { get; set; } = default!;

    /// <summary>The worker's stars, once they have reviews (a new worker shows "New").</summary>
    [Parameter] public ReviewSummary? Reviews { get; set; }

    /// <summary>The search a customer would make to find them: their first job in their first town.</summary>
    private SearchRequest Request => new(
        Listing.CategoryIds.FirstOrDefault(), Listing.ServiceIds.FirstOrDefault(), Listing.CityIds.FirstOrDefault(), BudgetId: null);

    private SearchHit Hit => new(Listing, Reviews ?? Listing.Reviews, OffersService: true, ServesTown: true, FitsBudget: false, AboveBudget: false);
}
