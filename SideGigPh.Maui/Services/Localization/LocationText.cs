namespace SideGigPh.Maui.Services.Localization;

/// <summary>What to tell the person when the phone gave no point the app can use (<see cref="WorkArea.Read"/>).</summary>
public static class LocationText
{
    /// <summary>The note under a location button; null when there is nothing to say.</summary>
    public static LocalizedText? Problem(LocationOutcome? outcome) => outcome switch
    {
        LocationOutcome.Denied => Copy.LocationDenied,
        LocationOutcome.Off => Copy.LocationOff,
        LocationOutcome.Rough => Copy.LocationRough,
        LocationOutcome.Abroad => Copy.LocationAbroad,
        LocationOutcome.Failed => Copy.LocationFailed,
        _ => null,
    };
}
