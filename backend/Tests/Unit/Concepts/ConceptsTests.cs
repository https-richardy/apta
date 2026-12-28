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
        var offer = new OfferScheme { Asset = Assets.RealEstate, Bids = Bids.Free | Bids.Embedded };

        /* act: serialize and deserialize the offer scheme */
        var content = JsonSerializer.Serialize(offer, serializer);
        var result = JsonSerializer.Deserialize<OfferScheme>(content, serializer);

        /* assert: verify string names and round trip */
        Assert.NotNull(result);

        Assert.Contains("\"RealEstate\"", content);
        Assert.Contains("Embedded", content);

        Assert.Equal(offer.Asset, result.Asset);
        Assert.Equal(offer.Bids, result.Bids);
    }

    [Fact(DisplayName = "when stage values are listed, the seven proposal stages are exposed in pipeline order")]
    public void When_StageValues_AreListed_Then_SevenStagesAreExposed()
    {
        /* arrange: list the stage values */
        var values = Enum.GetValues<Stage>();

        /* act: collect the value names */
        var names = values.Select(value => value.ToString()).ToArray();

        /* assert: verify the proposal stages */
        Assert.Equal(7, values.Length);
        Assert.Equal(["Negotiation", "Submission", "Analysis", "Approved", "Formalized", "Lost", "Refused"], names);
    }

    [Fact(DisplayName = "when stage is serialized as json, the stage travels as string")]
    public void When_Stage_IsSerializedAsJson_Then_StageTravelsAsString()
    {
        /* arrange: configure string enum serialization */
        var serializer = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        var proposal = new ProposalScheme { Stage = Stage.Negotiation };

        /* act: serialize and deserialize the proposal scheme */
        var content = JsonSerializer.Serialize(proposal, serializer);
        var result = JsonSerializer.Deserialize<ProposalScheme>(content, serializer);

        /* assert: verify string name and round trip */
        Assert.NotNull(result);
        Assert.Equal(proposal.Stage, result.Stage);
        Assert.Contains("\"Negotiation\"", content);
    }

    [Fact(DisplayName = "when quota status values are listed, the four life cycle statuses are exposed in order")]
    public void When_QuotaStatusValues_AreListed_Then_FourStatusesAreExposed()
    {
        /* arrange: list the quota status values */
        var values = Enum.GetValues<QuotaStatus>();

        /* act: collect the value names */
        var names = values.Select(value => value.ToString()).ToArray();

        /* assert: verify the life cycle statuses */
        Assert.Equal(4, values.Length);
        Assert.Equal(["AwaitingContemplation", "Contemplated", "CreditUsed", "Closed"], names);
    }
}
