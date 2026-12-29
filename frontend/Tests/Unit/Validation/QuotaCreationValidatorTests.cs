namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class QuotaCreationValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly QuotaCreationValidator _validator = new();

    [Fact(DisplayName = "when formalizing with group, quota number and first due date, no validation errors are returned")]
    public void When_Validate_IsCalled_WithGroupAndNumber_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a quota creation scheme with group and quota number */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(quota => quota.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .With(quota => quota.FirstDueDate, new DateOnly(2027, 1, 10))
            .Create();

        /* act: validate the quota creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when formalizing without group, quota number and first due date, quota validation errors are returned")]
    public void When_Validate_IsCalled_WithoutGroupAndNumber_Then_QuotaValidationErrorsAreReturned()
    {
        /* arrange: create a quota creation scheme without group and quota number */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(quota => quota.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(quota => quota.Group, string.Empty)
            .With(quota => quota.Number, string.Empty)
            .With(quota => quota.FirstDueDate, (DateOnly?)null)
            .Create();

        /* act: validate the quota creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the quota validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaCreationScheme.Group));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaCreationScheme.Number));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaCreationScheme.FirstDueDate));
    }
}
