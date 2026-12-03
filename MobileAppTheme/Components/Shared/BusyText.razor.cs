using Microsoft.AspNetCore.Components;

namespace MobileAppTheme.Components.Shared;

/// <summary>
/// A button's label that turns into a small spinner (in the button's own color) while the tap's work runs, e.g.
/// <c>&lt;MudButton Disabled="_busy" …&gt;&lt;BusyText Busy="_busy" Text="Send" /&gt;&lt;/MudButton&gt;</c>. The app
/// has no full-screen loading screen: a tapped action waits in its button, a loading page shows skeletons.
/// </summary>
public partial class BusyText : ComponentBase
{
    /// <summary>The label, also read aloud for the spinner.</summary>
    [Parameter, EditorRequired] public string Text { get; set; } = string.Empty;

    [Parameter] public bool Busy { get; set; }
}
