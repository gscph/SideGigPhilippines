using Microsoft.AspNetCore.Components;
using MobileAppTheme.Branding;
using MobileAppTheme.Localization;

namespace MobileAppTheme.Components.Shared;

/// <summary>
/// The brand splash: logo and name (<see cref="BrandMark"/>), a line under them, an optional softer second line,
/// a small spinner, the brand's optional credit (<see cref="AppBrand.SplashCredit"/>) and the build's version (<see cref="AppBrand.Version"/>, muted). The launch screen shows it while the app starts (the
/// app's only full-screen wait: pages that load show skeletons, a tapped action waits in its button, <see cref="BusyText"/>).
/// </summary>
public partial class SplashScreen : ComponentBase
{
    [Inject] private AppBrand Brand { get; set; } = default!;

    [Inject] private AppText T { get; set; } = default!;

    [Parameter] public string? Line { get; set; }

    [Parameter] public string? SubLine { get; set; }

    [Parameter] public string? Class { get; set; } = "full-screen";
}
