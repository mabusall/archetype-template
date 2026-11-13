namespace Archetype.Shared.Extensions;

public static partial class RegexValidationExtension
{
    public static bool IsArabicText(this string? value)
        => !string.IsNullOrWhiteSpace(value) && ArabicTextRegex().IsMatch(value);

    public static bool IsEnglishText(this string? value)
        => !string.IsNullOrWhiteSpace(value) && EnglishTextRegex().IsMatch(value);

    public static bool IsValidEmail(this string? email)
        => !string.IsNullOrWhiteSpace(email) && EmailRegex().IsMatch(email);

    public static bool IsValidIban(this string? iban)
        => !string.IsNullOrWhiteSpace(iban) && IbanRegex().IsMatch(iban);

    public static bool IsValidMobileNumber(this string? mobileNumber)
        => !string.IsNullOrWhiteSpace(mobileNumber) && MobileNumberRegex().IsMatch(mobileNumber);

    public static bool IsStrongPassword(this string? password)
        => !string.IsNullOrWhiteSpace(password) && StrongPasswordRegex().IsMatch(password);

    public static bool IsValidUsername(this string? username)
        => !string.IsNullOrWhiteSpace(username) && UsernameRegex().IsMatch(username);

    // Arabic letters (incl. presentation forms), any digits, whitespace, punctuation and symbols.
    [GeneratedRegex(@"^[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF\d\s\p{P}\p{S}]+$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex ArabicTextRegex();

    // Latin letters, any digits, whitespace, punctuation and symbols.
    [GeneratedRegex(@"^[A-Za-z\d\s\p{P}\p{S}]+$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex EnglishTextRegex();

    [GeneratedRegex(@"^[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex EmailRegex();

    // ISO 13616: 2-letter country code, 2 check digits, up to 30 alphanumeric BBAN characters.
    [GeneratedRegex(@"^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanRegex();

    [GeneratedRegex(@"^\+?[1-9]\d{1,14}$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex MobileNumberRegex();

    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex StrongPasswordRegex();

    [GeneratedRegex(@"^[a-zA-Z][a-zA-Z0-9_-]*$",
                    RegexOptions.None,
                    matchTimeoutMilliseconds: 1000)]
    private static partial Regex UsernameRegex();
}