namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class DueInstallmentsContentTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public DueInstallmentsContentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when the query state carries due installments, the urgency summary and the action to open them are rendered")]
    public void When_StateHasData_Then_SummaryStripIsRendered()
    {
        /* arrange: a successful query state carrying two overdue and one upcoming installment */
        var overdue = _fixture.Build<InstallmentScheme>()
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, new DateOnly(2027, 1, 10))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .With(entity => entity.Status, InstallmentStatus.Overdue)
            .CreateMany(2)
            .ToList();

        var upcoming = _fixture.Build<InstallmentScheme>()
            .With(entity => entity.Amount, 1500m)
            .With(entity => entity.DueDate, new DateOnly(2027, 2, 10))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .With(entity => entity.Status, InstallmentStatus.Pending)
            .Create();

        var page = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [.. overdue, upcoming])
            .Create();

        var state = QueryState<Pagination<InstallmentScheme>>.CreateSuccess(page, page);

        /* act: render the content with the successful state, capturing the open callback */
        IReadOnlyCollection<InstallmentScheme>? opened = null;

        var content = Render<DueInstallmentsContent>(parameters => parameters
            .Add(component => component.State, state)
            .Add(component => component.OnOpen, installments => opened = installments));

        /* assert: the compact summary is shown and the full table is deferred out of the strip */
        Assert.Contains("atrasadas", content.Markup);
        Assert.Contains("vencem em 7 dias", content.Markup);
        Assert.Empty(content.FindComponents<DueInstallmentsTable>());

        /* assert: the action hands the due installments off to be opened on demand */
        content.Find("fluent-button").Click();

        Assert.NotNull(opened);
        Assert.Equal(3, opened!.Count);
    }

    [Fact(DisplayName = "[component] - when nothing is due, the portfolio in good standing message is rendered")]
    public void When_StateHasNoDueInstallments_Then_EmptyMessageIsRendered()
    {
        /* arrange: a successful query state carrying an empty page */
        var page = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [])
            .Create();

        var state = QueryState<Pagination<InstallmentScheme>>.CreateSuccess(page, page);

        /* act: render the content with the empty state */
        var content = Render<DueInstallmentsContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the empty due message is shown */
        Assert.Contains("Carteira em dia", content.Markup);
    }
}
