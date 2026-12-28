namespace Apta.WebUI.Tests.Unit.Concepts;

public sealed class ConceptsTests
{
    [Theory(DisplayName = "when assets are displayed, the portuguese segment display name is returned")]
    [InlineData(Assets.RealEstate, "Imóvel")]
    [InlineData(Assets.LightVehicle, "Veículo leve")]
    [InlineData(Assets.HeavyVehicle, "Veículo pesado")]
    [InlineData(Assets.Motorcycle, "Motocicleta")]
    [InlineData(Assets.DurableGoods, "Bens duráveis")]
    [InlineData(Assets.Services, "Serviços")]
    public void When_ToDisplayName_IsCalled_WithAsset_Then_PortugueseDisplayNameIsReturned(Assets asset, string expected)
    {
        /* act: display the asset segment */
        var displayName = asset.ToDisplayName();

        /* assert: verify the portuguese display name */
        Assert.Equal(expected, displayName);
    }

    [Theory(DisplayName = "when bids are displayed, the portuguese modality display name is returned")]
    [InlineData(Bids.None, "Nenhum")]
    [InlineData(Bids.Free, "Livre")]
    [InlineData(Bids.Fixed, "Fixo")]
    [InlineData(Bids.Embedded, "Embutido")]
    public void When_ToDisplayName_IsCalled_WithBids_Then_PortugueseDisplayNameIsReturned(Bids bids, string expected)
    {
        /* act: display the bidding modality */
        var displayName = bids.ToDisplayName();

        /* assert: verify the portuguese display name */
        Assert.Equal(expected, displayName);
    }

    [Theory(DisplayName = "when concepts are described, the portuguese help text is returned")]
    [InlineData(Assets.RealEstate, "Imóvel residencial ou comercial objeto do consórcio.")]
    [InlineData(Assets.Services, "Serviços como viagens, festas, saúde e educação objeto do consórcio.")]
    [InlineData(Bids.Free, "Lance de valor livre definido pelo consorciado.")]
    [InlineData(Bids.Fixed, "Lance de percentual fixo definido pela administradora.")]
    [InlineData(Bids.Embedded, "Parte da própria carta de crédito usada como lance.")]
    public void When_ToDescription_IsCalled_WithConcept_Then_PortugueseHelpTextIsReturned(Enum concept, string expected)
    {
        /* act: describe the concept */
        var description = concept.ToDescription();

        /* assert: verify the portuguese help text */
        Assert.Equal(expected, description);
    }

    [Fact(DisplayName = "when bids combine modalities, only the contained flags are listed")]
    public void When_ToFlags_IsCalled_WithCombinedBids_Then_ContainedFlagsAreListed()
    {
        /* arrange: combine free and embedded bids */
        var bids = Bids.Free | Bids.Embedded;

        /* act: list the contained flags */
        var flags = bids.ToFlags();

        /* assert: verify only free and embedded are listed */
        Assert.Equal([Bids.Free, Bids.Embedded], flags);
        Assert.DoesNotContain(Bids.Fixed, flags);
    }

    [Fact(DisplayName = "when bids is none, no flag is listed")]
    public void When_ToFlags_IsCalled_WithNoneBids_Then_NoFlagIsListed()
    {
        /* act: list the flags of none bids */
        var flags = Bids.None.ToFlags();

        /* assert: verify the list is empty */
        Assert.Empty(flags);
    }

    [Theory(DisplayName = "when stages are displayed, the portuguese stage display name is returned")]
    [InlineData(Stage.Negotiation, "Em negociação")]
    [InlineData(Stage.Submission, "Digitação")]
    [InlineData(Stage.Analysis, "Em análise")]
    [InlineData(Stage.Approved, "Aprovada")]
    [InlineData(Stage.Formalized, "Formalizada")]
    [InlineData(Stage.Lost, "Perdida")]
    [InlineData(Stage.Refused, "Recusada")]
    public void When_ToDisplayName_IsCalled_WithStage_Then_PortugueseDisplayNameIsReturned(Stage stage, string expected)
    {
        /* act: display the proposal stage */
        var displayName = stage.ToDisplayName();

        /* assert: verify the portuguese display name */
        Assert.Equal(expected, displayName);
    }

    [Theory(DisplayName = "when stages are described, the portuguese help text is returned")]
    [InlineData(Stage.Negotiation, "Proposta em negociação com o cliente.")]
    [InlineData(Stage.Submission, "Proposta submetida e lançada na administradora.")]
    [InlineData(Stage.Formalized, "Proposta formalizada, com grupo e cota atribuídos.")]
    [InlineData(Stage.Refused, "Proposta de adesão recusada pela administradora.")]
    public void When_ToDescription_IsCalled_WithStage_Then_PortugueseHelpTextIsReturned(Stage stage, string expected)
    {
        /* act: describe the proposal stage */
        var description = stage.ToDescription();

        /* assert: verify the portuguese help text */
        Assert.Equal(expected, description);
    }

    [Theory(DisplayName = "when quota statuses are displayed, the portuguese quota status display name is returned")]
    [InlineData(QuotaStatus.AwaitingContemplation, "Aguardando contemplação")]
    [InlineData(QuotaStatus.Contemplated, "Contemplada")]
    [InlineData(QuotaStatus.CreditUsed, "Carta utilizada")]
    [InlineData(QuotaStatus.Closed, "Encerrada")]
    public void When_ToDisplayName_IsCalled_WithQuotaStatus_Then_PortugueseDisplayNameIsReturned(QuotaStatus status, string expected)
    {
        /* act: display the quota status */
        var displayName = status.ToDisplayName();

        /* assert: verify the portuguese display name */
        Assert.Equal(expected, displayName);
    }
}
