namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalPageTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalsClient> _client = new();
    private readonly Mock<IQuotasClient> _quotasClient = new();

    public ProposalPageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(_client.Object);
        Services.AddSingleton(_quotasClient.Object);
        Services.AddScoped<ProposalsService>();
        Services.AddScoped<QuotasService>();
    }

    [Fact(DisplayName = "[component] - when rendered, the loaded proposals are shown through the content")]
    public void When_Rendered_Then_LoadedProposalsAreShown()
    {
        /* arrange: the client serves a page of proposals */
        var proposals = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "Maria Silva")
            .With(proposal => proposal.AdministratorName, "Embracon")
            .With(proposal => proposal.Asset, Assets.RealEstate)
            .With(proposal => proposal.Bids, Bids.Free)
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .CreateMany(3)
            .ToList();

        var page = _fixture.Build<Pagination<ProposalScheme>>()
            .With(pagination => pagination.Items, proposals)
            .Create();

        _client.Setup(client => client.GetProposalsAsync(It.IsAny<ProposalFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<ProposalScheme>>.Success(page));

        /* act: render the page */
        var component = Render<Pages.Proposals.Proposals>();

        /* assert: once the query settles, the proposals and both visualizations are displayed */
        component.WaitForAssertion(() => Assert.Contains("Maria Silva", component.Markup));

        Assert.Contains("Lista", component.Markup);
        Assert.Contains("Kanban", component.Markup);
    }
}
