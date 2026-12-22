namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OfferFormsTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IAdministratorsClient> _administratorsClient = new();

    public OfferFormsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(_administratorsClient.Object);
        Services.AddScoped<AdministratorsService>();
    }

    [Fact(DisplayName = "[component] - when creation form is rendered, assets select and bids checkboxes are shown")]
    public void When_CreationFormRendered_Then_AssetsSelectAndBidsCheckboxesAreShown()
    {
        /* arrange: the client serves an empty page of administrators and the model carries real estate asset with free plus embedded bids */
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var model = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Embedded)
            .Create();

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
        /* arrange: the client serves an empty page of administrators and the model carries motorcycle asset with fixed bids */
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var model = _fixture.Build<UpdateOfferScheme>()
            .With(offer => offer.Asset, Assets.Motorcycle)
            .With(offer => offer.Bids, Bids.Fixed)
            .Create();

        /* act: render the update form */
        var form = Render<OfferUpdateForm>(parameters => parameters
            .Add(component => component.Model, model));

        /* assert: verify the asset and bids fields with portuguese labels */
        Assert.Contains("Tipo de bem", form.Markup);
        Assert.Contains("Tipos de lance", form.Markup);
        Assert.Contains("Salvar alterações", form.Markup);
    }
}
