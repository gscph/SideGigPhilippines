using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Inbox;

/// <summary>
/// The Seeker's chat with one skilled worker, where Contact lands. The first message is already
/// written from their search (job, town, how soon), so starting is one tap on Send. Once they pick the
/// worker's offer, Call and Text open the phone's apps (the number is never shown here) and a call is logged in the chat. The worker's replies appear here as they arrive. A full screen outside the
/// tab shell (<see cref="ChatScreen"/>), so it loads <see cref="SeekerWorkspace"/> and listens for notifications itself.
/// </summary>
public partial class ThreadPage : ComponentBase, IDisposable
{
    [Inject] private SeekerWorkspace Workspace { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private IScrollManager Scroll { get; set; } = default!;
    [Inject] private ILogger<ThreadPage> Logger { get; set; } = default!;
    [Inject] private ChatAlerts Alerts { get; set; } = default!;
    [Inject] private JobBoard Board { get; set; } = default!;
    [Inject] private PickedContact Contact { get; set; } = default!;
    [Inject] private AppVisibility Visibility { get; set; } = default!;
    [Inject] private SignInGate Gate { get; set; } = default!;
    [Inject] private INetworkStatus Network { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    [Parameter] public string Id { get; set; } = string.Empty;

    private ProfessionalListing? _pro;

    /// <summary>
    /// The messages didn't come (a failed read comes back empty): offline, or the Inbox has this chat. The page says so
    /// with Try again instead of looking like a new chat with a first message ready to send again.
    /// </summary>
    private bool _failed;

    /// <summary>Call and Text show: the Seeker picked their offer on a post. The page never holds the number (<see cref="PickedContact"/>).</summary>
    private bool _canContact;

    /// <summary>The picked jobs with this pro, watched while the newest waits on the worker (marking done sends no message).</summary>
    private PickedJobsTracker? _jobs;

    /// <summary>The newest picked job with this pro (null when the Seeker never picked their offer).</summary>
    private PickedJob? Job => _jobs?.Newest;
    private ChatHistory _history = ChatHistory.Empty;
    private IDisposable? _watch;
    private IDisposable? _alerts;
    private string? _message;
    private string? _error;
    private bool _loading = true;
    private bool _busy;

    /// <summary>A message was just added at the bottom: scroll to it after the next render.</summary>
    private bool _scrollToEnd;

    protected override void OnInitialized()
    {
        // A push for another chat or an offer opens it; the Inbox is read again for the Inbox's dot.
        _alerts = Alerts.Attach(() => Task.WhenAll(Workspace.RefreshActivityAsync(), Board.LoadMineAsync()), path => InvokeAsync(() => Nav.NavigateTo(path)));
        Workspace.Changed += ShowUnread;
    }

    /// <summary>A chat read here leaves the tray and the app icon's badge at once, as the tab layouts do.</summary>
    private void ShowUnread() => Alerts.ShowUnread(Workspace.UnreadChatIds);

    protected override async Task OnParametersSetAsync()
    {
        // Signed out (e.g. "Sign in with this number", then Back to this chat): sign in first, as the tab layouts do.
        if (await PageEntry.RedirectAsync(Gate, Workspace.EnsureLoadedAsync) is { } away)
        {
            Nav.NavigateTo(away, replace: true);
            return;
        }

        _loading = true;
        _error = null;
        _jobs?.Dispose();
        _jobs = null;
        _watch?.Dispose();
        await LoadAsync();
        _loading = false;
    }

    private async Task LoadAsync()
    {
        _pro = Workspace.ThreadWith(Id)?.Pro ?? await Workspace.GetProAsync(Id);
        _canContact = false;
        if (_pro is not null)
        {
            // Any completed job (an earlier one too) lets the Seeker review at once.
            var proId = Id;
            _jobs = new PickedJobsTracker(Board, Visibility, proId, Redraw,
                jobs => { if (jobs.Any(job => job.IsCompleted)) { Workspace.CompletedJobWith(proId); } }, linkChanged: RecheckContactAsync);
            var read = Workspace.MarkReadAsync(Id);
            var canContact = Contact.IsOpenAsync(Id);
            var jobs = _jobs.LoadAsync();
            _history = await Workspace.GetMessagesAsync(Id);
            _failed = _history.Count == 0 && (!Network.IsOnline || Workspace.ThreadWith(Id) is not null);
            _message = _history.Count == 0 && !_failed ? Workspace.DefaultMessage(_pro) : null;
            if (!_failed)
            {
                _watch = Workspace.WatchChat(Id, _history.LastId, chat => InvokeAsync(() => ReloadAsync(chat)));
            }

            _canContact = await canContact;
            await jobs;
            await read;
        }
    }

    /// <summary>
    /// The worker didn't load. A failed read comes back as no worker, so offline the page says "No internet" with Try
    /// again (the <see cref="EmptyState"/>), never "not found", and reads the chat again once back online.
    /// </summary>
    private async Task RetryAsync()
    {
        _loading = true;
        _watch?.Dispose();
        await LoadAsync();
        _loading = false;
    }

    private async Task SendAsync()
    {
        if (_busy)
        {
            return; // a second tap before the button re-rendered as disabled
        }

        _busy = true;
        _error = null;
        try
        {
            Show(await Workspace.SendAsync(_pro!, _message!));
            _message = null;

            // Now there's a reply to wait for: allow the red dot on the app icon (asked once; the system remembers).
            _ = Alerts.AskAsync();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Sending a chat message to {ProfessionalId} failed.", Id);
            _error = T.Get(Copy.SendFailed);
        }
        finally
        {
            _busy = false;
        }
    }

    /// <summary>The dialer opened (<see cref="ContactButtons"/>): the call is logged in the chat.</summary>
    private async Task CalledAsync()
    {
        try
        {
            Show(await Workspace.LogCallAsync(_pro!));
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "The call wasn't logged in the chat");
        }
    }

    private void ShowProblem(string? message) => _error = message;

    private Task Redraw(Action change) => InvokeAsync(() =>
    {
        change();
        StateHasChanged();
    });

    private void JobChanged(PickedJob job) => _jobs?.Changed(job);

    /// <summary>
    /// The card called the job off: drop it (Call and Text are checked again when no pick links the two any more) and
    /// send the worker the reason in this chat.
    /// </summary>
    private async Task JobCancelledAsync(string message)
    {
        _jobs?.Cancelled();
        _message = message;
        await SendAsync();
    }

    /// <summary>A pick started or stopped linking the two (made, or called off by either side): Call and Text follow.</summary>
    private async Task RecheckContactAsync()
    {
        var proId = Id;
        var open = await Contact.IsOpenAsync(proId);
        await Redraw(() =>
        {
            if (proId == Id)
            {
                _canContact = open; // else the page moved on to another chat meanwhile
            }
        });
    }

    /// <summary>
    /// The household sent the worker its exact place: "Customer's location" in the chat, which the worker taps to open
    /// it in a map app, and which rings the worker's phone.
    /// </summary>
    private async Task LocationSharedAsync()
    {
        try
        {
            Show(await Workspace.SendPinAsync(_pro!));
        }
        catch (Exception ex)
        {
            // The place is on the worker's card already; only the chat line didn't go.
            Logger.LogError(ex, "Sending the location message to {ProfessionalId} failed.", Id);
            _error = T.Get(Copy.SendFailed);
        }
    }

    /// <summary>The message the server just saved, added under the others (no need to read them all again).</summary>
    private void Show(ChatMessage message)
    {
        _history = _history.With(message);
        _scrollToEnd = true;
    }

    /// <summary>The chat got a message: show it and mark it read. Our own, already shown, needs nothing.</summary>
    private async Task ReloadAsync(Chat chat)
    {
        Workspace.ChatChanged(chat);
        if (_history.Contains(chat.LastMessage.Id))
        {
            return;
        }

        _history = await Workspace.NewMessagesAsync(Id, _history);
        _scrollToEnd = true;
        await Workspace.MarkReadAsync(Id);

        // A new message may come with a pick made meanwhile.
        if (_jobs is not null)
        {
            await _jobs.RefreshAsync();
        }

        StateHasChanged();
    }

    /// <summary>The person scrolled to the top: the page of messages before the oldest one goes above.</summary>
    private async Task LoadOlderAsync()
    {
        var chatId = Id;
        var older = await Workspace.OlderMessagesAsync(chatId, _history);
        if (chatId == Id)
        {
            _history = older;
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_scrollToEnd)
        {
            _scrollToEnd = false;
            await Scroll.ScrollToBottomAsync("html", ScrollBehavior.Smooth);
        }
    }

    public void Dispose()
    {
        Workspace.Changed -= ShowUnread;
        _alerts?.Dispose();
        _watch?.Dispose();
        _jobs?.Dispose();
    }
}
