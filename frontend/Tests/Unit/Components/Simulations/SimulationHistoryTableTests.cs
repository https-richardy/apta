namespace Apta.WebUI.Tests.Unit.Components.Simulations;

public sealed class SimulationHistoryTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public SimulationHistoryTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with recorded simulations, customer, asset and best installment are shown")]
    public void When_RenderedWithSimulations_Then_CustomerAssetAndBestInstallmentAreShown()
    {
        /* arrange: create a customer simulation with quoted offers and an anonymous one without offers */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Alfa")
            .With(simulation => simulation.Installment, 1500m)
            .Create();

        var recorded = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerName, "Maria Silva")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.CreatedAt, new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc))
            .With(simulation => simulation.Offers, [offer])
            .Create();

        var anonymous = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerId, (string?)null)
            .With(simulation => simulation.CustomerName, (string?)null)
            .With(simulation => simulation.Asset, Assets.LightVehicle)
            .With(simulation => simulation.CreditAmount, 80000m)
            .With(simulation => simulation.Offers, [])
            .Create();

        /* act: render the history table */
        var component = Render<SimulationHistoryTable>(parameters => parameters
            .Add(table => table.Simulations, [recorded, anonymous]));

        /* assert: verify the customer and the anonymous label are displayed */
        Assert.Contains("Maria Silva", component.Markup);
        Assert.Contains("Sem cliente", component.Markup);

        /* assert: verify the asset labels are displayed */
        Assert.Contains("Imóvel", component.Markup);
        Assert.Contains("Veículo leve", component.Markup);

        /* assert: verify the view action is available for every recorded simulation */
        Assert.Contains("Ver ofertas cotadas", component.Markup);
    }

    [Fact(DisplayName = "[component] - when the view action is clicked, the recorded simulation is selected")]
    public void When_ViewActionClicked_Then_RecordedSimulationIsSelected()
    {
        /* arrange: create a recorded simulation and capture the selection */
        var recorded = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerName, "Maria Silva")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Offers, [])
            .Create();

        var selected = default(SimulationResultScheme);

        var component = Render<SimulationHistoryTable>(parameters => parameters
            .Add(table => table.Simulations, [recorded])
            .Add(table => table.OnSelect, simulation => selected = simulation));

        /* act: click the view action */
        component.FindAll("fluent-button")
            .First(button => button.GetAttribute("title") == "Ver ofertas cotadas")
            .Click();

        /* assert: verify the recorded simulation was selected */
        Assert.Equal(recorded, selected);
    }
}
