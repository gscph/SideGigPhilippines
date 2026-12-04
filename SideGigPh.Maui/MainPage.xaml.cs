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
            // The WebView shrinks above the keyboard, so a focused text box scrolls into view and the chat's pinned box
            // stays on top of it instead of hiding behind it (the "Others" box, chat, forms). iOS's WebView does that itself.
            Platforms.Android.KeyboardSpace.Attach(blazorWebView);
#endif
        }

        /// <summary>
        /// A web link outside the app (the legal pages, help) opens in the in-app browser over the app
        /// (<see cref="IDeviceLinks.OpenPageAsync"/>), not the phone's browser app, so the person stays in Tarbaho.
        /// The chat's small map (<see cref="MapLinks.IsFrame"/>) loads in place. Other links keep the WebView's default.
        /// </summary>
        private static void OpenWebPagesInApp(object? sender, UrlLoadingEventArgs e)
        {
            if (MapLinks.IsFrame(e.Url))
            {
                e.UrlLoadingStrategy = UrlLoadingStrategy.OpenInWebView; // the small map in a chat (MapFrame), in place
                return;
            }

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
