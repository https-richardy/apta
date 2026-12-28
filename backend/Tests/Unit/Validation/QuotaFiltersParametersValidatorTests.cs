namespace Apta.Tests.Unit.Validation;

public sealed class QuotaFiltersParametersValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly QuotaFiltersParametersValidator _validator = new();

    [Fact(DisplayName = "when filters carry valid identifiers and status, no validation errors are returned")]
    public void When_Validate_IsCalled_WithValidFilters_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create quota filters with valid identifiers and status */
        var parameters = _fixture.Build<QuotaFiltersParameters>()
            .With(filters => filters.Id, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.Status, QuotaStatus.AwaitingContemplation)
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        /* act: validate quota filters */
        var result = _validator.Validate(parameters);

        /* assert: verify the filters are valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the proposal identifier format is invalid, proposal validation error is returned")]
    public void When_Validate_IsCalled_WithInvalidProposalIdentifier_Then_ProposalValidationErrorIsReturned()
    {
        /* arrange: create quota filters with an invalid proposal identifier */
        var parameters = _fixture.Build<QuotaFiltersParameters>()
            .With(filters => filters.ProposalId, "not-a-proposal")
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        /* act: validate quota filters */
        var result = _validator.Validate(parameters);

        /* assert: verify the proposal validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(QuotaFiltersParameters.ProposalId));
    }
}
