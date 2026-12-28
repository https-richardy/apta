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

        /* act: read the built filter values */
        var customerId = filters.CustomerId;
        var administratorId = filters.AdministratorId;
        var stage = filters.Stage;

        /* assert: verify every value was kept */
        Assert.Equal("customer_d3TjZUiCvu32Uq2LiapbNWjKa", customerId);
        Assert.Equal("administrator_d3TjZUiCvu32Uq2LiapbNWjKa", administratorId);
        Assert.Equal(Stage.Analysis, stage);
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

        /* act: read the built filter values */
        var customerId = filters.CustomerId;
        var administratorId = filters.AdministratorId;
        var stage = filters.Stage;

        /* assert: verify every value stayed empty */
        Assert.Null(customerId);
        Assert.Null(administratorId);
        Assert.Null(stage);
    }
}
