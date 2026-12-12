namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OffersTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public OffersTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with offers, asset type and status are shown")]
    public void When_RenderedWithOffers_Then_AssetTypeAndStatusAreShown()
    {
        /* arrange: create an active and an inactive offer */
        var active = _fixture.Build<OfferScheme>()
            .With(offer => offer.AssetType, "imóvel")
            .With(offer => offer.IsActive, true)
            .Create();

        var inactive = _fixture.Build<OfferScheme>()
            .With(offer => offer.AssetType, "veículo")
            .With(offer => offer.IsActive, false)
            .Create();

        /* act: render the table */
        var component = Render<OffersTable>(parameters => parameters
            .Add(table => table.Offers, new List<OfferScheme> { active, inactive }));

        /* assert: verify both offers and their statuses are displayed */
        Assert.Contains("imóvel", component.Markup);
        Assert.Contains("veículo", component.Markup);

        /* assert: verify activation actions match each status */
        Assert.Contains("Inativar", component.Markup);
        Assert.Contains("Ativar", component.Markup);
    }
}
