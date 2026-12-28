namespace Apta.Tests.Unit.Filtering;

public sealed class QuotaFiltersBuilderTests
{
    [Fact(DisplayName = "when proposal and status are provided, filters carry every value")]
    public void When_Build_IsCalled_WithProposalAndStatus_Then_FiltersCarryEveryValue()
    {
        /* arrange: build filters with proposal and status */
        var filters = QuotaFilters.AsBuilder()
            .WithProposalId("proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .WithStatus(QuotaStatus.Contemplated)
            .Build();

        /* assert: verify every value was kept */
        Assert.Equal("proposal_d3TjZUiCvu32Uq2LiapbNWjKa", filters.ProposalId);
        Assert.Equal(QuotaStatus.Contemplated, filters.Status);
    }

    [Fact(DisplayName = "when proposal and status are not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutProposalAndStatus_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without proposal and status */
        var filters = QuotaFilters.AsBuilder()
            .WithProposalId(" ")
            .WithStatus(null)
            .Build();

        /* assert: verify every value stayed empty */
        Assert.Null(filters.ProposalId);
        Assert.Null(filters.Status);
    }
}
