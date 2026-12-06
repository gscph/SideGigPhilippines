using Microsoft.AspNetCore.Components;
namespace MobileAppTheme.Components.Shared;

/// <summary>
/// A filter or picker shown as a chip with its current value ("📍 Downtown ▾"); tapping it lists the
/// choices. Long lists scroll.
/// MudBlazor 9 leaves a custom activator to open the menu itself (<c>context.ToggleAsync</c>): without it the chip
/// showed but tapping it did nothing.
/// </summary>
public partial class FilterMenu : ComponentBase
{
    /// <summary>Taller lists scroll inside the menu instead of running off the screen.</summary>
    private const int MaxListHeight = 360;

    [Parameter, EditorRequired] public IReadOnlyList<ChoiceItem> Options { get; set; } = [];

    [Parameter, EditorRequired] public string Icon { get; set; } = string.Empty;

    /// <summary>What the filter is ("Town"), for screen readers.</summary>
    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;

    [Parameter] public string? SelectedId { get; set; }

    [Parameter] public EventCallback<string> OnPick { get; set; }

    private string SelectedLabel => Options.FirstOrDefault(option => option.Id == SelectedId)?.Label ?? Label;
}
