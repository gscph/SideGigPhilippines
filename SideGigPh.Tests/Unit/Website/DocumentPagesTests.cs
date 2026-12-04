using FluentAssertions;
using SideGigPh.FrontDoor.Documents;
using Xunit;

namespace SideGigPh.Tests.Unit.Website;

/// <summary>
/// The website's privacy, terms, your data and help pages (SideGigPh.FrontDoor's DocumentView, from docs/legal/): the app,
/// Google Play, App Store Connect and Firebase link to them, so each must render whole, with no placeholder left.
/// </summary>
public class DocumentPagesTests
{
    [Theory]
    [InlineData("privacy", "Privacy Policy")]
    [InlineData("terms", "Terms of Service")]
    [InlineData("data", "Delete your account")]
    [InlineData("help", "Help and common questions")]
    public void EachPage_RendersItsWholeText(string path, string mustSay)
    {
        var document = SiteDocument.All.Single(d => d.Path == path);

        var html = DocumentHtml.For(document);
        html.Should().Contain(mustSay).And.Contain("Joseph F. Cadiao")
            .And.NotContain("[", "every placeholder is filled")
            .And.NotContain(".md\"", "links between the pages point at the site's own addresses");
    }

    [Fact]
    public void Addresses_AreOnTheCanonicalHost() =>
        SiteDocument.All.Select(d => d.Url).Should().OnlyContain(url => url.StartsWith("https://www.tarbaho.com/", StringComparison.Ordinal));
}
