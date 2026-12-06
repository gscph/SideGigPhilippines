using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using SideGigPh.Contracts;
using SideGigPh.Maui.Models;

namespace SideGigPh.Maui.Services.Api;

/// <summary>
/// <see cref="IChatRepository"/> on SideGigPh.Api (<c>chats</c>). The server saves a message and the chat's new last
/// message in one transaction, and only lets the two people in a chat read or write it. Live updates while a chat is
/// open are a light poll of the chat (<see cref="WatchInterval"/>), paused while the app is hidden (<see cref="AppVisibility"/>).
/// </summary>
public sealed class ApiChatRepository(
    ApiClient api, AppVisibility visibility, ILogger<ApiChatRepository> logger, TimeProvider? clock = null, KeptListings? kept = null) : IChatRepository
{
    /// <summary>How often an open chat checks for a new message.</summary>
    public static readonly TimeSpan WatchInterval = TimeSpan.FromSeconds(5);

    private readonly AppVisibility _visibility = visibility;
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;
    private readonly KeptListings _listings = kept ?? new KeptListings();

    public Task<IReadOnlyList<Chat>> GetInboxAsync(string personId, ChatSide side, string? beforeChatId = null) => api.ReadAsync<IReadOnlyList<Chat>>(async () =>
        (await ReadInboxAsync(side, beforeChatId)).Select(dto => dto.ToModel()).ToList(),
        [], $"the {side} Inbox of {personId}");

    /// <summary>The page with each worker's listing, which is kept (<see cref="KeptListings"/>): opening their profile or chat next reads nothing.</summary>
    public Task<IReadOnlyList<SeekerInboxChat>> GetSeekerInboxAsync(string seekerId, string? beforeChatId = null) => api.ReadAsync<IReadOnlyList<SeekerInboxChat>>(async () =>
        (await ReadInboxAsync(ChatSide.Seeker, beforeChatId)).Select(dto =>
        {
            var pro = dto.Professional?.ToModel();
            if (pro is not null)
            {
                _listings.Keep(pro);
            }

            return new SeekerInboxChat(dto.ToModel(), pro);
        }).ToList(),
        [], $"the Seeker Inbox of {seekerId}");

    private async Task<List<ChatDto>> ReadInboxAsync(ChatSide side, string? beforeChatId) =>
        await api.GetAsync($"chats?side={side.ToWire()}&take={Paging.Inbox}"
            + (beforeChatId is null ? string.Empty : $"&before={ApiClient.Escape(beforeChatId)}"), ApiJson.Default.ListChatDto) ?? [];

    public Task<Chat?> GetAsync(string chatId) => api.ReadAsync(async () =>
        (await api.GetAsync($"chats/{ApiClient.Escape(chatId)}", ApiJson.Default.ChatDto))?.ToModel(),
        null, $"chat {chatId}");

    public Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(string chatId, string? beforeMessageId = null) => api.ReadAsync<IReadOnlyList<ChatMessage>>(async () =>
        (await api.GetAsync($"chats/{ApiClient.Escape(chatId)}/messages?take={Paging.Messages}"
            + (beforeMessageId is null ? string.Empty : $"&before={ApiClient.Escape(beforeMessageId)}"), ApiJson.Default.ListMessageDto) ?? []).Select(dto => dto.ToModel()).ToList(),
        [], $"the messages of chat {chatId}");

    public async Task<Chat> SendAsync(Chat chat, ChatMessage message)
    {
        using var response = await api.SendJsonAsync(HttpMethod.Post, $"chats/{ApiClient.Escape(chat.Id)}/messages",
            chat.ToSendRequest(message), ApiJson.Default.SendMessageRequest);
        await api.EnsureWrittenAsync(response, $"send a message in chat {chat.Id}");
        var saved = await response.Content.ReadFromJsonAsync(ApiJson.Default.ChatDto)
            ?? throw new HttpRequestException("The API sent an empty answer to a message.");
        return saved.ToModel();
    }

    public async Task MarkReadAsync(string chatId, ChatSide side)
    {
        try
        {
            using var response = await api.SendAsync(HttpMethod.Post, $"chats/{ApiClient.Escape(chatId)}/read?side={side.ToWire()}");
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("API: couldn't mark chat {ChatId} read: {Status}.", chatId, (int)response.StatusCode);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Harmless: the next time the chat opens marks it read.
            logger.LogWarning(ex, "API: couldn't mark chat {ChatId} read.", chatId);
        }
    }

    /// <summary>Calls <paramref name="changed"/> when the chat's last message changes, checking every <see cref="WatchInterval"/>.</summary>
    public IDisposable Watch(string chatId, string? lastMessageId, Action<Chat> changed) => new ChatPoll(this, chatId, lastMessageId, changed);

    public async Task DeleteForPersonAsync(string personId)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, "chats/mine");
        await api.EnsureWrittenAsync(response, "delete my chats");
    }

    /// <summary>Polls one chat until disposed. A failed check (offline) is skipped; the next one tries again.</summary>
    private sealed class ChatPoll : IDisposable
    {
        private readonly CancellationTokenSource _stop = new();

        public ChatPoll(ApiChatRepository chats, string chatId, string? lastMessageId, Action<Chat> changed) =>
            _ = RunAsync(chats, chatId, lastMessageId, changed, _stop.Token);

        public void Dispose() => _stop.Cancel();

        private static async Task RunAsync(ApiChatRepository chats, string chatId, string? last, Action<Chat> changed, CancellationToken stop)
        {
            try
            {
                // The page has just read the messages, so only a later one counts.
                using var timer = new PeriodicTimer(WatchInterval, chats._clock);
                while (await timer.WaitForNextTickAsync(stop))
                {
                    // Hidden (screen off, another app): skip; the first tick after the app comes back checks.
                    if (chats._visibility.IsVisible && await chats.GetAsync(chatId) is { } chat && chat.LastMessage.Id != last)
                    {
                        last = chat.LastMessage.Id;
                        changed(chat);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Disposed: the chat page closed.
            }
        }
    }
}
