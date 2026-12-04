using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Services;

namespace SideGigPh.Maui.Components.Inbox;

/// <summary>
/// The Seeker's Inbox: one chat per skilled worker they contacted, most recent message first. Redraws when the
/// workspace changes (a push re-read the Inbox while it is open), like the worker's.
/// </summary>
public partial class InboxPage : ComponentBase, IDisposable
{
    [Inject] private SeekerWorkspace Workspace { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;

    protected override Task OnInitializedAsync()
    {
        Workspace.Changed += OnChanged;
        return Workspace.RefreshIfStaleAsync();
    }

    public void Dispose() => Workspace.Changed -= OnChanged;

    private void OnChanged() => _ = InvokeAsync(StateHasChanged);
}
