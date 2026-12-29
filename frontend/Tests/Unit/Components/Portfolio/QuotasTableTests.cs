namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class QuotasTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public QuotasTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with quotas, customer, administrator, group, number and status options are shown")]
    public void When_RenderedWithQuotas_Then_CustomerAdministratorGroupNumberAndStatusOptionsAreShown()
    {
        /* arrange: create quotas awaiting contemplation and contemplated */
        var awaiting = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "Maria Silva")
            .With(quota => quota.AdministratorName, "Embracon")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .With(quota => quota.Asset, Assets.RealEstate)
            .With(quota => quota.Status, QuotaStatus.AwaitingContemplation)
            .Create();

        var contemplated = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "João Santos")
            .With(quota => quota.AdministratorName, "Porto Seguro")
            .With(quota => quota.Group, "5678")
            .With(quota => quota.Number, "042")
            .With(quota => quota.Asset, Assets.LightVehicle)
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        /* act: render the table */
        var component = Render<QuotasTable>(parameters => parameters
            .Add(table => table.Quotas, [awaiting, contemplated]));

        /* assert: verify customers, administrators, groups and numbers are displayed */
        Assert.Contains("Maria Silva", component.Markup);
        Assert.Contains("João Santos", component.Markup);
        Assert.Contains("Embracon", component.Markup);
        Assert.Contains("1234", component.Markup);
        Assert.Contains("087", component.Markup);

        /* assert: verify every status is offered to update the quota status */
        Assert.Contains("Aguardando contemplação", component.Markup);
        Assert.Contains("Contemplada", component.Markup);
        Assert.Contains("Carta utilizada", component.Markup);
        Assert.Contains("Encerrada", component.Markup);
        Assert.Contains("Parcelas", component.Markup);
        Assert.Contains("Assembleias", component.Markup);
    }
}
