using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Shared;

/// <summary>
/// "This is how customers will see you": the worker's own search result (<see cref="Search.ResultRow"/>, the row
/// customers really get) between still gray rows, under the search a customer would type; <see cref="Compact"/> shows the row alone. Used by the interview's
/// preview step, the Ready step and the worker's Me page.
/// </summary>
public partial class ListingPreview : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;

    [Parameter, EditorRequired] public ProfessionalListing Listing { get; set; } = default!;

    /// <summary>The worker's stars, once they have reviews (a new worker shows "New").</summary>
    [Parameter] public ReviewSummary? Reviews { get; set; }

    /// <summary>Only the worker's own row, with no search box or gray rows around it (the Me page, which has more below).</summary>
    [Parameter] public bool Compact { get; set; }

    /// <summary>The search a customer would make to find them: their first job in their first town.</summary>
    private SearchRequest Request => new(
        Listing.CategoryIds.FirstOrDefault(), Listing.ServiceIds.FirstOrDefault(), Listing.CityIds.FirstOrDefault(), BudgetId: null);

    private SearchHit Hit => new(Listing, Reviews ?? Listing.Reviews, OffersService: true, ServesTown: true, FitsBudget: false, AboveBudget: false);

    /// <summary>What a customer would have searched, e.g. "Linis ng aircon · Taytay".</summary>
    private string SearchText => string.Join(" · ", new[]
    {
        ReferenceData.FindService(Request.ServiceId),
        ReferenceData.Find(ReferenceData.Cities, Request.CityId),
    }.OfType<CatalogOption>().Select(option => T.Get(option.Label)));
}
