namespace Apta.WebUI.Tests.Unit.Components.Simulations;

public sealed class SimulationCardsTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public SimulationCardsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered, cards show installment breakdown and commission")]
    public void When_Rendered_Then_CardsShowBreakdownAndCommission()
    {
        /* arrange: result with a known item */
        var item = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Alfa")
            .With(simulation => simulation.Bids, Bids.Free | Bids.Embedded)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.Installment, 2800m)
            .With(simulation => simulation.Commission, 16000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Items, [item])
            .Create();

        /* act: render the cards */
        var component = Render<SimulationCards>(parameters => parameters
            .Add(cards => cards.Result, result));

        /* assert: administrator, breakdown labels and highlight are shown */
        Assert.Contains("Administradora Alfa", component.Markup);
        Assert.Contains("Fundo comum", component.Markup);
        Assert.Contains("Melhor pro cliente", component.Markup);
        Assert.Contains("Comissão", component.Markup);
    }

    [Fact(DisplayName = "[component] - when commission ranking is selected, the best commission card comes first")]
    public void When_CommissionRankingSelected_Then_BestCommissionComesFirst()
    {
        /* arrange: cheaper item pays less commission than the other */
        var cheaper = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Alfa")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.TotalCost, 200000m)
            .With(simulation => simulation.Commission, 8000m)
            .Create();

        var commission = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Beta")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.TotalCost, 220000m)
            .With(simulation => simulation.Commission, 16000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Items, [cheaper, commission])
            .Create();

        var component = Render<SimulationCards>(parameters => parameters
            .Add(cards => cards.Result, result));

        /* act: switch to the commission ranking */
        component.FindAll("fluent-button")
            .First(button => button.TextContent.Contains("Melhor comissão"))
            .Click();

        /* assert: beta is highlighted first */
        Assert.Contains("Melhor comissão", component.Markup);
        Assert.True(component.Markup.IndexOf("Administradora Beta", StringComparison.Ordinal) < component.Markup.IndexOf("Administradora Alfa", StringComparison.Ordinal));
    }

    [Fact(DisplayName = "when summary is built for the customer, commission is absent")]
    public void When_SummaryBuilt_Then_CommissionIsAbsent()
    {
        /* arrange: item with a distinctive commission value */
        var item = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Alfa")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.Commission, 16000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Items, [item])
            .Create();

        /* act: build the customer summary */
        var summary = SimulationSummary.From(result, result.Items);

        /* assert: administrator is present and commission never leaks */
        Assert.Contains("Administradora Alfa", summary);
        Assert.DoesNotContain("Comissão", summary);
        Assert.DoesNotContain(item.Commission.ToString("C2"), summary);
    }
}
