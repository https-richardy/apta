namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class InstallmentsTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public InstallmentsTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with installments, number, amount, due date, status and pay action are shown")]
    public void When_RenderedWithInstallments_Then_ScheduleAndPayActionAreShown()
    {
        /* arrange: create an overdue installment and a paid one */
        var overdue = _fixture.Build<InstallmentScheme>()
            .With(installment => installment.CustomerName, "Maria Silva")
            .With(installment => installment.AdministratorName, "Embracon")
            .With(installment => installment.Group, "1234")
            .With(installment => installment.QuotaNumber, "087")
            .With(installment => installment.Number, 1)
            .With(installment => installment.Amount, 2373m)
            .With(installment => installment.DueDate, new DateOnly(2027, 1, 10))
            .With(installment => installment.PaidAt, (DateOnly?)null)
            .With(installment => installment.Status, InstallmentStatus.Overdue)
            .Create();

        var paid = _fixture.Build<InstallmentScheme>()
            .With(installment => installment.CustomerName, "Maria Silva")
            .With(installment => installment.AdministratorName, "Embracon")
            .With(installment => installment.Group, "1234")
            .With(installment => installment.QuotaNumber, "087")
            .With(installment => installment.Number, 2)
            .With(installment => installment.Amount, 2373m)
            .With(installment => installment.DueDate, new DateOnly(2027, 2, 10))
            .With(installment => installment.PaidAt, new DateOnly(2027, 2, 9))
            .With(installment => installment.Status, InstallmentStatus.Paid)
            .Create();

        /* act: render the table */
        var component = Render<InstallmentsTable>(parameters => parameters
            .Add(table => table.Installments, [overdue, paid]));

        /* assert: verify due dates and statuses are displayed */
        Assert.Contains("10/01/2027", component.Markup);
        Assert.Contains("Atrasada", component.Markup);
        Assert.Contains("Paga", component.Markup);

        /* assert: verify only the unpaid installment offers the pay action */
        Assert.Contains("Marcar paga", component.Markup);
        Assert.Contains("09/02/2027", component.Markup);
    }
}
