namespace Apta.Tests.Unit.Validation;

public sealed class ProposalStageUpdateSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalStageUpdateSchemeValidator _validator = new();

    [Theory(DisplayName = "when the stage is a valid proposal stage, no validation errors are returned")]
    [InlineData(Stage.Negotiation)]
    [InlineData(Stage.Submission)]
    [InlineData(Stage.Analysis)]
    [InlineData(Stage.Approved)]
    [InlineData(Stage.Formalized)]
    [InlineData(Stage.Lost)]
    [InlineData(Stage.Refused)]
    public void When_Validate_IsCalled_WithValidStage_Then_NoValidationErrorsAreReturned(Stage stage)
    {
        /* arrange: create a proposal stage update scheme with the provided stage */
        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, stage)
            .With(proposal => proposal.QuotaGroup, "1234")
            .With(proposal => proposal.QuotaNumber, "087")
            .Create();

        /* act: validate proposal stage update scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when stage is outside the enum, stage validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidStage_Then_StageValidationErrorIsReturned()
    {
        /* arrange: create a proposal stage update scheme with a stage outside the enum */
        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, (Stage)99)
            .Create();

        /* act: validate proposal stage update scheme */
        var result = _validator.Validate(request);

        /* assert: verify the stage validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalStageUpdateScheme.Stage));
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

        /* act: validate proposal stage update scheme */
        var result = _validator.Validate(request);

        /* assert: verify the quota validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalStageUpdateScheme.QuotaGroup));

        /* assert: verify both quota fields are required */
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalStageUpdateScheme.QuotaNumber));
        Assert.Equal(2, result.Errors.Count);
    }
}
