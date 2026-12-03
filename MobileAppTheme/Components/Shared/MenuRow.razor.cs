using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MobileAppTheme.Components.Shared;

/// <summary>One row of a settings-style list (Airbnb's Profile tab): icon, label, optional second line, optional status mark, chevron, hairline under it.</summary>
public partial class MenuRow : ComponentBase
{
    /// <summary>Where the row goes. Leave it empty for a row that runs <see cref="OnClick"/> instead (e.g. a share sheet).</summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>What a tap does when the row has no <see cref="Href"/>.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    [Parameter, EditorRequired] public string Icon { get; set; } = string.Empty;

    [Parameter, EditorRequired] public string Text { get; set; } = string.Empty;

    [Parameter] public string? SecondaryText { get; set; }

    /// <summary>A red count on the icon; hidden at 0.</summary>
    [Parameter] public int Badge { get; set; }

    /// <summary>A small status mark just before the chevron (e.g. a check once that part is done).</summary>
    [Parameter] public RenderFragment? EndContent { get; set; }
}
