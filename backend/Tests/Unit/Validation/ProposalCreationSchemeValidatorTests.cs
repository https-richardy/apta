namespace Apta.Tests.Unit.Validation;

public sealed class ProposalCreationSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalCreationSchemeValidator _validator = new();

    [Fact(DisplayName = "when the proposal creation scheme is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid proposal creation scheme */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        /* act: validate proposal creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the customer is not informed, customer validation error is returned")]
    public void When_Validate_IsCalled_WithoutCustomer_Then_CustomerValidationErrorIsReturned()
    {
        /* arrange: create a proposal creation scheme without a customer */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, string.Empty)
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        /* act: validate proposal creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the customer validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCreationScheme.CustomerId));
    }

    [Fact(DisplayName = "when identifiers are malformed or the credit amount is not positive, validation errors are returned")]
    public void When_Validate_IsCalled_WithMalformedIdentifiersAndCreditAmount_Then_ValidationErrorsAreReturned()
    {
        /* arrange: create a proposal creation scheme with malformed identifiers and no credit amount */
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "maria-silva")
            .With(proposal => proposal.OfferId, "embracon")
            .With(proposal => proposal.CreditAmount, 0m)
            .Create();

        /* act: validate proposal creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify identifier validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCreationScheme.CustomerId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCreationScheme.OfferId));

        /* assert: verify credit amount validation error */
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalCreationScheme.CreditAmount));
    }
}
