namespace Apta.Tests.Unit.Validation;

public sealed class QuotaStatusUpdateSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly QuotaStatusUpdateSchemeValidator _validator = new();

    [Theory(DisplayName = "when the status is a valid quota status, no validation errors are returned")]
    [InlineData(QuotaStatus.AwaitingContemplation)]
    [InlineData(QuotaStatus.Contemplated)]
    [InlineData(QuotaStatus.CreditUsed)]
    [InlineData(QuotaStatus.Closed)]
    public void When_Validate_IsCalled_WithValidStatus_Then_NoValidationErrorsAreReturned(QuotaStatus status)
    {
        /* arrange: create a quota status update scheme with the provided status */
        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(quota => quota.Status, status)
            .Create();

        /* act: validate quota status update scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when status is outside the enum, status validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidStatus_Then_StatusValidationErrorIsReturned()
    {
        /* arrange: create a quota status update scheme with a status outside the enum */
        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(quota => quota.Status, (QuotaStatus)99)
            .Create();

        /* act: validate quota status update scheme */
        var result = _validator.Validate(request);

        /* assert: verify the status validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaStatusUpdateScheme.Status));
    }
}
