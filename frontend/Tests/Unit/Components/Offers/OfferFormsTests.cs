namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OfferFormsTests : BunitContext
{
    [Fact(DisplayName = "[component] - when creation form is rendered, assets select and bids checkboxes are shown")]
    public void When_CreationFormRendered_Then_AssetsSelectAndBidsCheckboxesAreShown()
    {
        /* arrange: configure the component test context with fluent ui, dotnet query and an empty administrators page */
        var fixture = new Fixture();
        var administratorsClient = new Mock<IAdministratorsClient>();

        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(administratorsClient.Object);
        Services.AddScoped<AdministratorsService>();

        var administratorsPage = fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        /* arrange: a model with real estate asset and free plus embedded bids */
        var model = new OfferCreationScheme { Asset = Assets.RealEstate, Bids = Bids.Free | Bids.Embedded };

        /* act: render the creation form */
        var form = Render<OfferCreationForm>(parameters => parameters
            .Add(component => component.Model, model));

        /* assert: verify the asset and bids fields with portuguese labels */
        Assert.Contains("Tipo de bem", form.Markup);
        Assert.Contains("Tipos de lance", form.Markup);
        Assert.Contains("Livre", form.Markup);
        Assert.Contains("Fixo", form.Markup);
        Assert.Contains("Embutido", form.Markup);
    }

    [Fact(DisplayName = "[component] - when update form is rendered, assets select and bids checkboxes are shown")]
    public void When_UpdateFormRendered_Then_AssetsSelectAndBidsCheckboxesAreShown()
    {
        /* arrange: configure the component test context with fluent ui, dotnet query and an empty administrators page */
        var fixture = new Fixture();
        var administratorsClient = new Mock<IAdministratorsClient>();

        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(administratorsClient.Object);
        Services.AddScoped<AdministratorsService>();

        var administratorsPage = fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        /* arrange: a model with motorcycle asset and fixed bids */
        var model = new UpdateOfferScheme { Asset = Assets.Motorcycle, Bids = Bids.Fixed };

        /* act: render the update form */
        var form = Render<OfferUpdateForm>(parameters => parameters
            .Add(component => component.Model, model));

        /* assert: verify the asset and bids fields with portuguese labels */
        Assert.Contains("Tipo de bem", form.Markup);
        Assert.Contains("Tipos de lance", form.Markup);
        Assert.Contains("Salvar alterações", form.Markup);
    }
}
