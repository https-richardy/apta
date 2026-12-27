namespace Apta.Tests.Unit.Validation;

public sealed class SimulationSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly SimulationSchemeValidator _validator = new();

    [Fact(DisplayName = "when the simulation scheme is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid simulation scheme */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "12345678909")
            .With(simulation => simulation.Phone, "11987654321")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 3500m)
            .Create();

        /* act: validate simulation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the optional simulation fields are not informed, no validation errors are returned")]
    public void When_Validate_IsCalled_WithoutOptionalFields_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a simulation scheme without any optional field */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.LightVehicle)
            .With(simulation => simulation.CreditAmount, 80000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: validate simulation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the document or the phone is informed empty, validation errors are returned")]
    public void When_Validate_IsCalled_WithEmptyDocumentOrPhone_Then_ValidationErrorsAreReturned()
    {
        /* arrange: create a valid scheme and empty the document and the phone */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "12345678909")
            .With(simulation => simulation.Phone, "11987654321")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 3500m)
            .Create();

        var emptyDocument = request with { Document = string.Empty };
        var blankPhone = request with { Phone = "   " };

        /* act: validate both invalid schemes */
        var documentResult = _validator.Validate(emptyDocument);
        var phoneResult = _validator.Validate(blankPhone);

        /* assert: verify the document validation error */
        Assert.False(documentResult.IsValid);
        Assert.Contains(documentResult.Errors, error => error.PropertyName == nameof(SimulationScheme.Document));

        /* assert: verify the phone validation error */
        Assert.False(phoneResult.IsValid);
        Assert.Contains(phoneResult.Errors, error => error.PropertyName == nameof(SimulationScheme.Phone));
    }

    [Fact(DisplayName = "when asset is outside the enum, asset validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAsset_Then_AssetValidationErrorIsReturned()
    {
        /* arrange: create a valid scheme and move asset outside the enum */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var scheme = request with { Asset = (Assets)999 };

        /* act: validate simulation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify asset validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationScheme.Asset));
    }

    [Fact(DisplayName = "when the credit amount is not greater than zero, credit amount validation error is returned")]
    public void When_Validate_IsCalled_WithNonPositiveCreditAmount_Then_CreditAmountValidationErrorIsReturned()
    {
        /* arrange: create a valid scheme and clear the credit amount */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var scheme = request with { CreditAmount = 0m };

        /* act: validate simulation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify credit amount validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationScheme.CreditAmount));
    }

    [Fact(DisplayName = "when the term in months is outside the allowed range, term validation errors are returned")]
    public void When_Validate_IsCalled_WithTermOutsideRange_Then_TermValidationErrorsAreReturned()
    {
        /* arrange: create a valid scheme and move the term below and above the allowed range */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        var belowRange = request with { TermInMonths = 0 };
        var aboveRange = request with { TermInMonths = 601 };

        /* act: validate both invalid schemes */
        var belowResult = _validator.Validate(belowRange);
        var aboveResult = _validator.Validate(aboveRange);

        /* assert: verify the term validation error below the range */
        Assert.False(belowResult.IsValid);
        Assert.Contains(belowResult.Errors, error => error.PropertyName == nameof(SimulationScheme.TermInMonths));

        /* assert: verify the term validation error above the range */
        Assert.False(aboveResult.IsValid);
        Assert.Contains(aboveResult.Errors, error => error.PropertyName == nameof(SimulationScheme.TermInMonths));
    }

    [Fact(DisplayName = "when the maximum installment is not greater than zero, maximum installment validation error is returned")]
    public void When_Validate_IsCalled_WithNonPositiveMaximumInstallment_Then_MaximumInstallmentValidationErrorIsReturned()
    {
        /* arrange: create a valid scheme and clear the maximum installment */
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, 3500m)
            .Create();

        var scheme = request with { MaximumInstallment = 0m };

        /* act: validate simulation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify maximum installment validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationScheme.MaximumInstallment));
    }
}
