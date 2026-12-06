using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MobileAppTheme.Services;
using MudBlazor;
using SideGigPh.Maui.Models;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Maui.Components.Professional;

/// <summary>
/// The pro's chat with one customer: who they are, the job they need (what, where, how soon,
/// budget, from the customer's answers), the messages, and a box to reply. New messages appear
/// as they arrive. Opening it clears the chat's unread badge. A full screen outside the tab shell
/// (<see cref="ChatScreen"/>), so it loads <see cref="ProWorkspace"/> and listens for notifications itself.
/// </summary>
public partial class ProChatPage : ComponentBase, IDisposable
{
    [Inject] private ProWorkspace Workspace { get; set; } = default!;
    [Inject] private AppText T { get; set; } = default!;
    [Inject] private IScrollManager Scroll { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;
    [Inject] private ILogger<ProChatPage> Logger { get; set; } = default!;
    [Inject] private JobBoard Board { get; set; } = default!;
    [Inject] private PickedContact Contact { get; set; } = default!;
    [Inject] private AppVisibility Visibility { get; set; } = default!;
    [Inject] private SignInGate Gate { get; set; } = default!;
    [Inject] private ChatAlerts Alerts { get; set; } = default!;
    [Inject] private INetworkStatus Network { get; set; } = default!;

    [Parameter] public string ChatId { get; set; } = string.Empty;

    private Chat? _chat;

    /// <summary>Call and Text show: the customer picked this worker's offer on a post. The page never holds the number (<see cref="PickedContact"/>).</summary>
    private bool _canContact;

    /// <summary>The picked jobs with this customer, watched while the newest waits on them (marking done sends no message).</summary>
    private PickedJobsTracker? _jobs;

    /// <summary>The newest picked job with this customer (null when they never picked this worker's offer).</summary>
    private PickedJob? Job => _jobs?.Newest;
    private ChatHistory _history = ChatHistory.Empty;
    private IDisposable? _watch;
    private IDisposable? _alerts;
    private string? _message;
    private string? _error;
    private bool _busy;

    /// <summary>A message was just added at the bottom: scroll to it after the next render.</summary>
    private bool _scrollToEnd;

    /// <summary>The messages have loaded, so the list can open scrolled to the newest.</summary>
    private bool _loaded;

    /// <summary>The chat couldn't be read while offline: "No internet" with Try again, not an endless skeleton.</summary>
    private bool _offline;

    protected override void OnInitialized()
    {
        // A push for another chat or a new request opens it; the Inbox and the Requests feed are read again.
        _alerts = Alerts.Attach(() => Task.WhenAll(Workspace.RefreshActivityAsync(), Board.LoadFeedAsync()), path => InvokeAsync(() => Nav.NavigateTo(path)));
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

        _error = null;
        await OpenAsync();
    }

    /// <summary>
    /// Reads the chat and starts watching it. A failed read comes back as no chat: offline the page stays with "No
    /// internet" and Try again (and reads it again by itself once back online), so a notification tapped offline isn't
    /// lost; online a chat that isn't there goes back to the Inbox.
    /// </summary>
    private async Task OpenAsync()
    {
        _loaded = false;
        _offline = false;
        _watch?.Dispose();
        _jobs?.Dispose();
        _jobs = null;
        await LoadAsync();
        if (_chat is null)
        {
            if (Network.IsOnline)
            {
                Nav.NavigateTo(ProRoutes.Inbox, replace: true);
            }
            else
            {
                _offline = true;
            }

            return;
        }

        _loaded = true;
        _watch = Workspace.WatchChat(ChatId, _history.LastId, chat => InvokeAsync(() => ReloadAsync(chat)));
    }

    private Task Redraw(Action change) => InvokeAsync(() =>
    {
        change();
        StateHasChanged();
    });

    private void JobChanged(PickedJob job) => _jobs?.Changed(job);

    /// <summary>
    /// The card called the job off: drop it (Call and Text are checked again when no pick links the two any more) and
    /// send the customer the reason in this chat.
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
        if (_chat is { } chat)
        {
            var open = await Contact.IsOpenAsync(chat.SeekerId);
            await Redraw(() =>
            {
                if (ReferenceEquals(chat, _chat))
                {
                    _canContact = open; // else the page moved on to another chat meanwhile
                }
            });
        }
    }

    private async Task LoadAsync()
    {
        _chat = Workspace.Chats.FirstOrDefault(c => c.Id == ChatId) ?? await Workspace.GetChatAsync(ChatId);
        if (_chat is null)
        {
            return;
        }

        _jobs = new PickedJobsTracker(Board, Visibility, _chat.SeekerId, Redraw, linkChanged: RecheckContactAsync);
        var read = Workspace.MarkReadAsync(ChatId);
        var canContact = Contact.IsOpenAsync(_chat.SeekerId);
        var jobs = _jobs.LoadAsync();
        _history = await Workspace.GetMessagesAsync(ChatId);
        _canContact = await canContact;
        await jobs;
        await read;
    }

    private void ShowProblem(string? message) => _error = message;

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
            var reply = await Workspace.ReplyAsync(_chat!, _message!);
            _history = _history.With(reply);
            _scrollToEnd = true;
            _message = null;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Replying in chat {ChatId} failed.", ChatId);
            _error = T.Get(Copy.SendFailed);
        }
        finally
        {
            _busy = false;
        }
    }

    /// <summary>The chat got a message: show it and mark it read. Our own reply, already shown, needs nothing.</summary>
    private async Task ReloadAsync(Chat chat)
    {
        Workspace.ChatChanged(chat);
        if (_history.Contains(chat.LastMessage.Id))
        {
            return;
        }

        _history = await Workspace.NewMessagesAsync(ChatId, _history);
        _scrollToEnd = true;
        await Workspace.MarkReadAsync(ChatId);

        // The pick's first message: the card appears without reopening.
        if (_jobs is not null)
        {
            await _jobs.RefreshAsync();
        }

        StateHasChanged();
    }

    /// <summary>The person scrolled to the top: the page of messages before the oldest one goes above.</summary>
    private async Task LoadOlderAsync()
    {
        var chatId = ChatId;
        var older = await Workspace.OlderMessagesAsync(chatId, _history);
        if (chatId == ChatId)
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
