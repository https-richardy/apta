namespace Apta.WebUI.Tests.Unit.Utilities;

public sealed class MasksTests
{
    [Theory(DisplayName = "when only digits is called, every non digit character is removed")]
    [InlineData("123.456.789-09", "12345678909")]
    [InlineData("R$ 1.234,56", "123456")]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("abc", "")]
    public void When_OnlyDigits_IsCalled_WithAnyText_Then_NonDigitsAreRemoved(string? value, string expected)
    {
        /* act: strip non digit characters */
        var digits = Masks.OnlyDigits(value);

        /* assert: verify only digits remain */
        Assert.Equal(expected, digits);
    }

    [Theory(DisplayName = "when document is called, the cpf punctuation is applied progressively from the left")]
    [InlineData("1", "1")]
    [InlineData("123", "123")]
    [InlineData("1234", "123.4")]
    [InlineData("1234567", "123.456.7")]
    [InlineData("1234567890", "123.456.789-0")]
    [InlineData("12345678909", "123.456.789-09")]
    public void When_Document_IsCalled_WithDigits_Then_CpfMaskIsApplied(string value, string expected)
    {
        /* act: apply the document mask */
        var masked = Masks.Document(value);

        /* assert: verify the progressive cpf mask */
        Assert.Equal(expected, masked);
    }

    [Theory(DisplayName = "when document is called, already punctuated or overflowing input is normalized to a single cpf")]
    [InlineData("123.456.789-09", "123.456.789-09")]
    [InlineData("1234567890999", "123.456.789-09")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void When_Document_IsCalled_WithPunctuationOrOverflow_Then_SingleCpfIsReturned(string? value, string expected)
    {
        /* act: apply the document mask */
        var masked = Masks.Document(value);

        /* assert: verify a single normalized cpf */
        Assert.Equal(expected, masked);
    }

    [Theory(DisplayName = "when currency is called, digits are read as cents and formatted in the brazilian notation")]
    [InlineData("1", "0,01")]
    [InlineData("125", "1,25")]
    [InlineData("123456", "1.234,56")]
    [InlineData("1000000", "10.000,00")]
    [InlineData("00125", "1,25")]
    public void When_Currency_IsCalled_WithDigits_Then_BrazilianAmountIsReturned(string value, string expected)
    {
        /* act: format the currency from the typed digits */
        var masked = Masks.Currency(value);

        /* assert: verify the brazilian amount notation */
        Assert.Equal(expected, masked);
    }

    [Theory(DisplayName = "when currency is called without digits, an empty string is returned")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    public void When_Currency_IsCalled_WithoutDigits_Then_EmptyStringIsReturned(string? value)
    {
        /* act: format the currency from an input without digits */
        var masked = Masks.Currency(value);

        /* assert: verify an empty string */
        Assert.Equal(string.Empty, masked);
    }

    [Theory(DisplayName = "when parse currency is called, the typed digits are converted to a decimal amount in reais")]
    [InlineData("1", 0.01)]
    [InlineData("125", 1.25)]
    [InlineData("123456", 1234.56)]
    public void When_ParseCurrency_IsCalled_WithDigits_Then_DecimalAmountIsReturned(string value, double expected)
    {
        /* act: parse the typed digits into a decimal amount */
        var amount = Masks.ParseCurrency(value);

        /* assert: verify the decimal amount in reais */
        Assert.NotNull(amount);
        Assert.Equal((decimal)expected, amount.Value);
    }

    [Theory(DisplayName = "when parse currency is called without digits, null is returned")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    public void When_ParseCurrency_IsCalled_WithoutDigits_Then_NullIsReturned(string? value)
    {
        /* act: parse an input without digits */
        var amount = Masks.ParseCurrency(value);

        /* assert: verify a null amount */
        Assert.Null(amount);
    }
}
