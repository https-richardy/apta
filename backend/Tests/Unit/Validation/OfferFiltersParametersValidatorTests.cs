namespace Apta.Tests.Unit.Validation;

public sealed class OfferFiltersParametersValidatorTests
{
    private readonly OfferFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when assets and bids filters are valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidAssetsAndBids_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create filter parameters with valid assets and bids */
        var parameters = new OfferFiltersParameters { Assets = Assets.RealEstate, Bids = Bids.Embedded };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the parameters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when assets and bids filters are absent, no validation errors are returned")]
    public void When_Validate_IsCalled_WithoutAssetsAndBids_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create filter parameters without assets and bids */
        var parameters = new OfferFiltersParameters();

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the parameters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when assets filter is outside the enum, assets validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAssets_Then_AssetsValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with assets outside the enum */
        var parameters = new OfferFiltersParameters { Assets = (Assets)999 };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify assets validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferFiltersParameters.Assets));
    }

    [Fact(DisplayName = "when bids filter is none, bids validation error is returned")]
    public void When_Validate_IsCalled_WithNoneBids_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with none bids */
        var parameters = new OfferFiltersParameters { Bids = Bids.None };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferFiltersParameters.Bids));
    }

    [Fact(DisplayName = "when bids filter carries an unknown flag, bids validation error is returned")]
    public void When_Validate_IsCalled_WithUnknownBidsFlag_Then_BidsValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with an unknown bids flag */
        var parameters = new OfferFiltersParameters { Bids = (Bids)8 };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify bids validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OfferFiltersParameters.Bids));
    }
}
