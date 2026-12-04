using AInsets = AndroidX.Core.Graphics.Insets;
using AndroidX.Core.View;
using Microsoft.AspNetCore.Components.WebView.Maui;
using AView = Android.Views.View;

namespace SideGigPh.Maui.Platforms.Android;

/// <summary>
/// Keeps the app's WebView above the on-screen keyboard. From Android 15 an app is drawn edge to edge and the system
/// no longer shrinks it for the keyboard, and MAUI's <c>SafeAreaRegions.SoftInput</c> did not shrink the
/// <see cref="BlazorWebView"/> either (seen on API 36: the chat's pinned box sat behind the keyboard). So on every
/// layout pass this reads the keyboard's height from the window insets and gives the WebView that much bottom margin
/// (less the navigation bar, which the page's safe area already leaves out): the page gets shorter, the sticky chat
/// box and Next buttons sit on top of the keyboard, and a focused box scrolls into view. Margin 0 when it closes.
/// It also keeps the status bar's height away from the page: the WebView already sits below the status bar
/// (<c>SafeAreaEdges="Container"</c>), but while the keyboard is up the WebView reported it as
/// <c>env(safe-area-inset-top)</c> (29px on a Galaxy A15), which drew a white strip at the top and pushed the sticky
/// top bar, chat header and offline strip down by that much.
/// </summary>
public static class KeyboardSpace
{
    public static void Attach(BlazorWebView webView)
    {
        webView.HandlerChanged += (_, _) =>
        {
            if (webView.Handler?.PlatformView is AView view)
            {
                view.ViewTreeObserver?.AddOnGlobalLayoutListener(new Listener(webView, view));
                ViewCompat.SetOnApplyWindowInsetsListener(view, new NoTopInset());
            }
        };
    }

    /// <summary>Passes the WebView its insets without the status bar and cutout at the top (the page is below them).</summary>
    private sealed class NoTopInset : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat OnApplyWindowInsets(AView view, WindowInsetsCompat insets)
        {
            var top = WindowInsetsCompat.Type.StatusBars() | WindowInsetsCompat.Type.DisplayCutout();
            var withoutTop = new WindowInsetsCompat.Builder(insets).SetInsets(top, AInsets.None!)!.Build();
            return ViewCompat.OnApplyWindowInsets(view, withoutTop);
        }
    }

    private sealed class Listener(BlazorWebView webView, AView view) : Java.Lang.Object, global::Android.Views.ViewTreeObserver.IOnGlobalLayoutListener
    {
        private double _bottom;

        public void OnGlobalLayout()
        {
            if (ViewCompat.GetRootWindowInsets(view) is not { } insets)
            {
                return;
            }

            var keyboard = insets.GetInsets(WindowInsetsCompat.Type.Ime()).Bottom;
            var navigation = insets.GetInsets(WindowInsetsCompat.Type.NavigationBars()).Bottom;
            var density = view.Resources?.DisplayMetrics?.Density ?? 1f;
            var bottom = Math.Max(0, keyboard - navigation) / density;
            if (Math.Abs(bottom - _bottom) < 1)
            {
                return; // nothing changed: setting the margin again would only start another layout pass
            }

            _bottom = bottom;
            webView.Margin = new Thickness(0, 0, 0, bottom);
        }
    }
}
