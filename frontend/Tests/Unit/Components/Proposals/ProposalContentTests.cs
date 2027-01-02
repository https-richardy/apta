namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalContentTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public ProposalContentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when the query state has an error, the error message is rendered")]
    public void When_StateHasError_Then_ErrorMessageIsRendered()
    {
        /* arrange: a failed query state without data */
        var state = QueryState<Pagination<ProposalScheme>>.CreateFailure(new InvalidOperationException("boom"), default!);

        /* act: render the content with the failed state */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the error message bar is shown */
        Assert.Contains("Não foi possível carregar as propostas", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the query state carries proposals, the list is rendered first")]
    public void When_StateHasData_Then_ListIsRenderedFirst()
    {
        /* arrange: a successful query state carrying a page of proposals */
        var proposals = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "Maria Silva")
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .CreateMany(2)
            .ToList();

        var page = _fixture.Build<Pagination<ProposalScheme>>()
            .With(pagination => pagination.Items, proposals)
            .Create();

        var state = QueryState<Pagination<ProposalScheme>>.CreateSuccess(page, page);

        /* act: render the content with the successful state */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the table received the proposals from the page */
        var table = content.FindComponent<ProposalsTable>();

        Assert.Equal(proposals.Count, table.Instance.Proposals.Count);
        Assert.Contains("Lista", content.Markup);
        Assert.Contains("Kanban", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the content carries proposals, the kanban view receives the same proposals as stage columns")]
    public void When_StateHasData_Then_KanbanViewReceivesTheSameProposals()
    {
        /* arrange: a successful query state carrying a page of proposals */
        var proposals = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "Maria Silva")
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .CreateMany(2)
            .ToList();

        var page = _fixture.Build<Pagination<ProposalScheme>>()
            .With(pagination => pagination.Items, proposals)
            .Create();

        var state = QueryState<Pagination<ProposalScheme>>.CreateSuccess(page, page);

        /* act: render the content with the successful state */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the kanban received the same proposals and shows the stage columns */
        var kanban = content.FindComponent<ProposalsKanban>();

        Assert.Equal(proposals.Count, kanban.Instance.Proposals.Count);
        Assert.Contains("Em negociação", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the query state is idle, the skeleton is rendered")]
    public void When_StateIsIdle_Then_SkeletonIsRendered()
    {
        /* arrange: an idle query state without data */
        var state = QueryState<Pagination<ProposalScheme>>.CreateIdle(default!);

        /* act: render the content with the idle state */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the skeleton is shown while proposals load */
        var skeleton = content.FindComponent<ProposalsSkeleton>();

        Assert.NotNull(skeleton);
    }

    [Fact(DisplayName = "[component] - when a refetch drops the data, the loaded proposals stay rendered instead of reverting to the skeleton")]
    public void When_RefetchDropsData_Then_LoadedProposalsStayRendered()
    {
        /* arrange: a successful query state carrying a page of proposals */
        var proposals = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.CustomerName, "Maria Silva")
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .CreateMany(2)
            .ToList();

        var page = _fixture.Build<Pagination<ProposalScheme>>()
            .With(pagination => pagination.Items, proposals)
            .Create();

        var success = QueryState<Pagination<ProposalScheme>>.CreateSuccess(page, page);

        /* act: render with data, then re-render with a refetch state that carries no data */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, success));

        content.Render(parameters => parameters
            .Add(component => component.State, QueryState<Pagination<ProposalScheme>>.CreateIdle(default!)));

        /* assert: the tabs still render the loaded proposals and the skeleton is not shown */
        var table = content.FindComponent<ProposalsTable>();

        Assert.Equal(proposals.Count, table.Instance.Proposals.Count);
        Assert.Empty(content.FindComponents<ProposalsSkeleton>());
    }

    [Fact(DisplayName = "[component] - when the pagination controls request the next page, the page change is forwarded")]
    public void When_PaginationRequestsNextPage_Then_PageChangeIsForwarded()
    {
        /* arrange: a successful query state on the first of three pages */
        var proposals = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .CreateMany(2)
            .ToList();

        var page = _fixture.Build<Pagination<ProposalScheme>>()
            .With(pagination => pagination.Items, proposals)
            .With(pagination => pagination.Total, 25)
            .With(pagination => pagination.PageNumber, 1)
            .With(pagination => pagination.PageSize, 10)
            .Create();

        var state = QueryState<Pagination<ProposalScheme>>.CreateSuccess(page, page);
        var requested = 0;

        /* act: render the content and click the next page action */
        var content = Render<ProposalContent>(parameters => parameters
            .Add(component => component.State, state)
            .Add(component => component.OnPageChanged, requestedPage => requested = requestedPage));

        var controls = content.FindComponent<PaginationControls>();

        controls.FindAll("fluent-button")[1].Click();

        /* assert: the second page was requested through the content */
        Assert.Equal(2, requested);
        Assert.Contains("Página 1 de 3", content.Markup);
    }
}
