using SideGigPh.Contracts;
using SideGigPh.FrontDoor.Localization;

namespace SideGigPh.FrontDoor.Components.Landing;

/// <summary>
/// "How it works", for a household or a Kuya / Ate: three steps each.
/// </summary>
public partial class TwoSides
{
    /// <summary>A step with the app screen that shows it (<see cref="PhoneShot"/>).</summary>
    private sealed record Step(string Shot, Say Alt, Say Title, Say Text);

    private static readonly Step[] HouseholdSteps =
    [
        new("images/app/post.png", Copy.Sides.H1Shot, Copy.Sides.H1Title, Copy.Sides.H1Text),
        new("images/app/offers.png", Copy.Sides.H2Shot, Copy.Sides.H2Title, Copy.Sides.H2Text),
        new("images/app/chat.png", Copy.Sides.H3Shot, Copy.Sides.H3Title, Copy.Sides.H3Text),
    ];

    private static readonly Step[] WorkerSteps =
    [
        new("images/app/worker-price.png", Copy.Sides.W1Shot, Copy.Sides.W1Title, Copy.Sides.W1Text),
        new("images/app/request-offer.png", Copy.Sides.W2Shot, Copy.Sides.W2Title, Copy.Sides.W2Text),
        new("images/app/chat.png", Copy.Sides.W3Shot, Copy.Sides.W3Title, Copy.Sides.W3Text),
    ];

    private string Side { get; set; } = EarlyAccessRules.Household;

    private bool IsWorker => Side == EarlyAccessRules.Worker;

    private Step[] Steps => IsWorker ? WorkerSteps : HouseholdSteps;

    private void PickSide(string side) => Side = side;
}
