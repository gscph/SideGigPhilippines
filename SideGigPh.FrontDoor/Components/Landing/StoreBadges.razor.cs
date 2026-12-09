using Microsoft.AspNetCore.Components;

namespace SideGigPh.FrontDoor.Components.Landing;

/// <summary>
/// Where to get the app: "Android · On Google Play" linking the Play listing, and "iPhone · Beta on TestFlight" linking the
/// public TestFlight beta. Our own tiles in the site's look, not the official store badge artwork.
/// </summary>
public partial class StoreBadges
{
    [Parameter] public bool Center { get; set; }
}
