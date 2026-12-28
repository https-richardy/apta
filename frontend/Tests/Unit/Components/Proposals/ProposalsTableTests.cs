namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalsTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public ProposalsTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with proposals, customer, administrator, asset and stage options are shown")]
    public void When_RenderedWithProposals_Then_CustomerAdministratorAssetAndStageOptionsAreShown()
    {
        /* arrange: create proposals in negotiation and analysis */
        var negotiation = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "Maria Silva")
            .With(proposal => proposal.AdministratorName, "Embracon")
            .With(proposal => proposal.Asset, Assets.RealEstate)
            .With(proposal => proposal.Bids, Bids.Free | Bids.Embedded)
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .Create();

        var analysis = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "João Santos")
            .With(proposal => proposal.AdministratorName, "Porto Seguro")
            .With(proposal => proposal.Asset, Assets.LightVehicle)
            .With(proposal => proposal.Bids, Bids.Fixed)
            .With(proposal => proposal.Stage, Stage.Analysis)
            .Create();

        /* act: render the table */
        var component = Render<ProposalsTable>(parameters => parameters
            .Add(table => table.Proposals, [negotiation, analysis]));

        /* assert: verify customers, administrators and assets are displayed */
        Assert.Contains("Maria Silva", component.Markup);
        Assert.Contains("João Santos", component.Markup);
        Assert.Contains("Embracon", component.Markup);
        Assert.Contains("Imóvel", component.Markup);

        /* assert: verify every stage is offered to update the proposal stage */
        Assert.Contains("Em negociação", component.Markup);
        Assert.Contains("Digitação", component.Markup);
        Assert.Contains("Formalizada", component.Markup);
        Assert.Contains("Recusada", component.Markup);
    }
}
