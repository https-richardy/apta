namespace Apta.Tests.Unit.Validation;

public sealed class QuotaCreationSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly QuotaCreationSchemeValidator _validator = new();

    [Fact(DisplayName = "when group, quota number and first due date are informed for a proposal, no validation errors are returned")]
    public void When_Validate_IsCalled_WithGroupAndNumber_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a quota creation scheme with group and quota number */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(scheme => scheme.Group, "1234")
            .With(scheme => scheme.Number, "087")
            .With(scheme => scheme.FirstDueDate, new DateOnly(2027, 1, 10))
            .Create();

        /* act: validate quota creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when group and quota number are missing, quota validation errors are returned")]
    public void When_Validate_IsCalled_WithoutGroupAndNumber_Then_QuotaValidationErrorsAreReturned()
    {
        /* arrange: create a quota creation scheme without group and quota number */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(scheme => scheme.Group, string.Empty)
            .With(scheme => scheme.Number, string.Empty)
            .With(scheme => scheme.FirstDueDate, new DateOnly(2027, 1, 10))
            .Create();

        /* act: validate quota creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the quota validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaCreationScheme.Group));

        /* assert: verify both quota fields are required */
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaCreationScheme.Number));
        Assert.Equal(2, result.Errors.Count);
    }
}
