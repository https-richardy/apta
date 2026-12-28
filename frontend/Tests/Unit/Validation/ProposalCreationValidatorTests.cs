namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class ProposalCreationValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalCreationValidator _validator = new();

    [Fact(DisplayName = "when the proposal carries customer, offer and credit amount, no validation errors are returned")]
    public void When_Validate_IsCalled_WithCompleteProposal_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a complete proposal creation scheme */
        var scheme = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        /* act: validate the proposal creation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the proposal has no customer, customer validation error is returned because a proposal never exists without a customer")]
    public void When_Validate_IsCalled_WithoutCustomer_Then_CustomerValidationErrorIsReturned()
    {
        /* arrange: create a proposal creation scheme without a customer */
        var scheme = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, string.Empty)
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        /* act: validate the proposal creation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify customer validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCreationScheme.CustomerId));
    }
}
