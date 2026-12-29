namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class DueInstallmentsContentTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public DueInstallmentsContentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when the query state carries due installments, the due table is rendered")]
    public void When_StateHasData_Then_DueTableIsRendered()
    {
        /* arrange: a successful query state carrying an overdue installment */
        var installment = _fixture.Build<InstallmentScheme>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Group, "1234")
            .With(entity => entity.QuotaNumber, "087")
            .With(entity => entity.Number, 1)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, new DateOnly(2027, 1, 10))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .With(entity => entity.Status, InstallmentStatus.Overdue)
            .Create();

        var page = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [installment])
            .Create();

        var state = QueryState<Pagination<InstallmentScheme>>.CreateSuccess(page, page);

        /* act: render the content with the successful state */
        var content = Render<DueInstallmentsContent>(parameters => parameters
            .Add(component => component.State, state));

        /* assert: the table received the due installment from the page */
        var table = content.FindComponent<DueInstallmentsTable>();

        Assert.Single(table.Instance.Installments);
        Assert.Contains("Maria Silva", content.Markup);
        Assert.Contains("Atrasada", content.Markup);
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
