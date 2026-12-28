namespace Apta.Tests.Integration.Persistence;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class ProposalRepositoryTests(PostgresDatabase postgres) :
    IClassFixture<PostgresDatabase>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    [Fact(DisplayName = "[integration] - when 'filter proposals async' is called with stage and customer, only proposals matching both are returned")]
    public async Task When_FilterProposalsAsync_IsCalled_WithStageAndCustomer_Then_OnlyMatchingProposalsAreReturned()
    {
        /* arrange: insert administrator, customer, offer and proposals in distinct stages into postgres */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Name, "Embracon")
            .With(entity => entity.Code, "58113812")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Phone, "11987654321")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await postgres.Context.Customers.AddAsync(customer, TestContext.Current.CancellationToken);

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Embedded)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Offers.AddAsync(offer, TestContext.Current.CancellationToken);

        var matching = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.CustomerName, customer.Name)
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.AdministratorName, administrator.Name)
            .With(entity => entity.OfferId, offer.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Embedded)
            .With(entity => entity.Stage, Stage.Analysis)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var otherStage = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.CustomerName, customer.Name)
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.AdministratorName, administrator.Name)
            .With(entity => entity.OfferId, offer.Id)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.Stage, Stage.Negotiation)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Proposals.AddRangeAsync([matching, otherStage], TestContext.Current.CancellationToken);
        await postgres.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var repository = new ProposalRepository(postgres.Context, NullLogger<ProposalRepository>.Instance);
        var filters = ProposalFilters.AsBuilder()
            .WithCustomerId(customer.Id)
            .WithAdministratorId(administrator.Id)
            .WithStage(Stage.Analysis)
            .WithIsDeleted(false)
            .Build();

        /* act: query proposals by customer, administrator and stage */
        var result = await repository.FilterProposalsAsync(filters, TestContext.Current.CancellationToken);
        var total = await repository.CountProposalsAsync(filters, TestContext.Current.CancellationToken);

        /* assert: verify only the matching proposal is returned with enums preserved */
        Assert.Single(result);
        Assert.Equal(matching.Id, result.First().Id);
        Assert.Equal(Stage.Analysis, result.First().Stage);

        /* assert: verify the count matches the filtered proposals */
        Assert.Equal(new System.Numerics.BigInteger(1), total);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await postgres.CleanDatabaseAsync();
}
