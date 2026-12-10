using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace SideGigPh.FrontDoor.Components.Landing;

/// <summary>
/// The sticky purple top bar (it runs into the hero band): logo (back to the top), section links on wide screens, the language toggle and a small
/// "Download" button, hidden while the hero's download card is on screen so it never points at itself.
/// </summary>
public partial class SiteHeader : IAsyncDisposable
{
    [Inject] private PageScript Script { get; set; } = default!;

    private DotNetObjectReference<SiteHeader>? _listener;
    private bool _cardOnScreen;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        _listener = DotNetObjectReference.Create(this);
        await Script.WatchAsync(Sections.Download, _listener);
    }

    /// <summary>Called by frontdoor.js as the download card scrolls in and out of view.</summary>
    [JSInvokable]
    public void SectionVisible(bool visible)
    {
        if (visible == _cardOnScreen)
        {
            return;
        }

        _cardOnScreen = visible;
        StateHasChanged();
    }

    private Task ToTopAsync() => Script.ScrollToTopAsync();

    private Task ScrollAsync(string section) => Script.ScrollToAsync(section);

    private Task ToDownloadAsync() => Script.ScrollToAsync(Sections.Download, center: true);

    public async ValueTask DisposeAsync()
    {
        await Script.UnwatchAsync(Sections.Download);
        _listener?.Dispose();
        Dispose();
    }
}
