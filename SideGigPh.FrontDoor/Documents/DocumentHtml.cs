using System.Collections.Concurrent;
using Markdig;

namespace SideGigPh.FrontDoor.Documents;

/// <summary>
/// Turns a <see cref="SiteDocument"/>'s Markdown into HTML, once per page. Links between the files (<c>privacy-policy.md</c>)
/// become the site's own addresses (<c>/privacy</c>), so the same files read correctly on GitHub and on tarbaho.com.
/// </summary>
public static class DocumentHtml
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UsePipeTables().UseAutoLinks().Build();
    private static readonly ConcurrentDictionary<string, string> Cache = new();

    public static string For(SiteDocument document) => Cache.GetOrAdd(document.Path, _ => Render(document));

    private static string Render(SiteDocument document)
    {
        using var stream = typeof(DocumentHtml).Assembly.GetManifestResourceStream($"documents/{document.File}")
            ?? throw new InvalidOperationException($"documents/{document.File} isn't embedded (SideGigPh.FrontDoor.csproj).");
        using var reader = new StreamReader(stream);
        var markdown = reader.ReadToEnd();
        foreach (var other in SiteDocument.All)
        {
            markdown = markdown.Replace($"]({other.File}", $"](/{other.Path}", StringComparison.Ordinal);
        }

        return Markdown.ToHtml(markdown, Pipeline);
    }
}
