namespace Apta.Tests.Unit.Filtering;

public sealed class OfferFiltersBuilderTests
{
    [Fact(DisplayName = "when assets and bids are provided, filters carry both values")]
    public void When_Build_IsCalled_WithAssetsAndBids_Then_FiltersCarryBothValues()
    {
        /* arrange: build filters with assets and bids */
        var filters = OfferFilters.AsBuilder()
            .WithAssets(Assets.HeavyVehicle)
            .WithBids(Bids.Embedded)
            .Build();

        /* act: read the built filter values */
        var assets = filters.Assets;
        var bids = filters.Bids;

        /* assert: verify both values were kept */
        Assert.Equal(Assets.HeavyVehicle, assets);
        Assert.Equal(Bids.Embedded, bids);
    }

    [Fact(DisplayName = "when assets and bids are not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutAssetsAndBids_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without assets and bids */
        var filters = OfferFilters.AsBuilder()
            .WithAssets(null)
            .WithBids(null)
            .Build();

        /* act: read the built filter values */
        var assets = filters.Assets;
        var bids = filters.Bids;

        /* assert: verify both values stayed empty */
        Assert.Null(assets);
        Assert.Null(bids);
    }

    [Fact(DisplayName = "when bids is none, the bids filter is ignored")]
    public void When_Build_IsCalled_WithNoneBids_Then_BidsFilterIsIgnored()
    {
        /* arrange: build filters with none bids */
        var filters = OfferFilters.AsBuilder()
            .WithBids(Bids.None)
            .Build();

        /* act: read the built bids filter */
        var bids = filters.Bids;

        /* assert: verify the filter was ignored */
        Assert.Null(bids);
    }
}
