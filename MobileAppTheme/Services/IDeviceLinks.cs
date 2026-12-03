namespace MobileAppTheme.Services;

/// <summary>
/// Hands a link to the phone: a web page shown inside the app (the phone's in-app browser: Chrome Custom Tabs on
/// Android, Safari's in-app view on iOS, so the person never leaves the app), the app's own page in the store, and
/// the phone's share sheet. Every method logs its failure and returns false instead of throwing.
/// </summary>
public interface IDeviceLinks
{
    /// <summary>Shows a web page over the app (legal pages, help). Falls back to the phone's browser.</summary>
    Task<bool> OpenPageAsync(Uri page);

    /// <summary>Whether this phone has a store page to rate the app on (Android: Google Play).</summary>
    bool CanRate { get; }

    /// <summary>Opens the app's page in the store app (its web page when the store app is missing).</summary>
    Task<bool> RateAppAsync();

    /// <summary>Opens the phone's share sheet with <paramref name="text"/> (a line and a link).</summary>
    Task<bool> ShareAsync(string title, string text);
}
