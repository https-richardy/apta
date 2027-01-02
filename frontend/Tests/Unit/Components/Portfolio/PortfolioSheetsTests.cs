namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class PortfolioSheetsTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotasClient> _client = new();

    public PortfolioSheetsTests()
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

    [Fact(DisplayName = "[component] - when the next page is requested in the due installments sheet, the second page is loaded")]
    public void When_NextPageRequestedInDueInstallmentsSheet_Then_SecondPageIsLoaded()
    {
        /* arrange: the client serves due installments page by page */
        var installments = _fixture.Build<InstallmentScheme>()
            .With(installment => installment.CustomerName, "Maria Silva")
            .With(installment => installment.Status, InstallmentStatus.Overdue)
            .With(installment => installment.DueDate, new DateOnly(2026, 12, 20))
            .With(installment => installment.PaidAt, (DateOnly?)null)
            .CreateMany(3)
            .ToList();

        _client.Setup(client => client.GetDueInstallmentsAsync(It.IsAny<DueInstallmentsParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DueInstallmentsParameters parameters, CancellationToken _) => Result<Pagination<InstallmentScheme>>.Success(new Pagination<InstallmentScheme>
            {
                Items = installments,
                Total = 30,
                PageNumber = parameters.Page,
                PageSize = parameters.PageSize
            }));

        /* act: render the sheet and request the next page */
        var component = Render<FluentProviders>();
        var dialogService = Services.GetRequiredService<IDialogService>();

        _ = component.InvokeAsync(() => dialogService.ShowDrawerAsync<DueInstallmentsSheet>(options =>
        {
            options.Alignment = DialogAlignment.End;
            options.Width = "760px";
        }));

        component.WaitForAssertion(() => Assert.Contains("Página 1 de 2", component.Markup));

        component.FindComponent<PaginationControls>().FindAll("fluent-button")[1].Click();

        /* assert: the second page was loaded through the query */
        component.WaitForAssertion(() => Assert.Contains("Página 2 de 2", component.Markup));

        _client.Verify(client => client.GetDueInstallmentsAsync(It.Is<DueInstallmentsParameters>(parameters => parameters.Page == 2), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "[component] - when the next page is requested in the quota installments sheet, the second page is loaded")]
    public void When_NextPageRequestedInQuotaInstallmentsSheet_Then_SecondPageIsLoaded()
    {
        /* arrange: the client serves the quota installments page by page */
        var quota = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "Maria Silva")
            .With(quota => quota.AdministratorName, "EMBRACON")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .Create();

        var installments = _fixture.Build<InstallmentScheme>()
            .With(installment => installment.CustomerName, "Maria Silva")
            .With(installment => installment.Status, InstallmentStatus.Pending)
            .With(installment => installment.DueDate, new DateOnly(2027, 1, 10))
            .With(installment => installment.PaidAt, (DateOnly?)null)
            .CreateMany(3)
            .ToList();

        _client.Setup(client => client.GetInstallmentsAsync(It.IsAny<InstallmentFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((InstallmentFiltersParameters parameters, CancellationToken _) => Result<Pagination<InstallmentScheme>>.Success(new Pagination<InstallmentScheme>
            {
                Items = installments,
                Total = 30,
                PageNumber = parameters.Page,
                PageSize = parameters.PageSize
            }));

        /* act: render the sheet and request the next page */
        var component = Render<FluentProviders>();
        var dialogService = Services.GetRequiredService<IDialogService>();

        _ = component.InvokeAsync(() => dialogService.ShowDrawerAsync<QuotaInstallmentsSheet>(options =>
        {
            options.Data = quota;
            options.Alignment = DialogAlignment.End;
            options.Width = "760px";
        }));

        component.WaitForAssertion(() => Assert.Contains("Página 1 de 2", component.Markup));

        component.FindComponent<PaginationControls>().FindAll("fluent-button")[1].Click();

        /* assert: the second page was loaded through the query */
        component.WaitForAssertion(() => Assert.Contains("Página 2 de 2", component.Markup));

        _client.Verify(client => client.GetInstallmentsAsync(It.Is<InstallmentFiltersParameters>(parameters => parameters.QuotaId == quota.Id && parameters.Page == 2), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "[component] - when the next page is requested in the quota assemblies sheet, the second page is loaded")]
    public void When_NextPageRequestedInQuotaAssembliesSheet_Then_SecondPageIsLoaded()
    {
        /* arrange: the client serves the quota assemblies page by page */
        var quota = _fixture.Build<QuotaScheme>()
            .With(quota => quota.CustomerName, "Maria Silva")
            .With(quota => quota.AdministratorName, "EMBRACON")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        var assemblies = _fixture.Build<AssemblyScheme>()
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .With(assembly => assembly.Date, new DateOnly(2026, 12, 10))
            .CreateMany(3)
            .ToList();

        _client.Setup(client => client.GetAssembliesAsync(It.IsAny<AssemblyFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssemblyFiltersParameters parameters, CancellationToken _) => Result<Pagination<AssemblyScheme>>.Success(new Pagination<AssemblyScheme>
            {
                Items = assemblies,
                Total = 15,
                PageNumber = parameters.Page,
                PageSize = parameters.PageSize
            }));

        /* act: render the sheet and request the next page */
        var component = Render<FluentProviders>();
        var dialogService = Services.GetRequiredService<IDialogService>();

        _ = component.InvokeAsync(() => dialogService.ShowDrawerAsync<QuotaAssembliesSheet>(options =>
        {
            options.Data = quota;
            options.Alignment = DialogAlignment.End;
            options.Width = "760px";
        }));

        component.WaitForAssertion(() => Assert.Contains("Página 1 de 2", component.Markup));

        component.FindComponent<PaginationControls>().FindAll("fluent-button")[1].Click();

        /* assert: the second page was loaded through the query */
        component.WaitForAssertion(() => Assert.Contains("Página 2 de 2", component.Markup));

        _client.Verify(client => client.GetAssembliesAsync(It.Is<AssemblyFiltersParameters>(parameters => parameters.QuotaId == quota.Id && parameters.Page == 2), It.IsAny<CancellationToken>()), Times.Once);
    }
}
