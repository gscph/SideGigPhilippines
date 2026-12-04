namespace SideGigPh.FrontDoor.Documents;

/// <summary>
/// One of the site's text pages: its address on tarbaho.com, its Markdown file in <c>docs/legal/</c> (embedded at build,
/// csproj) and its title. These addresses are the ones the app, Google Play, App Store Connect and Firebase link to.
/// </summary>
public sealed record SiteDocument(string Path, string File, string Title)
{
    public static readonly SiteDocument Privacy = new("privacy", "privacy-policy.md", "Privacy Policy");
    public static readonly SiteDocument Terms = new("terms", "terms-of-service.md", "Terms of Service");
    public static readonly SiteDocument Data = new("data", "data-handling.md", "Your Data");
    public static readonly SiteDocument Help = new("help", "help.md", "Help");

    public static readonly IReadOnlyList<SiteDocument> All = [Privacy, Terms, Data, Help];

    /// <summary>The page's full address, canonical host (www).</summary>
    public string Url => $"https://www.tarbaho.com/{Path}";

    /// <summary>The page at this site-relative path (<c>privacy</c>, <c>/terms/</c>), or null.</summary>
    public static SiteDocument? Find(string path)
    {
        var clean = path.Split('?', '#')[0].Trim('/');
        return All.FirstOrDefault(document => string.Equals(document.Path, clean, StringComparison.OrdinalIgnoreCase));
    }
}
