using Microsoft.AspNetCore.Components;

namespace SideGigPh.FrontDoor.Components.Landing;

/// <summary>
/// Where to get the app: "Android · Soon" as a dimmed tile, and "iPhone · Beta on TestFlight" as a live link to the public
/// TestFlight beta. Our own tiles, never the official store badges (the stores' brand rules allow those only once the
/// listings exist).
/// </summary>
public partial class StoreBadges
{
    [Parameter] public bool Center { get; set; }
}
