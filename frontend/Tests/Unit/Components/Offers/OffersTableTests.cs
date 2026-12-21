namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OffersTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public OffersTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with offers, assets label, bids badges and status are shown")]
    public void When_RenderedWithOffers_Then_AssetsLabelBidsBadgesAndStatusAreShown()
    {
        /* arrange: create an active and an inactive offer */
        var active = _fixture.Build<OfferScheme>()
            .With(offer => offer.Assets, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Embedded)
            .With(offer => offer.IsActive, true)
            .Create();

        var inactive = _fixture.Build<OfferScheme>()
            .With(offer => offer.Assets, Assets.LightVehicle)
            .With(offer => offer.Bids, Bids.Fixed)
            .With(offer => offer.IsActive, false)
            .Create();

        /* act: render the table */
        var component = Render<OffersTable>(parameters => parameters
            .Add(table => table.Offers, new List<OfferScheme> { active, inactive }));

        /* assert: verify both offers and their status badges are displayed */
        Assert.Contains("Imóvel", component.Markup);
        Assert.Contains("Veículo leve", component.Markup);
        Assert.Contains("Livre", component.Markup);
        Assert.Contains("Fixo", component.Markup);
        Assert.Contains("Embutido", component.Markup);
        Assert.Contains("Ativa", component.Markup);
        Assert.Contains("Inativa", component.Markup);

        /* assert: verify the administrator id column is not displayed */
        Assert.DoesNotContain(active.AdministratorId, component.Markup);
        Assert.DoesNotContain(inactive.AdministratorId, component.Markup);

        /* assert: verify activation actions match each status */
        Assert.Contains("Inativar", component.Markup);
        Assert.Contains("Ativar", component.Markup);
    }
}
