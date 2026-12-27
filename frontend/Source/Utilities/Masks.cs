namespace Apta.WebUI.Utilities;

public static class Masks
{
    private static readonly NumberFormatInfo Brazilian = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberDecimalDigits = 2
    };

    public static string OnlyDigits(string? value) => string.IsNullOrEmpty(value)
            ? string.Empty
            : new string([.. value.Where(char.IsDigit)]);

    public static string Document(string? value)
    {
        var digits = OnlyDigits(value);

        if (digits.Length > 11)
            digits = digits[..11];

        var builder = new StringBuilder(digits.Length + 3);

        for (var index = 0; index < digits.Length; index++)
        {
            if (index is 3 or 6)
                builder.Append('.');

            if (index is 9)
                builder.Append('-');

            builder.Append(digits[index]);
        }

        return builder.ToString();
    }

    public static string Currency(string? value)
    {
        var amount = ParseCurrency(value);

        return amount is null
            ? string.Empty
            : amount.Value.ToString("N2", Brazilian);
    }

    public static decimal? ParseCurrency(string? value)
    {
        var digits = OnlyDigits(value);
        if (string.IsNullOrEmpty(digits))
            return null;

        if (digits.Length > 15)
            digits = digits[..15];

        return decimal.Parse(digits, CultureInfo.InvariantCulture) / 100m;
    }
}
