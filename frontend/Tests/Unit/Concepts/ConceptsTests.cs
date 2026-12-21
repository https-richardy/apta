namespace Apta.WebUI.Tests.Unit.Concepts;

public sealed class ConceptsTests
{
    [Theory(DisplayName = "when assets are labeled, the portuguese segment label is returned")]
    [InlineData(Assets.RealEstate, "Imóvel")]
    [InlineData(Assets.LightVehicle, "Veículo leve")]
    [InlineData(Assets.HeavyVehicle, "Veículo pesado")]
    [InlineData(Assets.Motorcycle, "Motocicleta")]
    [InlineData(Assets.DurableGoods, "Bens duráveis")]
    [InlineData(Assets.Services, "Serviços")]
    public void When_ToLabel_IsCalled_WithAssets_Then_PortugueseLabelIsReturned(Assets assets, string expected)
    {
        /* act: label the asset segment */
        var label = assets.ToLabel();

        /* assert: verify the portuguese label */
        Assert.Equal(expected, label);
    }

    [Theory(DisplayName = "when bids are labeled, the portuguese modality label is returned")]
    [InlineData(Bids.Free, "Livre")]
    [InlineData(Bids.Fixed, "Fixo")]
    [InlineData(Bids.Embedded, "Embutido")]
    public void When_ToLabel_IsCalled_WithBids_Then_PortugueseLabelIsReturned(Bids bids, string expected)
    {
        /* act: label the bidding modality */
        var label = bids.ToLabel();

        /* assert: verify the portuguese label */
        Assert.Equal(expected, label);
    }

    [Fact(DisplayName = "when bids combine modalities, only the contained modalities are listed")]
    public void When_ToModalities_IsCalled_WithCombinedBids_Then_ContainedModalitiesAreListed()
    {
        /* arrange: combine free and embedded bids */
        var bids = Bids.Free | Bids.Embedded;

        /* act: list the contained modalities */
        var modalities = bids.ToModalities();

        /* assert: verify only free and embedded are listed */
        Assert.Equal([Bids.Free, Bids.Embedded], modalities);
        Assert.DoesNotContain(Bids.Fixed, modalities);
    }

    [Fact(DisplayName = "when bids is none, no modality is listed")]
    public void When_ToModalities_IsCalled_WithNoneBids_Then_NoModalityIsListed()
    {
        /* act: list the modalities of none bids */
        var modalities = Bids.None.ToModalities();

        /* assert: verify the list is empty */
        Assert.Empty(modalities);
    }
}
