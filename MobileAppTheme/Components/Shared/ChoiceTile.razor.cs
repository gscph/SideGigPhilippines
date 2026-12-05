using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MobileAppTheme.Components.Shared;

/// <summary>
/// One answer in <see cref="ChoiceTiles"/>, Airbnb style: a bordered row with the label (and hint)
/// on the left and the icon on the right; the chosen one gets an ink border and a gray tint.
/// </summary>
public partial class ChoiceTile : ComponentBase
{
    [Parameter, EditorRequired] public ChoiceItem Item { get; set; } = default!;

    [Parameter] public bool Selected { get; set; }

    /// <summary>A "pick all that apply" tile: a checkbox before the label shows that several may be picked.</summary>
    [Parameter] public bool Multiple { get; set; }

    [Parameter] public EventCallback<string> OnPick { get; set; }

    private string CheckIcon => Selected ? Icons.Material.Rounded.CheckBox : Icons.Material.Rounded.CheckBoxOutlineBlank;

    private string CssClass => Selected ? "choice-tile choice-tile-selected" : "choice-tile";
}
