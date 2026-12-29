namespace Apta.Tests.Unit.Validation;

public sealed class InstallmentFiltersParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly InstallmentFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when parameters are valid, validation succeeds")]
    public void When_Validate_IsCalled_WithValidParameters_Then_ValidationSucceeds()
    {
        /* arrange: create valid installment filter parameters */
        var parameters = _fixture.Build<InstallmentFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.By, "Number")
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the quota identifier is invalid, validation fails")]
    public void When_Validate_IsCalled_WithInvalidQuotaId_Then_ValidationFails()
    {
        /* arrange: create parameters with an invalid quota identifier */
        var parameters = _fixture.Build<InstallmentFiltersParameters>()
            .With(filters => filters.QuotaId, "quota")
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        /* act: validate the parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify validation failed on the quota identifier */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(InstallmentFiltersParameters.QuotaId));
    }
}
