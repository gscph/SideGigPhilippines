using Microsoft.AspNetCore.Components;
using MobileAppTheme.Localization;

namespace MobileAppTheme.Components.Shared;

/// <summary>
/// A home-page section, Airbnb style: a bold heading on the left and, when the section has a full page, an underlined
/// "Show all" on the right that opens it.
/// </summary>
public partial class HomeSection : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;

    [Parameter, EditorRequired] public string Title { get; set; } = string.Empty;

    /// <summary>The full page for this section; "Show all" links there when set. Leave it null while the section is empty.</summary>
    [Parameter] public string? Href { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
}
