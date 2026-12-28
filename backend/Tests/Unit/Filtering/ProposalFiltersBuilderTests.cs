namespace Apta.Tests.Unit.Filtering;

public sealed class ProposalFiltersBuilderTests
{
    [Fact(DisplayName = "when customer, administrator and stage are provided, filters carry every value")]
    public void When_Build_IsCalled_WithCustomerAdministratorAndStage_Then_FiltersCarryEveryValue()
    {
        /* arrange: build filters with customer, administrator and stage */
        var filters = ProposalFilters.AsBuilder()
            .WithCustomerId("customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .WithAdministratorId("administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .WithStage(Stage.Analysis)
            .Build();

        /* assert: verify every value was kept */
        Assert.Equal("customer_d3TjZUiCvu32Uq2LiapbNWjKa", filters.CustomerId);
        Assert.Equal("administrator_d3TjZUiCvu32Uq2LiapbNWjKa", filters.AdministratorId);
        Assert.Equal(Stage.Analysis, filters.Stage);
    }

    [Fact(DisplayName = "when customer, administrator and stage are not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutCustomerAdministratorAndStage_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without customer, administrator and stage */
        var filters = ProposalFilters.AsBuilder()
            .WithCustomerId(null)
            .WithAdministratorId(" ")
            .WithStage(null)
            .Build();

        /* assert: verify every value stayed empty */
        Assert.Null(filters.CustomerId);
        Assert.Null(filters.AdministratorId);
        Assert.Null(filters.Stage);
    }
}
