namespace Apta.Tests.Unit.Filtering;

public sealed class SimulationFiltersBuilderTests
{
    [Fact(DisplayName = "when customer, asset and expiration are provided, filters carry every value")]
    public void When_Build_IsCalled_WithCustomerAssetAndExpiration_Then_FiltersCarryEveryValue()
    {
        /* arrange: build filters with customer, asset and expiration */
        var filters = SimulationFilters.AsBuilder()
            .WithCustomerId(" customer_d3TjZUiCvu32Uq2LiapbNWjKa ")
            .WithAsset(Assets.RealEstate)
            .WithIsExpired(true)
            .Build();

        /* act: read the built filter values */
        var customerId = filters.CustomerId;
        var asset = filters.Asset;
        var isExpired = filters.IsExpired;

        /* assert: verify every value was kept, with the customer trimmed */
        Assert.Equal("customer_d3TjZUiCvu32Uq2LiapbNWjKa", customerId);
        Assert.Equal(Assets.RealEstate, asset);
        Assert.Equal(true, isExpired);
    }

    [Fact(DisplayName = "when customer, asset and expiration are not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutCustomerAssetAndExpiration_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without customer, asset and expiration */
        var filters = SimulationFilters.AsBuilder()
            .WithCustomerId(" ")
            .WithAsset(null)
            .WithIsExpired(null)
            .Build();

        /* act: read the built filter values */
        var customerId = filters.CustomerId;
        var asset = filters.Asset;
        var isExpired = filters.IsExpired;

        /* assert: verify every value stayed empty */
        Assert.Null(customerId);
        Assert.Null(asset);
        Assert.Null(isExpired);
    }
}
