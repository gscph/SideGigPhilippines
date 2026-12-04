using System.Reflection;
using System.Text.RegularExpressions;
using SideGigPh.Maui.Services;
using SideGigPh.Maui.Services.Localization;

namespace SideGigPh.Tests.Unit.UpdateSafety;

/// <summary>
/// The app is English / Taglish and many workers are not confident English readers. A text with an empty
/// version shows a blank button or title; a text whose {0} is missing in one language shows the wrong words or
/// crashes the formatter. Every string in <c>Copy</c>, the skeleton's <c>CommonCopy</c> and the answer lists is checked.
/// </summary>
public partial class BilingualCopyTests
{
    private sealed record Text(string Name, string English, string Taglish);

    // One test per rule, not one per text: each lists every text that breaks it, so a failure still names them all.
    private static List<Text> AllTexts() =>
        new[] { typeof(Copy), typeof(CommonCopy) }
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.FieldType == typeof(LocalizedText))
                .Select(f => (Field: f, Value: (LocalizedText)f.GetValue(null)!))
                .Select(x => new Text($"{type.Name}.{x.Field.Name}", x.Value.English, x.Value.Taglish)))
            .ToList();

    private static List<Text> AllAnswerLabels() =>
        ReferenceData.Categories
            .Concat(ReferenceData.ServicesByCategory.Values.SelectMany(s => s))
            .Concat(ReferenceData.Cities)
            .Concat(ReferenceData.Urgencies)
            .Concat(ReferenceData.Experience)
            .Concat(ReferenceData.TradeChoices)
            .Append(ReferenceData.UnsureOption)
            .Concat(ReferenceData.IncomeGoals)
            .DistinctBy(o => o.Id)
            .Select(o => new Text(o.Id, o.Label.English, o.Label.Taglish))
            .ToList();

    private static bool IsBlank(Text t) => string.IsNullOrWhiteSpace(t.English) || string.IsNullOrWhiteSpace(t.Taglish);

    [Fact]
    public void EveryText_HasEnglishAndTaglish() =>
        AllTexts().Where(IsBlank).Select(t => t.Name).Should().BeEmpty("every text needs English and Taglish");

    [Fact]
    public void EveryText_HasTheSamePlaceholdersInBothLanguages() =>
        AllTexts()
            .Where(t => !Placeholders(t.Taglish).OrderBy(p => p).SequenceEqual(Placeholders(t.English).OrderBy(p => p)))
            .Select(t => t.Name)
            .Should().BeEmpty("each text fills in the same values in both languages");

    [Fact]
    public void EveryAnswer_HasEnglishAndTaglishLabel() =>
        AllAnswerLabels().Where(IsBlank).Select(t => t.Name).Should().BeEmpty("every answer needs an English and a Taglish label");

    /// <summary>
    /// A title or sentence (four words or more) left in English on the Taglish side was forgotten, not chosen: short
    /// labels ("Contact", "Pest Control", "Aircon Technician") may stay the same in both.
    /// </summary>
    [Fact]
    public void EverySentence_IsTranslated() =>
        AllTexts()
            .Where(t => Words().Matches(t.English).Count >= 4 && t.Taglish == t.English)
            .Select(t => t.Name)
            .Should().BeEmpty("a sentence needs saying in Taglish too");

    [Fact]
    public void ThereAreTextsToCheck()
    {
        AllTexts().Count.Should().BeGreaterThan(100);
        AllAnswerLabels().Should().NotBeEmpty();
    }

    private static string[] Placeholders(string text) =>
        Placeholder().Matches(text).Select(m => m.Value).Distinct().ToArray();

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Placeholder();

    [GeneratedRegex(@"\p{L}{2,}")]
    private static partial Regex Words();
}
