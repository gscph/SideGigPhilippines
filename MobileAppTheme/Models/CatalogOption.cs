using MobileAppTheme.Localization;

namespace MobileAppTheme.Models;

/// <summary>
/// One answer in a reference list (category, town, …); <c>ChoiceItem.From</c> turns a list into tiles.
/// </summary>
public sealed record CatalogOption(
    string Id,
    LocalizedText Label,
    string? Icon = null,
    LocalizedText? Hint = null);
