namespace Apta.Tests.Integration.Controllers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class SimulationsControllerTests(ApplicationFixture factory) :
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

    [Fact(DisplayName = "[e2e] - when POST /api/v1/simulations is called with a valid request, 200 is returned with the ranked offers")]
    public async Task When_Simulate_IsCalled_WithValidRequest_Then_200OkIsReturnedWithRankedOffers()
    {
        /* arrange: persist the administrator, the customer and the offers to simulate */
        var httpClient = factory.HttpClient;
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.Code, "58113812")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Phone, "11987654321")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var cheaperOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_cheaper")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var expensiveOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_expensive")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, string.Empty)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 25m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 5m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var inactiveOffer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_inactive")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, string.Empty)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 1m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 0m)
            .With(entity => entity.InsuranceRate, 0m)
            .With(entity => entity.CommissionRate, 0m)
            .With(entity => entity.IsActive, false)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.Customers.AddAsync(customer, TestContext.Current.CancellationToken);
        await factory.Context.Offers.AddRangeAsync([expensiveOffer, inactiveOffer, cheaperOffer], TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, customer.Document)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: send POST request to the simulations endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/simulations", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));

        /* assert: deserialize response */
        var result = JsonSerializer.Deserialize<SimulationResultScheme>(content, _serializer);

        /* assert: validate the recorded simulation and the identified customer */
        Assert.NotNull(result);
        Assert.StartsWith("simulation_", result.Id);
        Assert.Null(result.ExpiresAt);
        Assert.Equal(customer.Id, result.CustomerId);
        Assert.Equal(customer.Name, result.CustomerName);
        Assert.Equal(Assets.RealEstate, result.Asset);
        Assert.Equal(100000m, result.CreditAmount);

        /* assert: verify only the active offers are returned, ranked by the lowest total cost */
        Assert.Equal([cheaperOffer.Id, expensiveOffer.Id], result.Offers.Select(simulatedOffer => simulatedOffer.OfferId));

        var simulatedOffer = result.Offers.First();

        Assert.Equal(administrator.Id, simulatedOffer.AdministratorId);
        Assert.Equal(administrator.Name, simulatedOffer.AdministratorName);

        /* assert: verify the golden installment composition of the cheapest offer */
        Assert.Equal(1250.00m, simulatedOffer.CommonFund);
        Assert.Equal(231.25m, simulatedOffer.AdministrationFee);
        Assert.Equal(12.50m, simulatedOffer.ReserveFund);
        Assert.Equal(6.25m, simulatedOffer.Insurance);

        /* assert: verify the quoted rates are part of the snapshot */
        Assert.Equal(18.5m, simulatedOffer.AdministrationFeeRate);
        Assert.Equal(4m, simulatedOffer.CommissionRate);

        /* assert: verify the installment, the total cost, the advance fee and the commission */
        Assert.Equal(1500.00m, simulatedOffer.Installment);
        Assert.Equal(120000.00m, simulatedOffer.TotalCost);
        Assert.Equal(2000.00m, simulatedOffer.AdvanceAdministrationFee);
        Assert.Equal(4000.00m, simulatedOffer.Commission);

        /* assert: verify enums travel as strings in the json contract */
        Assert.Contains("\"asset\":\"RealEstate\"", content);
        Assert.Contains("Embedded", content);
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/simulations is called with an unknown customer, 404 is returned")]
    public async Task When_Simulate_IsCalled_WithUnknownCustomer_Then_404NotFoundIsReturned()
    {
        /* arrange: create a request identifying a customer that does not exist */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, "12345678909")
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: send POST request to the simulations endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/simulations", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));

        /* assert: verify the simulation customer error is returned */
        var result = JsonSerializer.Deserialize<Error>(content, _serializer);

        Assert.NotNull(result);
        Assert.Equal(SimulationErrors.CustomerDoesNotExist, result);
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/simulations is called with an invalid request, 400 is returned")]
    public async Task When_Simulate_IsCalled_WithInvalidRequest_Then_400BadRequestIsReturned()
    {
        /* arrange: create a request with a credit amount that is not greater than zero */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 0m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: send POST request to the simulations endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/simulations", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the request was rejected by validation */
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
    }


    [Fact(DisplayName = "[e2e] - when a simulation is recorded for a customer, GET /api/v1/simulations returns it in the customer history")]
    public async Task When_Simulate_IsCalled_ForCustomer_Then_HistoryReturnsRecordedSimulation()
    {
        /* arrange: persist the administrator, the customer and an eligible offer */
        var httpClient = factory.HttpClient;
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.Code, "58113812")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Phone, "11987654321")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.Customers.AddAsync(customer, TestContext.Current.CancellationToken);
        await factory.Context.Offers.AddAsync(offer, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, customer.Document)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.MaximumInstallment, 2000m)
            .Create();

        /* act: record the simulation and then read the customer history */
        var response = await httpClient.PostAsJsonAsync("/api/v1/simulations", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        var historyResponse = await httpClient.GetAsync($"/api/v1/simulations?customerId={customer.Id}", TestContext.Current.CancellationToken);
        var historyContent = await historyResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify both calls succeed */
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(historyContent));

        /* assert: verify the history returns the recorded simulation with the quoted snapshot */
        var recorded = JsonSerializer.Deserialize<SimulationResultScheme>(content, _serializer);
        var history = JsonSerializer.Deserialize<Pagination<SimulationResultScheme>>(historyContent, _serializer);

        Assert.NotNull(recorded);
        Assert.NotNull(history);
        Assert.Equal(1, history.Total);

        var item = Assert.Single(history.Items);

        Assert.Equal(recorded.Id, item.Id);
        Assert.Equal(customer.Id, item.CustomerId);
        Assert.Equal(customer.Name, item.CustomerName);
        Assert.Equal(80, item.TermInMonths);
        Assert.Equal(2000m, item.MaximumInstallment);
        Assert.Null(item.ExpiresAt);

        var snapshot = Assert.Single(item.Offers);

        Assert.Equal(offer.Id, snapshot.OfferId);
        Assert.Equal(administrator.Name, snapshot.AdministratorName);
        Assert.Equal(18.5m, snapshot.AdministrationFeeRate);
        Assert.Equal(1500.00m, snapshot.Installment);
        Assert.Equal(120000.00m, snapshot.TotalCost);
    }

    [Fact(DisplayName = "[e2e] - when an anonymous simulation is recorded, expired anonymous simulations are cleaned up")]
    public async Task When_Simulate_IsCalled_Anonymously_Then_ExpiredSimulationsAreCleanedUp()
    {
        /* arrange: persist an expired anonymous simulation */
        var httpClient = factory.HttpClient;
        var expired = _fixture.Build<Simulation>()
            .With(entity => entity.Id, "simulation_expired")
            .With(entity => entity.CustomerId, (string?)null)
            .With(entity => entity.CustomerName, (string?)null)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.TermInMonths, (int?)null)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.MaximumInstallment, (decimal?)null)
            .With(entity => entity.ExpiresAt, DateTime.UtcNow.AddDays(-1))
            .With(entity => entity.Offers, [])
            .With(entity => entity.CreatedAt, DateTime.UtcNow.AddDays(-31))
            .With(entity => entity.UpdatedAt, DateTime.UtcNow.AddDays(-31))
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Simulations.AddAsync(expired, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        factory.Context.ChangeTracker.Clear();

        var request = _fixture.Build<SimulationScheme>()
            .With(simulation => simulation.Document, (string?)null)
            .With(simulation => simulation.Phone, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.TermInMonths, (int?)null)
            .With(simulation => simulation.MaximumInstallment, (decimal?)null)
            .Create();

        /* act: record a new anonymous simulation */
        var response = await httpClient.PostAsJsonAsync("/api/v1/simulations", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the anonymous simulation is recorded with the retention expiration */
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));

        var recorded = JsonSerializer.Deserialize<SimulationResultScheme>(content, _serializer);

        Assert.NotNull(recorded);
        Assert.Null(recorded.CustomerId);
        Assert.NotNull(recorded.ExpiresAt);
        Assert.InRange(recorded.ExpiresAt.Value, DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays - 1), DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays + 1));

        /* assert: verify the expired simulation was cleaned up and only the new one remains */
        var remaining = await factory.Context.Simulations
            .AsNoTracking()
            .Select(simulation => simulation.Id)
            .ToListAsync(TestContext.Current.CancellationToken);

        Assert.Equal([recorded.Id], remaining);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
