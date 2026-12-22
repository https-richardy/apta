namespace Apta.WebUI.Tests.Unit.Components.Offers;

public sealed class OfferImportFormTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IAdministratorsClient> _administratorsClient = new();

    public OfferImportFormTests()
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

    [Fact(DisplayName = "[component] - when rendered, the drop zone instructions are shown with the import and cancel actions")]
    public void When_Rendered_Then_InstructionsAndActionsAreShown()
    {
        /* arrange: the client serves an empty page of administrators */
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        /* act: render the import form with its default model */
        var form = Render<OfferImportForm>();

        /* assert: the drop zone instructions are present */
        Assert.Contains("Administradora", form.Markup);
        Assert.Contains("Arraste o arquivo CSV aqui ou clique para selecionar", form.Markup);
        Assert.Contains("Apenas arquivos .csv, até 30 MB.", form.Markup);

        /* assert: both actions are present */
        Assert.Contains("Importar", form.Markup);
        Assert.Contains("Cancelar", form.Markup);
    }

    [Fact(DisplayName = "[component] - when the model carries a ready file, the success bar shows its name")]
    public void When_ModelCarriesReadyFile_Then_SuccessBarShowsFileName()
    {
        /* arrange: a model carrying a ready csv content and file name */
        var model = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            Content = new MemoryStream([1, 2, 3]),
            FileName = "ofertas.csv"
        };

        /* act: render the form bound to the model */
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.Model, model));

        /* assert: the success bar surfaces with the file name */
        Assert.Contains("Arquivo pronto para importação", form.Markup);
        Assert.Contains("ofertas.csv", form.Markup);
    }

    [Fact(DisplayName = "[component] - when submitted without a file, OnValidSubmit is blocked and the required message is shown")]
    public void When_SubmittedWithoutFile_Then_OnValidSubmitIsBlockedAndRequiredMessageIsShown()
    {
        /* arrange: the default model carries no content nor file name */
        var submitted = false;
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create<OffersImportScheme>(this, _ => submitted = true)));

        /* act: submit the empty form */
        form.Find("form").Submit();

        /* assert: the submit was blocked and the required message surfaced */
        Assert.False(submitted);
        Assert.Contains("selecione um arquivo para importar.", form.Markup);
    }

    [Fact(DisplayName = "[component] - when submitted with a non csv file, OnValidSubmit is blocked and the csv message is shown")]
    public void When_SubmittedWithNonCsvFile_Then_OnValidSubmitIsBlockedAndCsvMessageIsShown()
    {
        /* arrange: a model with content but a file that is not a csv */
        var model = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            Content = new MemoryStream([1, 2, 3]),
            FileName = "ofertas.txt"
        };

        var submitted = false;
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create<OffersImportScheme>(this, _ => submitted = true)));

        /* act: submit the invalid form */
        form.Find("form").Submit();

        /* assert: the submit was blocked and the csv message surfaced */
        Assert.False(submitted);
        Assert.Contains("o arquivo deve ser um .csv.", form.Markup);
    }

    [Fact(DisplayName = "[component] - when submitted with a file over 30 MB, OnValidSubmit is blocked and the size message is shown")]
    public void When_SubmittedWithOversizedFile_Then_OnValidSubmitIsBlockedAndSizeMessageIsShown()
    {
        /* arrange: a csv model whose content exceeds the 30 MB limit */
        var content = new MemoryStream();
        content.SetLength((30 * 1024 * 1024) + 1);

        var model = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            Content = content,
            FileName = "ofertas.csv"
        };

        var submitted = false;
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create<OffersImportScheme>(this, _ => submitted = true)));

        /* act: submit the invalid form */
        form.Find("form").Submit();

        /* assert: the submit was blocked and the size message surfaced */
        Assert.False(submitted);
        Assert.Contains("o arquivo deve ter no máximo 30 MB.", form.Markup);
    }

    [Fact(DisplayName = "[component] - when submitted with a valid csv within the limit, OnValidSubmit is invoked with the model")]
    public void When_SubmittedWithValidCsv_Then_OnValidSubmitIsInvokedWithTheModel()
    {
        /* arrange: a valid csv model within the size limit */
        var model = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            Content = new MemoryStream([1, 2, 3]),
            FileName = "ofertas.csv"
        };

        OffersImportScheme? received = null;
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create<OffersImportScheme>(this, scheme => received = scheme)));

        /* act: submit the valid form */
        form.Find("form").Submit();

        /* assert: the valid submit callback received the model */
        Assert.NotNull(received);
        Assert.Equal("ofertas.csv", received.FileName);
        Assert.Equal("administrator_d3TjZUiCvu32Uq2LiapbNWjKa", received.AdministratorId);
    }

    [Fact(DisplayName = "[component] - when the cancel action is clicked, OnCancel is invoked")]
    public void When_CancelActionIsClicked_Then_OnCancelIsInvoked()
    {
        /* arrange: a form with a captured cancel */
        var cancelled = false;
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.OnCancel, EventCallback.Factory.Create(this, () => cancelled = true)));

        /* act: click the cancel button */
        form.FindAll("fluent-button")[1].Click();

        /* assert: the cancel callback was invoked */
        Assert.True(cancelled);
    }

    [Fact(DisplayName = "[component] - when submitted without an administrator, OnValidSubmit is blocked and the administrator message is shown")]
    public void When_SubmittedWithoutAdministrator_Then_OnValidSubmitIsBlockedAndAdministratorMessageIsShown()
    {
        /* arrange: the client serves an empty page of administrators and the model carries a file without a selected administrator */
        var administratorsPage = _fixture.Build<Pagination<AdministratorScheme>>()
            .With(pagination => pagination.Items, new List<AdministratorScheme>())
            .Create();

        _administratorsClient.Setup(client => client.GetAdministratorsAsync(It.IsAny<AdministratorFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<AdministratorScheme>>.Success(administratorsPage));

        var model = new OffersImportScheme
        {
            Content = new MemoryStream([1, 2, 3]),
            FileName = "ofertas.csv"
        };

        var submitted = false;
        var form = Render<OfferImportForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create<OffersImportScheme>(this, _ => submitted = true)));

        /* act: submit the form without an administrator */
        form.Find("form").Submit();

        /* assert: the submit was blocked and the administrator message surfaced */
        Assert.False(submitted);
        Assert.Contains("Selecione a administradora.", form.Markup);
    }
}
