namespace Apta.Tests.Unit.Concepts;

public sealed class ConceptsTests
{
    [Fact(DisplayName = "when assets values are listed, the six commercial segments are exposed without a catch-all value")]
    public void When_AssetsValues_AreListed_Then_SixCommercialSegmentsAreExposed()
    {
        /* arrange: list the assets values */
        var values = Enum.GetValues<Assets>();

        /* act: collect the value names */
        var names = values.Select(value => value.ToString()).ToArray();

        /* assert: verify the commercial segments */
        Assert.Equal(6, values.Length);
        Assert.Equal(["RealEstate", "LightVehicle", "HeavyVehicle", "Motorcycle", "DurableGoods", "Services"], names);
    }

    [Fact(DisplayName = "when bids are combined, each modality keeps its own flag")]
    public void When_Bids_AreCombined_Then_EachModalityKeepsItsOwnFlag()
    {
        /* arrange: combine every bidding modality */
        var bids = Bids.Free | Bids.Fixed | Bids.Embedded;

        /* act: check each flag on the combination */
        var hasFree = bids.HasFlag(Bids.Free);
        var hasFixed = bids.HasFlag(Bids.Fixed);
        var hasEmbedded = bids.HasFlag(Bids.Embedded);

        /* assert: verify every modality is present */
        Assert.True(hasFree);
        Assert.True(hasFixed);
        Assert.True(hasEmbedded);
        Assert.NotEqual(Bids.None, bids);
    }

    [Fact(DisplayName = "when bids are serialized as json, modalities travel as strings")]
    public void When_Bids_AreSerializedAsJson_Then_ModalitiesTravelAsStrings()
    {
        /* arrange: configure string enum serialization */
        var serializer = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        var offer = new OfferScheme { Assets = Assets.RealEstate, Bids = Bids.Free | Bids.Embedded };

        /* act: serialize and deserialize the offer scheme */
        var content = JsonSerializer.Serialize(offer, serializer);
        var result = JsonSerializer.Deserialize<OfferScheme>(content, serializer);

        /* assert: verify string names and round trip */
        Assert.Contains("\"RealEstate\"", content);
        Assert.Contains("Embedded", content);
        Assert.NotNull(result);
        Assert.Equal(offer.Assets, result.Assets);
        Assert.Equal(offer.Bids, result.Bids);
    }
}
