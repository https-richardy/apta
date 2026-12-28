namespace Apta.Tests.Integration.Controllers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class ProposalsControllerTests(ApplicationFixture factory) :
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

    [Fact(DisplayName = "[e2e] - when POST /api/v1/proposals is called with customer and offer, 201 is returned with the frozen snapshot in negotiation")]
    public async Task When_CreateProposal_IsCalled_WithCustomerAndOffer_Then_201CreatedWithFrozenSnapshotIsReturned()
    {
        /* arrange: persist the administrator, customer and active offer the proposal snapshot comes from */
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

        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, customer.Id)
            .With(proposal => proposal.OfferId, offer.Id)
            .With(proposal => proposal.CreditAmount, 100000m)
            .Create();

        /* act: send POST request to the proposals endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/proposals", request, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));

        /* assert: deserialize response */
        var result = JsonSerializer.Deserialize<ProposalScheme>(content, _serializer);

        /* assert: validate the frozen snapshot born in negotiation */
        Assert.NotNull(result);
        Assert.Equal(customer.Id, result.CustomerId);
        Assert.Equal("Maria Silva", result.CustomerName);
        Assert.Equal("Embracon", result.AdministratorName);
        Assert.Equal(Stage.Negotiation, result.Stage);

        /* assert: verify installment composition, total cost and internal commission */
        Assert.Equal(1500m, result.Installment);
        Assert.Equal(120000m, result.TotalCost);
        Assert.Equal(4000m, result.Commission);
        Assert.Contains("\"stage\":\"Negotiation\"", content);

        /* arrange: change the offer table after the proposal was quoted */
        offer.AdministrationFeeRate = 25m;
        offer.CommissionRate = 9m;
        offer.IsActive = false;

        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        /* act: list the proposals of the customer after the offer changed */
        var listResponse = await httpClient.GetAsync($"/api/v1/proposals?customerId={customer.Id}&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var listContent = await listResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the snapshot did not follow the changed offer */
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var page = JsonSerializer.Deserialize<Pagination<ProposalScheme>>(listContent, _serializer);

        Assert.NotNull(page);
        Assert.Single(page.Items);
        Assert.Equal(18.5m, page.Items.First().AdministrationFeeRate);
        Assert.Equal(4000m, page.Items.First().Commission);

        /* act: move the proposal to the approved stage */
        var move = _fixture.Build<ProposalMoveScheme>()
            .With(proposal => proposal.Id, result.Id)
            .With(proposal => proposal.Stage, Stage.Approved)
            .Create();

        var moveResponse = await httpClient.PatchAsJsonAsync($"/api/v1/proposals/{result.Id}/stage", move, _serializer, TestContext.Current.CancellationToken);
        var moveContent = await moveResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the proposal moved stage */
        Assert.Equal(HttpStatusCode.OK, moveResponse.StatusCode);

        var moved = JsonSerializer.Deserialize<ProposalScheme>(moveContent, _serializer);

        Assert.NotNull(moved);
        Assert.Equal(Stage.Approved, moved.Stage);

        /* act: read the customer view of the proposal */
        var customerResponse = await httpClient.GetAsync($"/api/v1/proposals/{result.Id}/customer", TestContext.Current.CancellationToken);
        var customerContent = await customerResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the customer view carries the quoted terms without commission */
        Assert.Equal(HttpStatusCode.OK, customerResponse.StatusCode);
        Assert.DoesNotContain("commission", customerContent, StringComparison.OrdinalIgnoreCase);

        var customerView = JsonSerializer.Deserialize<ProposalCustomerViewScheme>(customerContent, _serializer);

        Assert.NotNull(customerView);
        Assert.Equal("Maria Silva", customerView.CustomerName);
        Assert.Equal(1500m, customerView.Installment);
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/proposals is called with an unknown customer, 404 is returned")]
    public async Task When_CreateProposal_IsCalled_WithUnknownCustomer_Then_404NotFoundIsReturned()
    {
        /* arrange: create a request pointing to a customer that does not exist */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 100000m)
            .Create();

        /* act: send POST request to the proposals endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/proposals", request, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify http response status and content */
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
    }

    [Fact(DisplayName = "[e2e] - when POST /api/v1/proposals is called without a customer, 400 is returned")]
    public async Task When_CreateProposal_IsCalled_WithoutCustomer_Then_400BadRequestIsReturned()
    {
        /* arrange: create a request without the required customer */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, string.Empty)
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 100000m)
            .Create();

        /* act: send POST request to the proposals endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/proposals", request, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the request was rejected by validation */
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
