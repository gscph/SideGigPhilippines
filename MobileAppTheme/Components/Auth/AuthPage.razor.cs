using Microsoft.AspNetCore.Components;
using MobileAppTheme.Auth;
using MobileAppTheme.Branding;
using MobileAppTheme.Localization;
using MobileAppTheme.Services;

namespace MobileAppTheme.Components.Auth;

/// <summary>
/// The sign-in sheet (<c>/verify</c>, Airbnb's "Log in or sign up"): a welcome line with the brand,
/// then the methods the registered <see cref="IIdentityProvider"/> offers, phone code first for everyone (it also
/// verifies the number), "or", Apple (iOS) and Google below, then the agreement to the terms and privacy policy
/// (<see cref="LegalConsent"/>). After the code is sent the sheet becomes "Confirm your
/// number" with a back arrow to the number; if no code came after <see cref="CodeFallback.ShowAfter"/> (or today's
/// codes are used up), it offers Google / Apple again under "Still no code?". After sign-in, or if the user is already signed in, it asks for their name if the account
/// has none (<see cref="NamePage"/>), else goes where the app's <see cref="IAuthLanding"/> says. With no provider
/// registered it explains that sign-in isn't available.
/// </summary>
public partial class AuthPage : ComponentBase, IDisposable
{
    [Inject] private IIdentityProvider Identity { get; set; } = default!;
    [Inject] private SmsSendLimit Limit { get; set; } = default!;
    [Inject] private TimeProvider Clock { get; set; } = default!;
    [Inject] private IAuthLanding Landing { get; set; } = default!;
    [Inject] private AppBrand Brand { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private IAppAccount Account { get; set; } = default!;

    // What went wrong, worded when the page draws, so the banner follows a language switch.
    private AuthError? _error;
    private PhoneSignIn? _phone;

    // The number the SMS code went to; while set, the sheet is "Confirm your number" with a back arrow.
    private string? _sentTo;

    // When the first code to this number went out (a resend keeps it), and the timer that re-draws the sheet once the
    // other ways in are due (CodeFallback).
    private DateTimeOffset? _sentAt;
    private ITimer? _fallbackTimer;

    // Google / Apple: always on the number step; on the code step only once the code is late or today's are used up.
    private bool ShowOtherMethods => _sentTo is null || CodeFallback.ShowOtherSignIn(
        Clock.GetUtcNow() - (_sentAt ?? Clock.GetUtcNow()), Limit.WaitLeft(_sentTo) is null);

    // Only the code step has somewhere to go back to (the number).
    private EventCallback BackHandler => _sentTo is null
        ? default
        : EventCallback.Factory.Create(this, () => _phone?.UseOtherNumberAsync() ?? Task.CompletedTask);

    // The language picked on the first screen, changed here without going back (iPhones have no Back button).
    private async Task SwitchLanguageAsync()
    {
        if (_phone is { IsBusy: true })
        {
            return; // a code is on its way: rebuilding now would lose the code step it opens
        }

        await Account.SetLanguageAsync(T.Language == AppLanguage.English ? AppLanguage.Taglish : AppLanguage.English);
    }

    private bool HasPhone => Identity.Methods.HasFlag(AuthMethods.Phone);

    private bool HasGoogle => Identity.Methods.HasFlag(AuthMethods.Google);

    private bool HasApple => Identity.Methods.HasFlag(AuthMethods.Apple);

    private bool HasOtherMethod => HasGoogle || HasApple;

    protected override async Task OnInitializedAsync()
    {
        if (Identity.Methods == AuthMethods.None)
        {
            _error = AuthError.NotAvailable;
            return;
        }

        if (await Identity.GetCurrentUserAsync() is { } existing)
        {
            await GoOnAsync(existing);
        }
    }

    private async Task HandleAuthenticatedAsync(AuthResult result)
    {
        if (result is { IsSuccess: true, User: { } user })
        {
            _error = null;
            await GoOnAsync(user);
            return;
        }

        _error = T.Describe(result.Error) is null ? null : result.Error; // a cancel says nothing
    }

    private void SentToChanged(string? number)
    {
        _sentTo = number;
        _error = null;
        if (number is null)
        {
            _sentAt = null;
            StopFallbackTimer();
        }
        else if (_sentAt is null)
        {
            _sentAt = Clock.GetUtcNow();
            _fallbackTimer = Clock.CreateTimer(_ => _ = InvokeAsync(StateHasChanged), null,
                CodeFallback.ShowAfter, Timeout.InfiniteTimeSpan);
        }
    }

    private void StopFallbackTimer()
    {
        _fallbackTimer?.Dispose();
        _fallbackTimer = null;
    }

    public void Dispose() => StopFallbackTimer();

    // A phone sign-in has no name yet: ask for it once, then the app's landing.
    private async Task GoOnAsync(AuthUser user) =>
        Nav.NavigateTo(user.HasName ? await Landing.GetDestinationAsync(user) : AuthRoutes.NamePath, replace: true);
}
