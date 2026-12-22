namespace Apta.Tests.Integration.Controllers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class OffersControllerTests(ApplicationFixture factory) :
    IClassFixture<ApplicationFixture>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();
    private readonly JsonSerializerOptions _serializer = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers is called with a valid request, 201 is returned")]
    public async Task When_CreateOffer_IsCalled_WithValidRequest_Then_201CreatedIsReturned()
    {
        /* arrange: persist the administrator the offer belongs to */
        var httpClient = factory.HttpClient;
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Code, "58113812")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, administrator.Id)
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: send POST request to the offers endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/offers", request, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));

        /* assert: deserialize response */
        var result = JsonSerializer.Deserialize<OfferScheme>(content, _serializer);

        /* assert: validate returned offer */
        Assert.NotNull(result);
        Assert.Equal(request.AdministratorId, result.AdministratorId);
        Assert.Equal(Assets.RealEstate, result.Asset);
        Assert.Equal(Bids.Free | Bids.Fixed | Bids.Embedded, result.Bids);
        Assert.True(result.IsActive);

        /* assert: verify enums travel as strings in the json contract */
        Assert.Contains("\"asset\":\"RealEstate\"", content);
        Assert.Contains("Embedded", content);

        /* assert: verify offer was persisted */
        var repository = factory.Services.GetRequiredService<IOfferRepository>();
        var filters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, TestContext.Current.CancellationToken);
        var offer = offers.FirstOrDefault();

        Assert.NotNull(offer);
        Assert.Equal(result.Id, offer.Id);
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers is called with an unknown administrator, 404 is returned")]
    public async Task When_CreateOffer_IsCalled_WithUnknownAdministrator_Then_404NotFoundIsReturned()
    {
        /* arrange: create a request pointing to an administrator that does not exist */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Asset, Assets.LightVehicle)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 30000m)
            .With(offer => offer.MaximumCreditAmount, 200000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 0m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .Create();

        /* act: send POST request to the offers endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/offers", request, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers/import is called with a valid csv and administrator, 202 is returned with no content")]
    public async Task When_ImportOffers_IsCalled_WithValidCsv_Then_202AcceptedIsReturnedWithNoContent()
    {
        /* arrange: resolve the http client and build a valid multipart upload carrying the administrator and the csv */
        var httpClient = factory.HttpClient;
        var csv = "codigo_administradora;ativo;lances;prazo_meses;carta_minima;carta_maxima;taxa_administracao;taxa_antecipada;fundo_reserva;seguro;comissao;descricao\n88888888;RealEstate;Free|Embedded;180;200000;500000;18.5;2.5;1.0;0.5;3.0;Lance embutido";

        using var form = new MultipartFormDataContent
        {
            { new StringContent("administrator_d3TjZUiCvu32Uq2LiapbNWjKa"), "administratorId" }
        };

        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(csv)), "file", "offers.csv");

        /* act: send the multipart POST request to the import endpoint */
        var response = await httpClient.PostAsync("/api/v1/offers/import", form, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the import was accepted with no content */
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.True(string.IsNullOrEmpty(body));
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers/import is called without an administrator, 400 is returned")]
    public async Task When_ImportOffers_IsCalled_WithoutAdministrator_Then_400BadRequestIsReturned()
    {
        /* arrange: resolve the http client and build a multipart upload carrying only the csv */
        var httpClient = factory.HttpClient;

        using var form = new MultipartFormDataContent();

        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("codigo_administradora;ativo\n88888888;RealEstate")), "file", "offers.csv");

        /* act: send the multipart POST request to the import endpoint */
        var response = await httpClient.PostAsync("/api/v1/offers/import", form, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the request was rejected by validation */
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(body));
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers/import is called with a non-csv file, 400 is returned")]
    public async Task When_ImportOffers_IsCalled_WithNonCsvFile_Then_400BadRequestIsReturned()
    {
        /* arrange: resolve the http client and build an upload that is not a csv */
        var httpClient = factory.HttpClient;

        using var form = new MultipartFormDataContent
        {
            { new StringContent("administrator_d3TjZUiCvu32Uq2LiapbNWjKa"), "administratorId" }
        };

        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("not a csv file")), "file", "offers.txt");

        /* act: send the multipart POST request to the import endpoint */
        var response = await httpClient.PostAsync("/api/v1/offers/import", form, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the request was rejected by validation */
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(body));
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/offers/import is called with an empty csv, 422 is returned")]
    public async Task When_ImportOffers_IsCalled_WithEmptyCsv_Then_422UnprocessableEntityIsReturned()
    {
        /* arrange: resolve the http client and build a multipart upload carrying an empty csv file */
        var httpClient = factory.HttpClient;

        using var form = new MultipartFormDataContent
        {
            { new StringContent("administrator_d3TjZUiCvu32Uq2LiapbNWjKa"), "administratorId" }
        };

        form.Add(new ByteArrayContent([]), "file", "offers.csv");

        /* act: send the multipart POST request to the import endpoint */
        var response = await httpClient.PostAsync("/api/v1/offers/import", form, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the empty file was rejected as unprocessable */
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var result = JsonSerializer.Deserialize<Error>(body, _serializer);

        Assert.NotNull(result);
        Assert.Equal(OfferErrors.NoFileContent, result);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
