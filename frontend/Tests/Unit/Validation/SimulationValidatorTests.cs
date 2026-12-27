namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class SimulationValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly SimulationValidator _validator = new();

    [Fact(DisplayName = "when the simulation scheme is valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidScheme_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create a valid simulation scheme */
        var scheme = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 400000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 3000m)
            .Create();

        /* act: validate the simulation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when credit amount is zero, credit amount validation error is returned")]
    public void When_Validate_IsCalled_WithZeroCreditAmount_Then_CreditAmountValidationErrorIsReturned()
    {
        /* arrange: create a scheme without credit amount */
        var scheme = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 0m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: validate the simulation scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify credit amount validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationScheme.CreditAmount));
    }
}
