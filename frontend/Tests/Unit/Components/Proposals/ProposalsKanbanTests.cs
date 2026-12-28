namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalsKanbanTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public ProposalsKanbanTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered, every stage is a column and proposals sit in their stage")]
    public void When_Rendered_Then_EveryStageIsAColumnWithItsProposals()
    {
        /* arrange: create a proposal in negotiation */
        var proposal = _fixture.Build<ProposalScheme>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.Stage, Stage.Negotiation)
            .With(entity => entity.TermInMonths, 80)
            .Create();

        /* act: render the kanban */
        var component = Render<ProposalsKanban>(parameters => parameters
            .Add(kanban => kanban.Proposals, [proposal]));

        /* assert: verify every stage column is displayed */
        Assert.Contains("Em negociação", component.Markup);
        Assert.Contains("Digitação", component.Markup);
        Assert.Contains("Em análise", component.Markup);
        Assert.Contains("Aprovada", component.Markup);

        /* assert: verify the remaining stage columns are displayed */
        Assert.Contains("Formalizada", component.Markup);
        Assert.Contains("Perdida", component.Markup);
        Assert.Contains("Recusada", component.Markup);

        /* assert: verify the proposal card and empty columns are displayed */
        Assert.Contains("Maria Silva", component.Markup);
        Assert.Contains("Nenhuma proposta neste estágio.", component.Markup);
    }
}
