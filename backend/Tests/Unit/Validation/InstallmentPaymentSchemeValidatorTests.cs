namespace Apta.Tests.Unit.Validation;

public sealed class InstallmentPaymentSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly InstallmentPaymentSchemeValidator _validator = new();

    [Fact(DisplayName = "when the payment date is today, validation succeeds")]
    public void When_Validate_IsCalled_WithPaymentDateToday_Then_ValidationSucceeds()
    {
        /* arrange: create a payment scheme paid today */
        var scheme = _fixture.Build<InstallmentPaymentScheme>()
            .With(payment => payment.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .Create();

        /* act: validate the scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the payment date is in the future, validation fails")]
    public void When_Validate_IsCalled_WithFuturePaymentDate_Then_ValidationFails()
    {
        /* arrange: create a payment scheme paid in the future */
        var scheme = _fixture.Build<InstallmentPaymentScheme>()
            .With(payment => payment.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
            .Create();

        /* act: validate the scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation failed on the payment date */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(InstallmentPaymentScheme.PaidAt));
    }
}
