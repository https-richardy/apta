namespace Apta.Tests.Unit.Validation;

public sealed class DueInstallmentsParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly DueInstallmentsParametersValidator _validator = new();

    [Fact(DisplayName = "when parameters are valid, validation succeeds")]
    public void When_Validate_IsCalled_WithValidParameters_Then_ValidationSucceeds()
    {
        /* arrange: create valid due installments parameters */
        var parameters = _fixture.Build<DueInstallmentsParameters>()
            .With(filters => filters.Days, 7)
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the days window is negative, validation fails")]
    public void When_Validate_IsCalled_WithNegativeDays_Then_ValidationFails()
    {
        /* arrange: create parameters with a negative days window */
        var parameters = _fixture.Build<DueInstallmentsParameters>()
            .With(filters => filters.Days, -1)
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation failed on the days window */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(DueInstallmentsParameters.Days));
    }
}
