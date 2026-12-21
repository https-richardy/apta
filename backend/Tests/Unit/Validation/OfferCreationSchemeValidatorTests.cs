namespace Apta.Tests.Unit.Validation;

public sealed class OfferCreationSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly OfferCreationSchemeValidator _validator = new();

    [Fact(DisplayName = "when the offer creation scheme is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid offer creation scheme */

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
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

        /* act: validate offer creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the maximum credit amount is lower than the minimum, credit range validation error is returned")]
    public void When_Validate_IsCalled_WithInvertedCreditRange_Then_CreditRangeValidationErrorIsReturned()
    {
        /* arrange: create a scheme with an inverted credit range */

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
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

        var scheme = request with { MinimumCreditAmount = 500000m, MaximumCreditAmount = 50000m };

        /* act: validate offer creation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify credit range validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferCreationScheme.MaximumCreditAmount));
    }

    [Fact(DisplayName = "when the advance administration fee exceeds the administration fee, validation error is returned")]
    public void When_Validate_IsCalled_WithAdvanceFeeAboveAdministrationFee_Then_ValidationErrorIsReturned()
    {
        /* arrange: create a scheme with an advance fee above the administration fee */

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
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

        var scheme = request with { AdministrationFeeRate = 10m, AdvanceAdministrationFeeRate = 12m };

        /* act: validate offer creation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify advance fee validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferCreationScheme.AdvanceAdministrationFeeRate));
    }

    [Fact(DisplayName = "when assets is outside the enum, assets validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAssets_Then_AssetsValidationErrorIsReturned()
    {
        /* arrange: create a valid scheme and move assets outside the enum */
        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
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

        var scheme = request with { Assets = (Assets)999 };

        /* act: validate offer creation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify assets validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferCreationScheme.Assets));
    }

    [Fact(DisplayName = "when bids is none or carries an unknown flag, bids validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidBids_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create a valid scheme and clear every bidding modality */
        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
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

        var none = request with { Bids = Bids.None };
        var unknown = request with { Bids = Bids.Free | (Bids)8 };

        /* act: validate both invalid schemes */
        var noneResult = _validator.Validate(none);
        var unknownResult = _validator.Validate(unknown);

        /* assert: verify bids validation errors */
        Assert.False(noneResult.IsValid);
        Assert.Contains(noneResult.Errors, error => error.PropertyName == nameof(OfferCreationScheme.Bids));
        Assert.False(unknownResult.IsValid);
        Assert.Contains(unknownResult.Errors, error => error.PropertyName == nameof(OfferCreationScheme.Bids));
    }
}
