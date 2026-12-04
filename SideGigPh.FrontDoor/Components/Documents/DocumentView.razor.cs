using Microsoft.AspNetCore.Components;
using SideGigPh.FrontDoor.Documents;

namespace SideGigPh.FrontDoor.Components.Documents;

/// <summary>
/// One text page: <c>docs/legal/*.md</c> as HTML, with its title and canonical address. Each address has its own thin
/// page that passes its <see cref="SiteDocument"/> (Pages/PrivacyPage…), so moving from one to another inside the site
/// (a link in the text, the footer) renders the new page instead of keeping the old one. Each Markdown file starts
/// with its own h1.
/// </summary>
public partial class DocumentView
{
    [Parameter, EditorRequired] public SiteDocument Document { get; set; } = default!;
}
