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

    [Fact(DisplayName = "[component] - when thirteen proposals are paged by ten, navigating forth and back shows each page in the list")]
    public async Task When_ThirteenProposalsPagedByTen_Then_NavigatingForthAndBackShowsEachPage()
    {
        /* arrange: thirteen proposals served page by page by the client */
        var proposals = Enumerable.Range(1, 13)
            .Select(number => _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, $"Cliente {number:00}")
            .With(proposal => proposal.AdministratorName, "Embracon")
            .With(proposal => proposal.Asset, Assets.RealEstate)
            .With(proposal => proposal.Bids, Bids.Free)
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .Create())
            .ToList();

        _client.Setup(client => client.GetProposalsAsync(It.IsAny<ProposalFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProposalFiltersParameters parameters, CancellationToken _) => Result<Pagination<ProposalScheme>>.Success(new Pagination<ProposalScheme>
            {
                Items = [.. proposals.Skip((parameters.Page - 1) * parameters.PageSize).Take(parameters.PageSize)],
                Total = proposals.Count,
                PageNumber = parameters.Page,
                PageSize = parameters.PageSize
            }));

        /* act: render the page and choose ten records per page */
        var component = Render<Pages.Proposals.Proposals>();

        component.WaitForAssertion(() => Assert.Contains("Cliente 13", component.Markup));

        var item = component.FindComponents<FluentMenuItem>()[0];

        await component.InvokeAsync(() => item.Instance.OnClick.InvokeAsync(new MenuItemEventArgs()));

        /* assert: the first page shows the first ten proposals */
        component.WaitForAssertion(() =>
        {
            Assert.Contains("Página 1 de 2", component.Markup);
            Assert.Contains("Cliente 01", component.Markup);
            Assert.Contains("Cliente 10", component.Markup);
            Assert.DoesNotContain("Cliente 11", component.Markup);
        });

        /* act: navigate to the second page */
        component.FindComponent<PaginationControls>().FindAll("fluent-button")[1].Click();

        /* assert: the list shows only the last three proposals */
        component.WaitForAssertion(() =>
        {
            Assert.Contains("Página 2 de 2", component.Markup);
            Assert.Contains("Cliente 11", component.Markup);
            Assert.Contains("Cliente 13", component.Markup);
            Assert.DoesNotContain("Cliente 01", component.Markup);
            Assert.DoesNotContain("Cliente 10", component.Markup);
        });

        /* act: navigate back to the first page */
        component.FindComponent<PaginationControls>().FindAll("fluent-button")[0].Click();

        /* assert: the list shows the first ten proposals again */
        component.WaitForAssertion(() =>
        {
            Assert.Contains("Página 1 de 2", component.Markup);
            Assert.Contains("Cliente 01", component.Markup);
            Assert.Contains("Cliente 10", component.Markup);
            Assert.DoesNotContain("Cliente 11", component.Markup);
        });
    }
}
