using Microsoft.AspNetCore.Components;
using MobileAppTheme.Branding;

namespace MobileAppTheme.Components.Shared;

/// <summary>The app's logo and name from its <see cref="AppBrand"/> (the splash).</summary>
public partial class BrandMark : ComponentBase
{
    [Inject] private AppBrand Brand { get; set; } = default!;
}
