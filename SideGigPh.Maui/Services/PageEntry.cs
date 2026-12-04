using MobileAppTheme.Auth;

namespace SideGigPh.Maui.Services;

/// <summary>
/// What a side's page checks before it shows: someone is signed in (else the sign-in step), and that side's workspace
/// loaded, i.e. its interview is finished (else <c>/</c>, where launch picks up). Used by both tab layouts and by the
/// full-screen pages outside them (the chats, a worker's profile), which a notification or Back can open directly.
/// </summary>
public static class PageEntry
{
    /// <returns>Where to go instead, or null when the page may show.</returns>
    public static async Task<string?> RedirectAsync(SignInGate gate, Func<Task<bool>> ensureLoaded) =>
        await gate.RedirectAsync("/") ?? (await ensureLoaded() ? null : "/");
}
