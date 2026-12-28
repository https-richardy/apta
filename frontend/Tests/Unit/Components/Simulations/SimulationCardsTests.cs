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
        /* arrange: result with a known offer */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.AdministratorName, "Administradora Alfa")
            .With(simulation => simulation.Bids, Bids.Free | Bids.Embedded)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.Installment, 2800m)
            .With(simulation => simulation.Commission, 16000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Offers, [offer])
            .Create();

        /* act: render the cards */
        var component = Render<SimulationCards>(parameters => parameters.Add(cards => cards.Result, result));

        /* assert: administrator, breakdown labels and highlight are shown */
        Assert.Contains("Administradora Alfa", component.Markup);
        Assert.Contains("Fundo comum", component.Markup);
        Assert.Contains("Melhor pro cliente", component.Markup);
        Assert.Contains("Comissão", component.Markup);
    }

    [Fact(DisplayName = "[component] - the commission tab ranks the offer paying the most commission as the best")]
    public void When_CommissionTabRendered_Then_BestCommissionIsHighlighted()
    {
        /* arrange: cheaper offer pays less commission than the other */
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
            .With(simulation => simulation.Offers, [cheaper, commission])
            .Create();

        /* act: render the cards with both ranking tabs in place */
        var component = Render<SimulationCards>(parameters => parameters.Add(cards => cards.Result, result));

        /* assert: the card highlighted as the best commission is the one paying the most */
        var cards = component.FindComponents<SimulationOfferCard>();
        var bestCommission = cards.Single(card => card.Instance.Highlight == "Melhor comissão");

        Assert.Equal("Administradora Beta", bestCommission.Instance.Offer.AdministratorName);
    }

    [Fact(DisplayName = "[component] - when the create proposal action on a card is clicked, the chosen offer is handed over")]
    public void When_CreateProposalClicked_Then_ChosenOfferIsHandedOver()
    {
        /* arrange: result with a known offer and a callback capturing the choice */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorName, "EMBRACON")
            .With(simulation => simulation.Bids, Bids.Free)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Offers, [offer])
            .Create();

        SimulationOfferScheme? chosen = null;
        var component = Render<SimulationCards>(parameters => parameters
            .Add(cards => cards.Result, result)
            .Add(cards => cards.OnCreateProposal, EventCallback.Factory.Create<SimulationOfferScheme>(this, selected => chosen = selected)));

        /* act: click the create proposal action on the card */
        component.FindAll("fluent-button")
            .First(button => button.TextContent.Contains("Criar proposta"))
            .Click();

        /* assert: the chosen offer was handed over */
        Assert.NotNull(chosen);
        Assert.Equal("offer_d3TjZUiCvu32Uq2LiapbNWjKa", chosen.OfferId);
    }
}
