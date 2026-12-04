using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Shared;

/// <summary>
/// The Skilled Worker's trade as a brand-colored badge ("Aircon Technician", "Tubero"), on the pro card. Shows nothing
/// for a trade we no longer offer.
/// </summary>
public partial class TradeBadge : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;

    [Parameter, EditorRequired] public ProfessionalListing Listing { get; set; } = default!;

    private IReadOnlyList<CatalogOption> Trades => Listing.TradeOptions();

    private string Text(CatalogOption trade) => T.Get(trade.Label);
}
