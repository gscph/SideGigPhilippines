using Microsoft.AspNetCore.Components;
using SideGigPh.FrontDoor.Documents;

namespace SideGigPh.FrontDoor.Pages;

/// <summary>
/// The privacy policy, terms, "your data" (account deletion) and help pages: <c>docs/legal/*.md</c> as web pages,
/// prerendered at publish so they open without JavaScript (Google Play's and Apple's reviewers, the app's in-app browser).
/// Each Markdown file starts with its own h1.
/// </summary>
public partial class DocumentPage
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private SiteDocument _document = SiteDocument.Privacy;

    protected override void OnParametersSet() =>
        _document = SiteDocument.Find(Navigation.ToBaseRelativePath(Navigation.Uri)) ?? SiteDocument.Privacy;
}
