using System.Diagnostics.CodeAnalysis;

namespace MobileAppTheme.Auth;

/// <summary>
/// How the app reads a typed mobile number: the hint shown in the field and the conversion to
/// E.164 (<c>+&lt;country&gt;&lt;number&gt;</c>), which every SMS provider needs. An app for one
/// country registers its own (local formats like <c>0917…</c>); the default,
/// <see cref="E164PhoneNumberFormat"/>, accepts international numbers only.
/// </summary>
public interface IPhoneNumberFormat
{
    /// <summary>Example shown in the empty field.</summary>
    string Placeholder { get; }

    /// <summary>
    /// The one country this format reads, e.g. "Philippines (+63)", shown read-only above the number
    /// field. Null (the default) for formats that take any country; the field then stands alone.
    /// </summary>
    string? Region => null;

    bool TryNormalize(string? input, [NotNullWhen(true)] out string? e164);

    /// <summary>
    /// The typed number grouped the way it is said, shown in the box as the person types (e.g. "0917 123 4567").
    /// The default leaves it as typed.
    /// </summary>
    string Group(string input) => input;
}

/// <summary>Default <see cref="IPhoneNumberFormat"/>: a leading <c>+</c> and 8–15 digits; spaces and dashes are ignored.</summary>
public sealed class E164PhoneNumberFormat : IPhoneNumberFormat
{
    public string Placeholder => "+00 000 000 0000";

    public bool TryNormalize(string? input, [NotNullWhen(true)] out string? e164)
    {
        e164 = null;
        var trimmed = input?.Trim();
        if (string.IsNullOrEmpty(trimmed) || trimmed[0] != '+')
        {
            return false;
        }

        var digits = new string(trimmed.Where(char.IsDigit).ToArray());
        if (digits.Length is < 8 or > 15)
        {
            return false;
        }

        e164 = "+" + digits;
        return true;
    }
}
