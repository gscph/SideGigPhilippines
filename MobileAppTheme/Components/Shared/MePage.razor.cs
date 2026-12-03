using Microsoft.AspNetCore.Components;
using MobileAppTheme.Branding;
using MobileAppTheme.Localization;
using MobileAppTheme.Services;

namespace MobileAppTheme.Components.Shared;

/// <summary>
/// The Me page frame every side of the app shares: the page title, the side's own sections
/// (<see cref="ChildContent"/>), then what every user has: the app language, "About" (help, share, rate:
/// <see cref="AppBrand.About"/>, <see cref="IDeviceLinks"/>), the legal pages
/// (<see cref="AppBrand.Legal"/>) and Delete account (<see cref="IAppAccount.DeleteAccountAsync"/>), which sends them
/// back to <c>/</c>. There is no Start over: an app that lets one account be several sides switches on its own pages.
/// </summary>
public partial class MePage : ComponentBase
{
    [Inject] private IAppAccount Account { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private BusyIndicator Busy { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private AppBrand Brand { get; set; } = default!;
    [Inject] private IDeviceLinks Links { get; set; } = default!;

    [Parameter, EditorRequired] public string Title { get; set; } = string.Empty;

    /// <summary>The side's own sections, e.g. a profile photo or the name shown to others.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private bool _busy;
    private string? _deleteError;
    private bool _linkBusy;
    private string? _linkError;

    private Task ShareAppAsync() =>
        OpenLinkAsync(() => Links.ShareAsync(Brand.Name, T.Get(Brand.About!.ShareText)));

    private Task RateAppAsync() => OpenLinkAsync(Links.RateAppAsync);

    private async Task OpenLinkAsync(Func<Task<bool>> open)
    {
        if (_linkBusy)
        {
            return; // a second tap before the share sheet or the store opened
        }

        _linkBusy = true;
        _linkError = null;
        try
        {
            // The adapter logs and answers false instead of throwing.
            if (!await open())
            {
                _linkError = T.Get(CommonCopy.AboutLinkFailed);
            }
        }
        finally
        {
            _linkBusy = false;
        }
    }

    private async Task DeleteAccountAsync()
    {
        if (_busy)
        {
            return; // a second tap before the button re-rendered as disabled
        }

        _busy = true;
        _deleteError = null;
        try
        {
            await Busy.RunAsync(Account.DeleteAccountAsync);
        }
        catch (Exception)
        {
            // The account adapter logged it; the person can try again.
            _deleteError = T.Get(CommonCopy.DeleteAccountFailed);
            return;
        }
        finally
        {
            _busy = false;
        }

        Nav.NavigateTo("/", replace: true);
    }
}
