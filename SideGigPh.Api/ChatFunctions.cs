using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using SideGigPh.AzureSQL;
using SideGigPh.Contracts;

namespace SideGigPh.Api;

/// <summary>In-app chat. Every call is about the caller's own chats; nobody else's can be read.</summary>
public sealed class ChatFunctions(
    FirebaseTokenValidator auth, ChatStore chats, ChatNotifier notifier, UserStore users, ProfessionalStore professionals, CallerLimits limits)
{
    /// <summary>
    /// <c>GET chats?side=seeker&amp;take=30&amp;before={chatId}</c> (or <c>side=professional</c>): one page of the caller's
    /// Inbox on that side, newest first (<c>take</c> left out: <see cref="Paging.Inbox"/>). A Seeker's page carries each
    /// worker's listing (<see cref="ChatDto.Professional"/>, read for the whole page at once), so the app doesn't read
    /// the workers one by one. A Skilled Worker reading theirs is active on the app (<see cref="UserStore.TouchAsync"/>,
    /// ranked in search).
    /// </summary>
    [Function("GetInbox")]
    public async Task<IActionResult> Inbox(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "chats")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        if (Side(request) is not { } asSeeker)
        {
            return ApiResults.BadRequest("side-required");
        }

        if (Take(request, Paging.Inbox) is not { } take)
        {
            return ApiResults.BadRequest(ApiErrors.Invalid("take"));
        }

        if (!asSeeker)
        {
            await users.TouchAsync(uid, cancellationToken);
        }

        string? before = request.Query["before"];
        var page = await chats.InboxAsync(uid, asSeeker, take, string.IsNullOrEmpty(before) ? null : before, cancellationToken);
        if (!asSeeker || page.Count == 0)
        {
            return new OkObjectResult(page);
        }

        // Published listings only: a worker who took theirs down gets none, and the app leaves their chat out.
        var listings = (await professionals.GetManyAsync([.. page.Select(chat => chat.ProfessionalId).Distinct()], cancellationToken))
            .ToDictionary(listing => listing.Id);
        return new OkObjectResult(page.Select(chat => chat with { Professional = listings.GetValueOrDefault(chat.ProfessionalId) }).ToList());
    }

    /// <summary>
    /// The <c>take</c> query value (<paramref name="missing"/> when left out), or null when it isn't a positive whole
    /// number (a bad request).
    /// </summary>
    private static int? Take(HttpRequest request, int missing) =>
        !request.Query.ContainsKey("take") ? missing
        : int.TryParse(request.Query["take"], out var count) && count >= 1 ? count
        : null;

    [Function("GetChat")]
    public async Task<IActionResult> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "chats/{chatId}")] HttpRequest request,
        string chatId,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        return await chats.GetAsync(chatId, uid, cancellationToken) is { } chat ? new OkObjectResult(chat) : new NotFoundResult();
    }

    /// <summary>
    /// <c>GET chats/{chatId}/messages?take=20&amp;before={messageId}</c>: one page of messages, oldest first: the newest
    /// <c>take</c> before message <c>before</c> (or the latest without it); <c>take</c> left out: <see cref="Paging.Messages"/>.
    /// </summary>
    [Function("GetChatMessages")]
    public async Task<IActionResult> Messages(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "chats/{chatId}/messages")] HttpRequest request,
        string chatId,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        if (Take(request, Paging.Messages) is not { } take)
        {
            return ApiResults.BadRequest(ApiErrors.Invalid("take"));
        }

        string? before = request.Query["before"];
        return await chats.MessagesAsync(chatId, uid, take, string.IsNullOrEmpty(before) ? null : before, cancellationToken) is { } messages
            ? new OkObjectResult(messages)
            : new NotFoundResult();
    }

    /// <summary>
    /// Sends a message; the first one creates the chat. Tells the other person (<see cref="ChatNotifier"/>). Answers with
    /// the chat as saved, or <c>429</c> past <see cref="Limited.Message"/> / <see cref="Limited.NewChat"/>.
    /// </summary>
    [Function("SendChatMessage")]
    public async Task<IActionResult> Send(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "chats/{chatId}/messages")] HttpRequest request,
        string chatId,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        if (!limits.TryTake(Limited.Message, uid))
        {
            return ApiResults.TooMany();
        }

        if (await ApiResults.ReadAsync<SendMessageRequest>(request, cancellationToken) is not { } message)
        {
            return ApiResults.BadRequest();
        }

        var result = await chats.SendAsync(chatId, uid, message, () => limits.TryTake(Limited.NewChat, uid), cancellationToken);
        if (result is { Outcome: SendOutcome.Sent, IsNew: true, Chat: { } sent })
        {
            await notifier.NotifyAsync(sent, uid, cancellationToken);
        }

        return result.Outcome switch
        {
            SendOutcome.Sent => new OkObjectResult(result.Chat),
            SendOutcome.Forbidden => new StatusCodeResult(StatusCodes.Status403Forbidden),
            SendOutcome.NoListing => new NotFoundResult(),
            SendOutcome.Blocked => ApiResults.Forbidden(ApiErrors.Blocked),
            SendOutcome.TooManyChats => ApiResults.TooMany(),
            _ => ApiResults.BadRequest(),
        };
    }

    /// <summary><c>POST chats/{chatId}/read?side=…</c>: the caller has read the chat (clears their unread badge).</summary>
    [Function("MarkChatRead")]
    public async Task<IActionResult> MarkRead(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "chats/{chatId}/read")] HttpRequest request,
        string chatId,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        if (Side(request) is not { } asSeeker)
        {
            return ApiResults.BadRequest("side-required");
        }

        return await chats.MarkReadAsync(chatId, uid, asSeeker, cancellationToken) ? new NoContentResult() : new NotFoundResult();
    }

    /// <summary>Deletes every chat the caller is in (Start over).</summary>
    [Function("DeleteMyChats")]
    public async Task<IActionResult> DeleteMine(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "chats/mine")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        if (await auth.GetUidAsync(request, cancellationToken) is not { } uid)
        {
            return new UnauthorizedResult();
        }

        await chats.DeleteForPersonAsync(uid, cancellationToken);
        return new NoContentResult();
    }

    /// <summary>The <c>side</c> query value: true for the Seeker side, false for the Skilled Worker side, null when missing.</summary>
    private static bool? Side(HttpRequest request) => request.Query["side"].ToString() switch
    {
        Wire.Seeker => true,
        Wire.Professional => false,
        _ => null,
    };
}
