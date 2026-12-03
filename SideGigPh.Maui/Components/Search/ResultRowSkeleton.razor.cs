using Microsoft.AspNetCore.Components;

namespace SideGigPh.Maui.Components.Search;

/// <summary>
/// A gray stand-in shaped like a <see cref="ResultRow"/>: while search results load (animated), and as the other
/// workers around the worker's own row in <see cref="Shared.ListingPreview"/> (still: we never show invented workers).
/// </summary>
public partial class ResultRowSkeleton : ComponentBase
{
    /// <summary>True while something is loading (a soft wave); false for a still placeholder.</summary>
    [Parameter] public bool Animated { get; set; } = true;

    /// <summary>Draw the row's bottom line, as in a results list.</summary>
    [Parameter] public bool Divider { get; set; } = true;

    private MudBlazor.Animation AnimationKind => Animated ? MudBlazor.Animation.Wave : MudBlazor.Animation.False;

    private string RowClass => Divider ? "py-4 border-b border-solid mud-border-lines-default" : "py-4";
}
