namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OfferPageTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IOffersClient> _client = new();
    private readonly Mock<IAdministratorsClient> _administratorsClient = new();

    public OfferPageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(_client.Object);
        Services.AddSingleton(_administratorsClient.Object);

        Services.AddScoped<OffersService>();
        Services.AddScoped<AdministratorsService>();

        var configuration = new MapperConfiguration(mapper =>
        {
            mapper.AddMaps(typeof(OfferMapper).Assembly);
        });

        Services.AddSingleton(configuration.CreateMapper());
    }

    [Fact(DisplayName = "[component] - when rendered, the loaded offers are shown through the content")]
    public void When_Rendered_Then_LoadedOffersAreShown()
    {
        /* arrange: the client serves a page of offers */
        var offers = _fixture.Build<OfferScheme>()
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.IsActive, true)
            .CreateMany(3)
            .ToList();

        var page = _fixture.Build<Pagination<OfferScheme>>()
            .With(pagination => pagination.Items, offers)
            .Create();

        _client.Setup(client => client.GetOffersAsync(It.IsAny<OfferFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<OfferScheme>>.Success(page));

        /* act: render the page */
        var component = Render<Pages.Offers.Offers>();

        /* assert: once the query settles, every offer is displayed, without filter fields */
        component.WaitForAssertion(() =>
            Assert.All(offers, offer => Assert.Contains(offer.Asset.ToDisplayName(), component.Markup)));
        Assert.DoesNotContain("Somente ativas", component.Markup);
        Assert.DoesNotContain("Filtrar", component.Markup);
    }

    [Fact(DisplayName = "[component] - when the add action is clicked, the creation drawer is opened")]
    public void When_AddActionClicked_Then_CreationDrawerIsOpened()
    {
        /* arrange: the clients serve empty pages of offers and administrators */
        var page = _fixture.Build<Pagination<OfferScheme>>()
            .With(pagination => pagination.Items, new List<OfferScheme>())
            .Create();

        _client.Setup(client => client.GetOffersAsync(It.IsAny<OfferFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<OfferScheme>>.Success(page));

        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var providers = Render<FluentProviders>();
        var component = Render<Pages.Offers.Offers>();

        /* act: click the add action */
        component.Find("fluent-button[appearance='primary']").Click();
        providers.WaitForAssertion(() => Assert.Contains("Nova oferta", providers.Markup));
    }

    [Fact(DisplayName = "[component] - when the next page is requested, the offers are loaded again with the second page")]
    public void When_NextPageRequested_Then_OffersAreLoadedWithSecondPage()
    {
        /* arrange: the client serves the first page of a bigger catalog */
        var offers = _fixture.Build<OfferScheme>()
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.IsActive, true)
            .CreateMany(3)
            .ToList();

        var page = _fixture.Build<Pagination<OfferScheme>>()
            .With(pagination => pagination.Items, offers)
            .With(pagination => pagination.Total, 25)
            .With(pagination => pagination.PageNumber, 1)
            .With(pagination => pagination.PageSize, 10)
            .Create();

        _client.Setup(client => client.GetOffersAsync(It.IsAny<OfferFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<OfferScheme>>.Success(page));

        var component = Render<Pages.Offers.Offers>();
        component.WaitForAssertion(() => Assert.Contains("Página 1 de 3", component.Markup));

        /* act: click the next page action in the pagination controls */
        var controls = component.FindComponent<PaginationControls>();
        controls.FindAll("fluent-button")[1].Click();

        /* assert: the client was called again asking for the second page */
        component.WaitForAssertion(() => _client.Verify(
            client => client.GetOffersAsync(
                It.Is<OfferFiltersParameters>(parameters => parameters.Page == 2),
                It.IsAny<CancellationToken>()),
            Times.Once));
    }
}
