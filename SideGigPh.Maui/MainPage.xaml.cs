using Microsoft.AspNetCore.Components.WebView;
using MobileAppTheme.Services;

namespace SideGigPh.Maui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            blazorWebView.UrlLoading += OpenWebPagesInApp;
#if ANDROID
            // The page also makes room for the keyboard, so the WebView shrinks above it and a focused text box scrolls
            // into view instead of hiding behind it (the "Others" box, chat, forms). iOS's WebView does that itself.
            SafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.Container | SafeAreaRegions.SoftInput);
#endif
        }

        /// <summary>
        /// A web link outside the app (the legal pages, help) opens in the in-app browser over the app
        /// (<see cref="IDeviceLinks.OpenPageAsync"/>), not the phone's browser app, so the person stays in Tarbaho.
        /// Other links (tel:, market:…) keep the WebView's default: the phone's own app.
        /// </summary>
        private static void OpenWebPagesInApp(object? sender, UrlLoadingEventArgs e)
        {
            if (e.UrlLoadingStrategy != UrlLoadingStrategy.OpenExternally || e.Url.Scheme is not ("https" or "http")
                || IPlatformApplication.Current?.Services.GetService<IDeviceLinks>() is not { } links)
            {
                return;
            }

            e.UrlLoadingStrategy = UrlLoadingStrategy.CancelLoad;
            _ = links.OpenPageAsync(e.Url); // logs and falls back to the phone's browser itself
        }
    }
}
