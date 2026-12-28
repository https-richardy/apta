namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class PortfolioContentTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public PortfolioContentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when the query state has an error, the error message is rendered")]
    public void When_StateHasError_Then_ErrorMessageIsRendered()
    {
        /* arrange: a failed query state without data */
        var state = QueryState<Pagination<QuotaScheme>>.CreateFailure(new InvalidOperationException("boom"), default!);

        /* act: render the content with the failed state */
        var content = Render<PortfolioContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the error message bar is shown */
        Assert.Contains("Não foi possível carregar as cotas da carteira", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the query state carries quotas, the portfolio table is rendered")]
    public void When_StateHasData_Then_PortfolioTableIsRendered()
    {
        /* arrange: a successful query state carrying a page of quotas */
        var quotas = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "Maria Silva")
            .With(quota => quota.Status, QuotaStatus.AwaitingContemplation)
            .CreateMany(2)
            .ToList();

        var page = _fixture.Build<Pagination<QuotaScheme>>()
            .With(pagination => pagination.Items, quotas)
            .Create();

        var state = QueryState<Pagination<QuotaScheme>>.CreateSuccess(page, page);

        /* act: render the content with the successful state */
        var content = Render<PortfolioContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the table received the quotas from the page */
        var table = content.FindComponent<QuotasTable>();

        Assert.Equal(quotas.Count, table.Instance.Quotas.Count);
        Assert.Contains("Maria Silva", content.Markup);
    }

    [Fact(DisplayName = "[component] - when the portfolio is empty, the empty message is rendered")]
    public void When_StateHasNoQuotas_Then_EmptyMessageIsRendered()
    {
        /* arrange: a successful query state carrying an empty page */
        var page = _fixture.Build<Pagination<QuotaScheme>>()
            .With(pagination => pagination.Items, [])
            .Create();

        var state = QueryState<Pagination<QuotaScheme>>.CreateSuccess(page, page);

        /* act: render the content with the empty state */
        var content = Render<PortfolioContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the empty portfolio message is shown */
        Assert.Contains("Nenhuma cota na carteira ainda", content.Markup);
    }
}
