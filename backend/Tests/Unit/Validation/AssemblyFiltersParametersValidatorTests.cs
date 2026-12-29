namespace Apta.Tests.Unit.Validation;

public sealed class AssemblyFiltersParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly AssemblyFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when the quota identifier and pagination are valid, validation succeeds")]
    public void When_Validate_IsCalled_WithValidParameters_Then_ValidationSucceeds()
    {
        /* arrange: create assembly filter parameters for a quota */
        var parameters = _fixture.Build<AssemblyFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.By, "Date")
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the quota identifier format and pagination are invalid, validation fails")]
    public void When_Validate_IsCalled_WithInvalidParameters_Then_ValidationFails()
    {
        /* arrange: create assembly filter parameters with an invalid quota and pagination */
        var parameters = _fixture.Build<AssemblyFiltersParameters>()
            .With(filters => filters.QuotaId, "invalid")
            .With(filters => filters.Order, "sideways")
            .With(filters => filters.Page, 0)
            .With(filters => filters.PageSize, 101)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation failed on the quota, order and pagination */
        Assert.False(result.IsValid);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyFiltersParameters.QuotaId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyFiltersParameters.Order));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyFiltersParameters.Page));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyFiltersParameters.PageSize));
    }
}
