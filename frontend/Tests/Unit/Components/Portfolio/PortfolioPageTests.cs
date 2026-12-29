namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class PortfolioPageTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotasClient> _client = new();

    public PortfolioPageTests()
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
        Services.AddScoped<QuotasService>();
    }

    [Fact(DisplayName = "[component] - when rendered, the loaded quotas are shown through the content")]
    public void When_Rendered_Then_LoadedQuotasAreShown()
    {
        /* arrange: the client serves a page of quotas */
        var quotas = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "Maria Silva")
            .With(quota => quota.AdministratorName, "Embracon")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .With(quota => quota.Asset, Assets.RealEstate)
            .With(quota => quota.Status, QuotaStatus.AwaitingContemplation)
            .CreateMany(3)
            .ToList();

        var page = _fixture.Build<Pagination<QuotaScheme>>()
            .With(pagination => pagination.Items, quotas)
            .Create();

        _client.Setup(client => client.GetQuotasAsync(It.IsAny<QuotaFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<QuotaScheme>>.Success(page));

        var duePage = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [])
            .With(pagination => pagination.Total, 0)
            .Create();

        _client.Setup(client => client.GetDueInstallmentsAsync(It.IsAny<DueInstallmentsParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<InstallmentScheme>>.Success(duePage));

        /* act: render the page */
        var component = Render<Pages.Portfolio.Portfolio>();

        /* assert: once the query settles, the quotas are displayed */
        component.WaitForAssertion(() => Assert.Contains("Maria Silva", component.Markup));

        Assert.Contains("Carteira", component.Markup);
        Assert.Contains("1234", component.Markup);
        Assert.Contains("Vencimentos", component.Markup);
    }
}
