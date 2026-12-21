namespace Apta.Tests.Unit.Validation;

public sealed class UpdateOfferSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly UpdateOfferSchemeValidator _validator = new();

    [Fact(DisplayName = "when the update offer scheme is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid update offer scheme */
        var request = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.Motorcycle)
            .With(offer => offer.Bids, Bids.Fixed | Bids.Embedded)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 10000m)
            .With(offer => offer.MaximumCreditAmount, 100000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 1m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .Create();

        /* act: validate update offer scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when assets is outside the enum, assets validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAssets_Then_AssetsValidationErrorIsReturned()
    {
        /* arrange: create a scheme with assets outside the enum */
        var request = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, (Assets)999)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 10000m)
            .With(offer => offer.MaximumCreditAmount, 100000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 1m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .Create();

        /* act: validate update offer scheme */
        var result = _validator.Validate(request);

        /* assert: verify assets validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Assets));
    }

    [Fact(DisplayName = "when bids is none, bids validation error is returned")]
    public void When_Validate_IsCalled_WithNoneBids_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create a scheme without any bidding modality */
        var request = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.Services)
            .With(offer => offer.Bids, Bids.None)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 10000m)
            .With(offer => offer.MaximumCreditAmount, 100000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 1m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .Create();

        /* act: validate update offer scheme */
        var result = _validator.Validate(request);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Bids));
    }

    [Fact(DisplayName = "when bids carries an unknown flag, bids validation error is returned")]
    public void When_Validate_IsCalled_WithUnknownBidsFlag_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create a scheme with an unknown bids flag */
        var request = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.DurableGoods)
            .With(offer => offer.Bids, Bids.Free | (Bids)8)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 10000m)
            .With(offer => offer.MaximumCreditAmount, 100000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 1m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .Create();

        /* act: validate update offer scheme */
        var result = _validator.Validate(request);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateOfferScheme.Bids));
    }
}
