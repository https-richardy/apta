namespace Apta.Tests.Unit.Validation;

public sealed class ProposalFiltersParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly ProposalFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when the proposal filters are valid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidFilters_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create valid proposal filters */
        var parameters = _fixture.Build<ProposalFiltersParameters>()
            .With(filters => filters.Id, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.Stage, Stage.Negotiation)
            .With(filters => filters.By, "CreatedAt")
            .With(filters => filters.Order, "Descending")
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        /* act: validate proposal filters */
        var result = _validator.Validate(parameters);

        /* assert: verify the filters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the optional proposal filters are not informed, no validation errors are returned")]
    public void When_Validate_IsCalled_WithoutOptionalFilters_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create proposal filters without any optional filter */
        var parameters = _fixture.Build<ProposalFiltersParameters>()
            .With(filters => filters.Id, (string?)null)
            .With(filters => filters.CustomerId, (string?)null)
            .With(filters => filters.AdministratorId, (string?)null)
            .With(filters => filters.Stage, (Stage?)null)
            .With(filters => filters.By, (string?)null)
            .With(filters => filters.Order, (string?)null)
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        /* act: validate proposal filters */
        var result = _validator.Validate(parameters);

        /* assert: verify the filters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when identifiers, stage, sort or pagination are invalid, validation errors are returned")]
    public void When_Validate_IsCalled_WithInvalidFilters_Then_ValidationErrorsAreReturned()
    {
        /* arrange: create proposal filters with malformed identifiers, stage, sort and pagination */
        var parameters = _fixture.Build<ProposalFiltersParameters>()
            .With(filters => filters.Id, "proposal")
            .With(filters => filters.CustomerId, "maria-silva")
            .With(filters => filters.AdministratorId, "embracon")
            .With(filters => filters.Stage, (Stage)99)
            .With(filters => filters.By, "CreatedAt")
            .With(filters => filters.Order, "sideways")
            .With(filters => filters.Page, 0)
            .With(filters => filters.PageSize, 101)
            .Create();

        /* act: validate proposal filters */
        var result = _validator.Validate(parameters);

        /* assert: verify identifier and stage validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.Id));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.CustomerId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.AdministratorId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.Stage));

        /* assert: verify sort and pagination validation errors */
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.Order));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.Page));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ProposalFiltersParameters.PageSize));
    }
}
