namespace Apta.Tests.Unit.Validation;

public sealed class SimulationFiltersParametersValidatorTests
{
    private readonly SimulationFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when simulation filters are valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidFilters_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create filter parameters with valid identifiers and asset */
        var parameters = new SimulationFiltersParameters
        {
            Id = "simulation_d3TjZUiCvu32Uq2LiapbNWjKa",
            CustomerId = "customer_d3TjZUiCvu32Uq2LiapbNWjKa",
            Asset = Assets.RealEstate,
            By = "CreatedAt",
            Order = "Descending",
            Page = 1,
            PageSize = 10
        };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the parameters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when simulation filters are absent, no validation errors are returned")]
    public void When_Validate_IsCalled_WithoutFilters_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create filter parameters without any filter */
        var parameters = new SimulationFiltersParameters();

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify the parameters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when simulation identifier format is invalid, simulation identifier validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidSimulationIdentifier_Then_SimulationIdentifierValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with an identifier outside the simulation format */
        var parameters = new SimulationFiltersParameters { Id = "offer_d3TjZUiCvu32Uq2LiapbNWjKa" };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify simulation identifier validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.Id));
    }

    [Fact(DisplayName = "when customer identifier format is invalid, customer identifier validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidCustomerIdentifier_Then_CustomerIdentifierValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with an identifier outside the customer format */
        var parameters = new SimulationFiltersParameters { CustomerId = "Maria Silva" };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify customer identifier validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.CustomerId));
    }

    [Fact(DisplayName = "when asset filter is outside the enum, asset validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidAsset_Then_AssetValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with asset outside the enum */
        var parameters = new SimulationFiltersParameters { Asset = (Assets)999 };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify asset validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.Asset));
    }

    [Fact(DisplayName = "when sort direction is invalid, sort direction validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidSortDirection_Then_SortDirectionValidationErrorIsReturned()
    {
        /* arrange: create filter parameters with an unknown sort direction */
        var parameters = new SimulationFiltersParameters { Order = "Sideways" };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify sort direction validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.Order));
    }

    [Fact(DisplayName = "when page and page size are out of range, pagination validation errors are returned")]
    public void When_Validate_IsCalled_WithInvalidPagination_Then_PaginationValidationErrorsAreReturned()
    {
        /* arrange: create filter parameters with page and page size out of range */
        var parameters = new SimulationFiltersParameters { Page = 0, PageSize = 101 };

        /* act: validate filter parameters */
        var result = _validator.Validate(parameters);

        /* assert: verify pagination validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.Page));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(SimulationFiltersParameters.PageSize));
    }
}
