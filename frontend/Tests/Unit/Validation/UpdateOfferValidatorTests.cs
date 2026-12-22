namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class UpdateOfferValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly UpdateOfferValidator _validator = new();

    [Fact(DisplayName = "when update assets is outside the enum, assets validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAssets_Then_AssetsValidationErrorIsReturned()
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
        var result = _validator.Validate(scheme);

        /* assert: verify assets validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Asset));
    }

    [Fact(DisplayName = "when update bids carries an unknown flag, bids validation error is returned")]
    public void When_Validate_IsCalled_WithUnknownBidsFlag_Then_BidsValidationErrorIsReturned()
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
        var result = _validator.Validate(scheme);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Bids));
    }
}
