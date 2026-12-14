namespace Apta.Tests.Integration.Persistence;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class OfferRepositoryTests(PostgresDatabase postgres) :
    IClassFixture<PostgresDatabase>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    [Fact(DisplayName = "[integration] - when 'filter offers async' is called with credit amount, only offers covering the amount are returned")]
    public async Task When_FilterOffersAsync_IsCalled_WithCreditAmount_Then_OnlyCoveringOffersAreReturned()
    {
        /* arrange: insert an administrator and offers with distinct credit ranges into postgres */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Code, "58113812")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);

        var covering = _fixture.Build<Offer>()
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.MinimumCreditAmount, 50000m)
            .With(entity => entity.MaximumCreditAmount, 500000m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var outside = _fixture.Build<Offer>()
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.MinimumCreditAmount, 600000m)
            .With(entity => entity.MaximumCreditAmount, 900000m)
            .With(entity => entity.IsActive, true)
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Offers.AddRangeAsync([covering, outside], TestContext.Current.CancellationToken);
        await postgres.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var repository = new OfferRepository(postgres.Context, NullLogger<OfferRepository>.Instance);
        var filters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .WithCreditAmount(250000m)
            .WithIsActive(true)
            .WithIsDeleted(false)
            .Build();

        /* act: query offers covering the desired credit amount */
        var result = await repository.FilterOffersAsync(filters, TestContext.Current.CancellationToken);

        /* assert: verify only the covering offer is returned */
        Assert.Single(result);
        Assert.Equal(covering.Id, result.First().Id);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await postgres.CleanDatabaseAsync();
}
