using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace SideGigPh.Api;

/// <summary>
/// The old addresses of the public pages, <c>GET legal/privacy|terms|data|help</c>: they live on the website now
/// (<c>https://www.tarbaho.com/privacy</c>…, SideGigPh.FrontDoor's <c>DocumentPage</c>, from <c>docs/legal/</c>), so each
/// answers with a permanent redirect there. Kept for links already out in the world: app builds before the move, store
/// listings until their URLs are changed, shared links.
/// </summary>
public sealed class LegalFunctions
{
    /// <summary>The website that serves the pages (canonical host).</summary>
    internal const string Website = "https://www.tarbaho.com/";

    /// <summary>The pages that moved; any other <c>legal/…</c> is 404.</summary>
    internal static readonly IReadOnlySet<string> Pages = new HashSet<string>(StringComparer.Ordinal) { "privacy", "terms", "data", "help" };

    [Function("GetLegalPage")]
    public Task<IActionResult> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "legal/{page}")] HttpRequest request,
        string page) =>
        Task.FromResult<IActionResult>(Pages.Contains(page)
            ? new RedirectResult(Website + page, permanent: true)
            : new NotFoundResult());
}
