namespace Apta.Tests.Integration.Persistence;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class SimulationRepositoryTests(PostgresDatabase postgres) :
    IClassFixture<PostgresDatabase>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    [Fact(DisplayName = "[integration] - when 'filter simulations async' is called with customer, only the customer simulations that did not expire are returned with the snapshot")]
    public async Task When_FilterSimulationsAsync_IsCalled_WithCustomer_Then_OnlyCustomerSimulationsAreReturned()
    {
        /* arrange: insert a customer and simulations with distinct owners and expiration into postgres */
        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .With(entity => entity.Phone, "11987654321")
            .With(entity => entity.Document, "12345678909")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Customers.AddAsync(customer, TestContext.Current.CancellationToken);

        var snapshot = _fixture.Build<SimulationOffer>()
            .With(entity => entity.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Embedded)
            .With(entity => entity.Position, 0)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.CommonFund, 1250.00m)
            .With(entity => entity.AdministrationFee, 231.25m)
            .With(entity => entity.AdvanceAdministrationFee, 2000.00m)
            .With(entity => entity.ReserveFund, 12.50m)
            .With(entity => entity.Insurance, 6.25m)
            .With(entity => entity.Installment, 1500.00m)
            .With(entity => entity.TotalCost, 120000.00m)
            .With(entity => entity.Commission, 4000.00m)
            .Create();

        var otherSnapshot = _fixture.Build<SimulationOffer>()
            .With(entity => entity.OfferId, "offer_other")
            .With(entity => entity.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Description, string.Empty)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free)
            .With(entity => entity.Position, 1)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.AdministrationFeeRate, 25m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 0m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 5m)
            .With(entity => entity.CommonFund, 1250.00m)
            .With(entity => entity.AdministrationFee, 312.50m)
            .With(entity => entity.AdvanceAdministrationFee, 0m)
            .With(entity => entity.ReserveFund, 12.50m)
            .With(entity => entity.Insurance, 6.25m)
            .With(entity => entity.Installment, 1581.25m)
            .With(entity => entity.TotalCost, 126500.00m)
            .With(entity => entity.Commission, 5000.00m)
            .Create();

        var recorded = _fixture.Build<Simulation>()
            .With(entity => entity.CustomerId, customer.Id)
            .With(entity => entity.CustomerName, customer.Name)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.MaximumInstallment, 2000m)
            .With(entity => entity.ExpiresAt, (DateTime?)null)
            .With(entity => entity.Offers, [snapshot, otherSnapshot])
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var anonymous = _fixture.Build<Simulation>()
            .With(entity => entity.CustomerId, (string?)null)
            .With(entity => entity.CustomerName, (string?)null)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.TermInMonths, (int?)null)
            .With(entity => entity.CreditAmount, 80000m)
            .With(entity => entity.MaximumInstallment, (decimal?)null)
            .With(entity => entity.ExpiresAt, DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays))
            .With(entity => entity.Offers, [])
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Simulations.AddRangeAsync([recorded, anonymous], TestContext.Current.CancellationToken);
        await postgres.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        postgres.Context.ChangeTracker.Clear();

        var repository = new SimulationRepository(postgres.Context, NullLogger<SimulationRepository>.Instance);
        var filters = SimulationFilters.AsBuilder()
            .WithCustomerId(customer.Id)
            .WithIsExpired(false)
            .WithIsDeleted(false)
            .Build();

        /* act: query the customer simulations that did not expire */
        var result = await repository.FilterSimulationsAsync(filters, TestContext.Current.CancellationToken);
        var total = await repository.CountSimulationsAsync(filters, TestContext.Current.CancellationToken);

        /* assert: verify only the customer simulation is returned and counted */
        Assert.Single(result);
        Assert.Equal(recorded.Id, result.First().Id);
        Assert.Equal(new System.Numerics.BigInteger(1), total);

        /* assert: verify the quoted terms snapshot round-trips through postgres */
        Assert.Equal(2, result.First().Offers.Count);

        var stored = result.First().Offers.First(offer => offer.Position == 0);

        Assert.Equal(snapshot.OfferId, stored.OfferId);
        Assert.Equal(snapshot.AdministratorName, stored.AdministratorName);
        Assert.Equal(Bids.Free | Bids.Embedded, stored.Bids);
        Assert.Equal(18.5m, stored.AdministrationFeeRate);
        Assert.Equal(1500.00m, stored.Installment);
    }

    [Fact(DisplayName = "[integration] - when 'filter simulations async' is called with expiration, only expired simulations are returned")]
    public async Task When_FilterSimulationsAsync_IsCalled_WithExpiration_Then_OnlyExpiredSimulationsAreReturned()
    {
        /* arrange: insert expired, retained and identified simulations into postgres */
        var expired = _fixture.Build<Simulation>()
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

        var retained = _fixture.Build<Simulation>()
            .With(entity => entity.CustomerId, (string?)null)
            .With(entity => entity.CustomerName, (string?)null)
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.TermInMonths, (int?)null)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.MaximumInstallment, (decimal?)null)
            .With(entity => entity.ExpiresAt, DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays))
            .With(entity => entity.Offers, [])
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await postgres.Context.Simulations.AddRangeAsync([expired, retained], TestContext.Current.CancellationToken);
        await postgres.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        postgres.Context.ChangeTracker.Clear();

        var repository = new SimulationRepository(postgres.Context, NullLogger<SimulationRepository>.Instance);
        var filters = SimulationFilters.AsBuilder()
            .WithIsExpired(true)
            .WithIsDeleted(false)
            .Build();

        /* act: query the expired simulations */
        var result = await repository.FilterSimulationsAsync(filters, TestContext.Current.CancellationToken);
        var total = await repository.CountSimulationsAsync(filters, TestContext.Current.CancellationToken);

        /* assert: verify only the expired simulation is returned and counted */
        Assert.Single(result);
        Assert.Equal(expired.Id, result.First().Id);
        Assert.Equal(new System.Numerics.BigInteger(1), total);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await postgres.CleanDatabaseAsync();
}
