namespace Apta.Tests.Unit.Validation;

public sealed class ProposalCustomerViewParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalCustomerViewParametersValidator _validator = new();

    [Fact(DisplayName = "when the proposal identifier is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidIdentifier_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create customer view parameters with a valid proposal identifier */
        var parameters = _fixture.Build<ProposalCustomerViewParameters>()
            .With(view => view.Id, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        /* act: validate customer view parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the parameters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the proposal identifier is malformed, identifier validation error is returned")]
    public void When_Validate_IsCalled_WithMalformedIdentifier_Then_IdentifierValidationErrorIsReturned()
    {
        /* arrange: create customer view parameters with a malformed proposal identifier */
        var parameters = _fixture.Build<ProposalCustomerViewParameters>()
            .With(view => view.Id, "maria-silva")
            .Create();

        /* act: validate customer view parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the identifier validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCustomerViewParameters.Id));
    }
}
