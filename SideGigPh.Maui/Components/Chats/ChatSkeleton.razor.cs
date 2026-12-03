using Microsoft.AspNetCore.Components;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Chats;

/// <summary>What a chat screen shows while its messages load (both sides' chat pages), in place of a loading screen.</summary>
public partial class ChatSkeleton : ComponentBase
{
    [Inject] private AppText T { get; set; } = default!;
}
