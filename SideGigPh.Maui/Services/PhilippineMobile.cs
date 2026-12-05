using System.Diagnostics.CodeAnalysis;

namespace SideGigPh.Maui.Services;

/// <summary>Validates and normalizes Philippine mobile numbers to E.164 (+639XXXXXXXXX).</summary>
public static class PhilippineMobile
{
    /// <summary>
    /// The digits grouped as Filipinos say a mobile number while it is typed: "0917 123 4567", "917 123 4567",
    /// "+63 917 123 4567". Anything else (a landline, too many digits) keeps its digits ungrouped, so nothing is lost
    /// and <see cref="TryNormalize"/> still decides.
    /// </summary>
    public static string Group(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        var plus = input.TrimStart().StartsWith('+') ? "+" : string.Empty;
        var digits = new string(input.Where(char.IsDigit).ToArray());
        int[]? sizes = digits switch
        {
            _ when plus.Length == 0 && digits.StartsWith("09", StringComparison.Ordinal) && digits.Length <= 11 => [4, 3, 4],
            _ when plus.Length == 0 && digits.StartsWith('9') && digits.Length <= 10 => [3, 3, 4],
            _ when digits.StartsWith("63", StringComparison.Ordinal) && digits.Length <= 12 => [2, 3, 3, 4],
            _ => null,
        };

        if (sizes is null)
        {
            return plus + digits;
        }

        var parts = new List<string>();
        var at = 0;
        foreach (var size in sizes)
        {
            if (at >= digits.Length)
            {
                break;
            }

            var take = Math.Min(size, digits.Length - at);
            parts.Add(digits.Substring(at, take));
            at += take;
        }

        return plus + string.Join(' ', parts);
    }

    /// <summary>
    /// Accepts 09XXXXXXXXX, 9XXXXXXXXX, 639XXXXXXXXX or +639XXXXXXXXX, with any spaces or dashes.
    /// </summary>
    public static bool TryNormalize(string? input, [NotNullWhen(true)] out string? e164)
    {
        e164 = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var digits = new string(input.Where(char.IsDigit).ToArray());
        var national = digits switch
        {
            { Length: 11 } when digits.StartsWith("09", StringComparison.Ordinal) => digits[1..],
            { Length: 12 } when digits.StartsWith("639", StringComparison.Ordinal) => digits[2..],
            { Length: 10 } when digits.StartsWith('9') => digits,
            _ => null,
        };

        if (national is null)
        {
            return false;
        }

        e164 = "+63" + national;
        return true;
    }
}
