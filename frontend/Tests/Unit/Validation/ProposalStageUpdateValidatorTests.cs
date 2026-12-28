namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class ProposalStageUpdateValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalStageUpdateValidator _validator = new();

    [Fact(DisplayName = "when formalizing with group and quota number, no validation errors are returned")]
    public void When_Validate_IsCalled_WithFormalizedStageAndQuota_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a formalization scheme with group and quota number */
        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, Stage.Formalized)
            .With(proposal => proposal.QuotaGroup, "1234")
            .With(proposal => proposal.QuotaNumber, "087")
            .Create();

        /* act: validate the formalization scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when formalizing without group and quota number, quota validation errors are returned")]
    public void When_Validate_IsCalled_WithFormalizedStageWithoutQuota_Then_QuotaValidationErrorsAreReturned()
    {
        /* arrange: create a formalization scheme without group and quota number */
        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, Stage.Formalized)
            .With(proposal => proposal.QuotaGroup, string.Empty)
            .With(proposal => proposal.QuotaNumber, string.Empty)
            .Create();

        /* act: validate the formalization scheme */
        var result = _validator.Validate(request);

        /* assert: verify the quota validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalStageUpdateScheme.QuotaGroup));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalStageUpdateScheme.QuotaNumber));
    }
}
