namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class OfferValidatorsTests
{
    private readonly Fixture _fixture = new();
    private readonly OfferCreationValidator _creationValidator = new();
    private readonly UpdateOfferValidator _updateValidator = new();

    [Fact(DisplayName = "when the offer creation scheme is valid, no validation errors are returned")]
    public void When_ValidateCreation_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid offer creation scheme */
        var scheme = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Embedded)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: validate the creation scheme */
        var result = _creationValidator.Validate(scheme);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when creation bids is none, bids validation error is returned")]
    public void When_ValidateCreation_IsCalled_WithNoneBids_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create a scheme without any bidding modality */
        var scheme = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.None)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: validate the creation scheme */
        var result = _creationValidator.Validate(scheme);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferCreationScheme.Bids));
    }

    [Fact(DisplayName = "when update assets is outside the enum, assets validation error is returned")]
    public void When_ValidateUpdate_IsCalled_WithInvalidAssets_Then_AssetsValidationErrorIsReturned()
    {
        /* arrange: create a scheme with assets outside the enum */
        var scheme = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.Asset, (Assets)999)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: validate the update scheme */
        var result = _updateValidator.Validate(scheme);

        /* assert: verify assets validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Asset));
    }

    [Fact(DisplayName = "when update bids carries an unknown flag, bids validation error is returned")]
    public void When_ValidateUpdate_IsCalled_WithUnknownBidsFlag_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create a scheme with an unknown bids flag */
        var scheme = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.Asset, Assets.Services)
            .With(offer => offer.Bids, Bids.Free | (Bids)8)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: validate the update scheme */
        var result = _updateValidator.Validate(scheme);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Bids));
    }
}
