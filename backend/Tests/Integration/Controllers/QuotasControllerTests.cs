namespace Apta.Tests.Integration.Controllers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class QuotasControllerTests(ApplicationFixture factory) :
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

    [Fact(DisplayName = "[e2e] - when a proposal is formalized with group and quota number, the quota is born in the portfolio and formalizing again does not duplicate it")]
    public async Task When_FormalizeProposal_IsCalled_WithGroupAndNumber_Then_QuotaIsBornInPortfolioWithoutDuplication()
    {
        /* arrange: persist the administrator, customer, offer and approved proposal the quota is born from */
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

        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Id, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.CustomerName, customer.Name)
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.AdministratorName, administrator.Name)
            .With(entity => entity.OfferId, offer.Id)
            .With(entity => entity.Description, offer.Description)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.Stage, Stage.Approved)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 250000m)
            .With(entity => entity.Installment, 2373m)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.Customers.AddAsync(customer, TestContext.Current.CancellationToken);
        await factory.Context.Offers.AddAsync(offer, TestContext.Current.CancellationToken);
        await factory.Context.Proposals.AddAsync(proposal, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        /* act: create the quota informing group and quota number, then formalize the proposal */
        var firstDueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

        var quotaCreation = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, proposal.Id)
            .With(scheme => scheme.Group, "1234")
            .With(scheme => scheme.Number, "087")
            .With(scheme => scheme.FirstDueDate, firstDueDate)
            .Create();

        var quotaResponse = await httpClient.PostAsJsonAsync("/api/v1/quotas", quotaCreation, _serializer, TestContext.Current.CancellationToken);
        var quotaContent = await quotaResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, quotaResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(quotaContent));

        var formalize = _fixture.Build<ProposalStageUpdateScheme>()
            .With(scheme => scheme.Id, proposal.Id)
            .With(scheme => scheme.Stage, Stage.Formalized)
            .Create();

        var formalizeResponse = await httpClient.PatchAsJsonAsync($"/api/v1/proposals/{proposal.Id}/stage", formalize, _serializer, TestContext.Current.CancellationToken);
        var formalizeContent = await formalizeResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the proposal was formalized */
        Assert.Equal(HttpStatusCode.OK, formalizeResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(formalizeContent));

        /* act: list the quotas of the proposal in the portfolio */
        var listResponse = await httpClient.GetAsync($"/api/v1/quotas?proposalId={proposal.Id}&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var listContent = await listResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the quota was born linked to the proposal, awaiting contemplation */
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var page = JsonSerializer.Deserialize<Pagination<QuotaScheme>>(listContent, _serializer);

        Assert.NotNull(page);
        Assert.Single(page.Items);

        var quota = page.Items.First();

        Assert.Equal(proposal.Id, quota.ProposalId);
        Assert.Equal("1234", quota.Group);
        Assert.Equal("087", quota.Number);
        Assert.Equal(QuotaStatus.AwaitingContemplation, quota.Status);

        /* assert: verify the quoted terms are read from the proposal snapshot */
        Assert.Equal("Maria Silva", quota.CustomerName);
        Assert.Equal("Embracon", quota.AdministratorName);
        Assert.Equal(250000m, quota.CreditAmount);

        /* act: move the proposal back and formalize it again */
        var back = _fixture.Build<ProposalStageUpdateScheme>()
            .With(scheme => scheme.Id, proposal.Id)
            .With(scheme => scheme.Stage, Stage.Approved)
            .Create();

        var backResponse = await httpClient.PatchAsJsonAsync($"/api/v1/proposals/{proposal.Id}/stage", back, _serializer, TestContext.Current.CancellationToken);
        var backContent = await backResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, backResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(backContent));

        var quotaAgainResponse = await httpClient.PostAsJsonAsync("/api/v1/quotas", quotaCreation, _serializer, TestContext.Current.CancellationToken);
        var quotaAgainContent = await quotaAgainResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, quotaAgainResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(quotaAgainContent));

        var againResponse = await httpClient.PatchAsJsonAsync($"/api/v1/proposals/{proposal.Id}/stage", formalize, _serializer, TestContext.Current.CancellationToken);
        var againContent = await againResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, againResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(againContent));

        /* act: list the quotas again after formalizing twice */
        var relistResponse = await httpClient.GetAsync($"/api/v1/quotas?proposalId={proposal.Id}&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var relistContent = await relistResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify formalizing again did not duplicate the quota */
        Assert.Equal(HttpStatusCode.OK, relistResponse.StatusCode);

        var relisted = JsonSerializer.Deserialize<Pagination<QuotaScheme>>(relistContent, _serializer);

        Assert.NotNull(relisted);
        Assert.Single(relisted.Items);
        Assert.Equal(quota.Id, relisted.Items.First().Id);

        /* act: list the installment schedule of the quota */
        var scheduleResponse = await httpClient.GetAsync($"/api/v1/quotas/{quota.Id}/installments?page=1&pageSize=100", TestContext.Current.CancellationToken);
        var scheduleContent = await scheduleResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the schedule was generated from the snapshot and formalizing again did not duplicate it */
        Assert.Equal(HttpStatusCode.OK, scheduleResponse.StatusCode);

        var schedule = JsonSerializer.Deserialize<Pagination<InstallmentScheme>>(scheduleContent, _serializer);

        Assert.NotNull(schedule);
        Assert.Equal(80, schedule.Total);
        Assert.Equal(80, schedule.Items.Count);

        var firstInstallment = schedule.Items.First();

        Assert.Equal(1, firstInstallment.Number);
        Assert.Equal(2373m, firstInstallment.Amount);
        Assert.Equal(firstDueDate, firstInstallment.DueDate);
        Assert.Equal(InstallmentStatus.Overdue, firstInstallment.Status);
        Assert.Equal(firstDueDate.AddMonths(79), schedule.Items.Last().DueDate);

        /* act: list the due installments of the portfolio */
        var dueResponse = await httpClient.GetAsync("/api/v1/quotas/installments/due?days=7&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var dueContent = await dueResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the overdue installment is listed for the operator to charge today */
        Assert.Equal(HttpStatusCode.OK, dueResponse.StatusCode);

        var due = JsonSerializer.Deserialize<Pagination<InstallmentScheme>>(dueContent, _serializer);

        Assert.NotNull(due);
        Assert.Contains(due.Items, installment => installment.Id == firstInstallment.Id && installment.Status == InstallmentStatus.Overdue);

        /* act: mark the overdue installment as paid */
        var payment = _fixture.Build<InstallmentPaymentScheme>()
            .With(scheme => scheme.Id, firstInstallment.Id)
            .With(scheme => scheme.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .Create();

        var paymentResponse = await httpClient.PatchAsJsonAsync($"/api/v1/quotas/installments/{firstInstallment.Id}/payment", payment, _serializer, TestContext.Current.CancellationToken);
        var paymentContent = await paymentResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the installment was paid with the payment date */
        Assert.Equal(HttpStatusCode.OK, paymentResponse.StatusCode);

        var paid = JsonSerializer.Deserialize<InstallmentScheme>(paymentContent, _serializer);

        Assert.NotNull(paid);
        Assert.Equal(InstallmentStatus.Paid, paid.Status);
        Assert.Equal(payment.PaidAt, paid.PaidAt);

        /* act: list the due installments again after paying */
        var dueAgainResponse = await httpClient.GetAsync("/api/v1/quotas/installments/due?days=7&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var dueAgainContent = await dueAgainResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the paid installment left the due list */
        Assert.Equal(HttpStatusCode.OK, dueAgainResponse.StatusCode);

        var dueAgain = JsonSerializer.Deserialize<Pagination<InstallmentScheme>>(dueAgainContent, _serializer);

        Assert.NotNull(dueAgain);
        Assert.DoesNotContain(dueAgain.Items, installment => installment.Id == firstInstallment.Id);

        /* act: register the monthly assembly where the quota is not contemplated, with a bid */
        var assemblyDate = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-1);

        var assembly = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, quota.Id)
            .With(scheme => scheme.Date, assemblyDate)
            .With(scheme => scheme.BidAmount, 75000m)
            .With(scheme => scheme.Result, AssemblyResult.NotContemplated)
            .Create();

        var assemblyResponse = await httpClient.PostAsJsonAsync($"/api/v1/quotas/{quota.Id}/assemblies", assembly, _serializer, TestContext.Current.CancellationToken);
        var assemblyContent = await assemblyResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the assembly was registered with the bid and the result */
        Assert.Equal(HttpStatusCode.Created, assemblyResponse.StatusCode);

        var registered = JsonSerializer.Deserialize<AssemblyScheme>(assemblyContent, _serializer);

        Assert.NotNull(registered);
        Assert.Equal(quota.Id, registered.QuotaId);
        Assert.Equal(75000m, registered.BidAmount);
        Assert.Equal(AssemblyResult.NotContemplated, registered.Result);
        Assert.Equal("Maria Silva", registered.CustomerName);
        Assert.Equal("087", registered.QuotaNumber);

        /* act: register the next assembly where the quota contemplates by bid */
        var contemplation = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, quota.Id)
            .With(scheme => scheme.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(scheme => scheme.BidAmount, 105000m)
            .With(scheme => scheme.Result, AssemblyResult.ContemplatedByBid)
            .Create();

        var contemplationResponse = await httpClient.PostAsJsonAsync($"/api/v1/quotas/{quota.Id}/assemblies", contemplation, _serializer, TestContext.Current.CancellationToken);
        var contemplationContent = await contemplationResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the contemplation assembly was registered */
        Assert.Equal(HttpStatusCode.Created, contemplationResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(contemplationContent));

        /* act: list the assembly history of the quota */
        var historyResponse = await httpClient.GetAsync($"/api/v1/quotas/{quota.Id}/assemblies?page=1&pageSize=100", TestContext.Current.CancellationToken);
        var historyContent = await historyResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the history carries both assemblies, most recent first */
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);

        var history = JsonSerializer.Deserialize<Pagination<AssemblyScheme>>(historyContent, _serializer);

        Assert.NotNull(history);
        Assert.Equal(2, history.Total);
        Assert.Equal(AssemblyResult.ContemplatedByBid, history.Items.First().Result);
        Assert.Equal(AssemblyResult.NotContemplated, history.Items.Last().Result);

        /* act: list the quotas again after the contemplation */
        var contemplatedResponse = await httpClient.GetAsync($"/api/v1/quotas?proposalId={proposal.Id}&page=1&pageSize=100", TestContext.Current.CancellationToken);
        var contemplatedContent = await contemplatedResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the quota status became contemplated with the assembly */
        Assert.Equal(HttpStatusCode.OK, contemplatedResponse.StatusCode);

        var contemplated = JsonSerializer.Deserialize<Pagination<QuotaScheme>>(contemplatedContent, _serializer);

        Assert.NotNull(contemplated);
        Assert.Equal(QuotaStatus.Contemplated, contemplated.Items.First().Status);

        /* act: register another assembly for the contemplated quota */
        var rejectedResponse = await httpClient.PostAsJsonAsync($"/api/v1/quotas/{quota.Id}/assemblies", assembly, _serializer, TestContext.Current.CancellationToken);
        var rejectedContent = await rejectedResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify a contemplated quota refuses a new assembly */
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectedResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(rejectedContent));
    }

    [Fact(DisplayName = "[e2e] - when a quota is created without group and quota number, 400 is returned")]
    public async Task When_CreateQuota_IsCalled_WithoutGroupAndNumber_Then_400BadRequestIsReturned()
    {
        /* arrange: create a quota creation request without group and quota number */
        var httpClient = factory.HttpClient;
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(scheme => scheme.Group, string.Empty)
            .With(scheme => scheme.Number, string.Empty)
            .With(scheme => scheme.FirstDueDate, new DateOnly(2027, 1, 10))
            .Create();

        /* act: send POST request to the quotas endpoint */
        var response = await httpClient.PostAsJsonAsync("/api/v1/quotas", request, _serializer, TestContext.Current.CancellationToken);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        /* assert: verify the request was rejected by validation */
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(content));
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
