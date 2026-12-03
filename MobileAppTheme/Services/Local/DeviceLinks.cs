using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Devices;

namespace MobileAppTheme.Services.Local;

/// <summary>
/// <see cref="IDeviceLinks"/> with MAUI Essentials: <see cref="Browser"/> in <see cref="BrowserLaunchMode.SystemPreferred"/>
/// (the in-app browser), <see cref="Launcher"/> for the Play Store's page (the Play Store app opens it), <see cref="Share"/> for the
/// share sheet. Rating is Android only until the app has an App Store id.
/// </summary>
public sealed class DeviceLinks(ILogger<DeviceLinks> logger) : IDeviceLinks
{
    public bool CanRate => DeviceInfo.Current.Platform == DevicePlatform.Android;

    public async Task<bool> OpenPageAsync(Uri page)
    {
        try
        {
            return await MainThread.InvokeOnMainThreadAsync(() => Browser.Default.OpenAsync(page, BrowserLaunchMode.SystemPreferred));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "The in-app browser didn't open; trying the phone's browser.");
        }

        try
        {
            return await MainThread.InvokeOnMainThreadAsync(() => Browser.Default.OpenAsync(page, BrowserLaunchMode.External));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not open a web page.");
            return false;
        }
    }

    public async Task<bool> RateAppAsync()
    {
        if (!CanRate)
        {
            return false;
        }

        // The store's web address, not market://: the Play Store app owns it and opens straight away, where market://
        // makes a Samsung phone ask "Galaxy Store or Play Store?" (Tarbaho isn't in the Galaxy Store).
        var store = new Uri($"https://play.google.com/store/apps/details?id={AppInfo.Current.PackageName}");
        try
        {
            return await MainThread.InvokeOnMainThreadAsync(() => Launcher.Default.OpenAsync(store));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "The Play Store didn't open; showing the store's web page in the app.");
        }

        return await OpenPageAsync(store);
    }

    public async Task<bool> ShareAsync(string title, string text)
    {
        try
        {
            await MainThread.InvokeOnMainThreadAsync(() => Share.Default.RequestAsync(new ShareTextRequest { Title = title, Text = text }));
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not open the share sheet.");
            return false;
        }
    }
}
