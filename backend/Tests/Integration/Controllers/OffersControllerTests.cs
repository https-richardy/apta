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
            .With(offer => offer.Assets, Assets.RealEstate)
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
        Assert.Equal(Assets.RealEstate, result.Assets);
        Assert.Equal(Bids.Free | Bids.Fixed | Bids.Embedded, result.Bids);
        Assert.True(result.IsActive);

        /* assert: verify enums travel as strings in the json contract */
        Assert.Contains("\"assets\":\"RealEstate\"", content);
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
            .With(offer => offer.Assets, Assets.LightVehicle)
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

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
