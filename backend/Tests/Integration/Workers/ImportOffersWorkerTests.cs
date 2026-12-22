namespace Apta.Tests.Integration.Workers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class ImportOffersWorkerTests(ApplicationFixture factory) :
    IClassFixture<ApplicationFixture>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    private const string Csv =
        "codigo_administradora;ativo;lances;prazo_meses;carta_minima;carta_maxima;taxa_administracao;taxa_antecipada;fundo_reserva;seguro;comissao;descricao\n" +
        "88888888;RealEstate;Free|Embedded;180;200000;500000;18.5;2.5;1.0;0.5;3.0;atualizado\n" +
        "88888888;LightVehicle;Free|Fixed;60;40000;120000;16.0;2.0;0.8;0.4;2.5;novo";

    [Fact(DisplayName = "[integration] - when importing a table, matching offers are updated, new ones are created and absent active offers are inactivated")]
    public async Task When_HandleAsync_IsCalled_WithTable_Then_OffersAreReconciledAgainstTheFile()
    {
        /* arrange: persist the administrator that owns the table */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Code, "88888888")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        /* arrange: persist an offer that the file will update and another that the file will inactivate */
        var matching = _fixture.Build<Offer>()
            .With(offer => offer.AdministratorId, administrator.Id)
            .With(offer => offer.Asset, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.TermInMonths, 180)
            .With(offer => offer.MinimumCreditAmount, 200000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 10m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .With(offer => offer.IsActive, true)
            .With(offer => offer.CreatedAt, DateTime.UtcNow)
            .With(offer => offer.UpdatedAt, DateTime.UtcNow)
            .With(offer => offer.IsDeleted, false)
            .Create();

        var stale = _fixture.Build<Offer>()
            .With(offer => offer.AdministratorId, administrator.Id)
            .With(offer => offer.Asset, Assets.Motorcycle)
            .With(offer => offer.Bids, Bids.Free)
            .With(offer => offer.TermInMonths, 60)
            .With(offer => offer.MinimumCreditAmount, 20000m)
            .With(offer => offer.MaximumCreditAmount, 60000m)
            .With(offer => offer.AdministrationFeeRate, 15m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 3m)
            .With(offer => offer.IsActive, true)
            .With(offer => offer.CreatedAt, DateTime.UtcNow)
            .With(offer => offer.UpdatedAt, DateTime.UtcNow)
            .With(offer => offer.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.Offers.AddRangeAsync([matching, stale], TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        /* act: run the import worker with a scope backed by the shared database */
        using (var scope = factory.Services.CreateScope())
        {
            var worker = new ImportOffersWorker(
                scope.ServiceProvider.GetRequiredService<IOfferRepository>(),
                scope.ServiceProvider.GetRequiredService<IAdministratorRepository>(),
                scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                scope.ServiceProvider.GetRequiredService<IOfferParser>(),
                scope.ServiceProvider.GetRequiredService<IValidator<OfferCreationScheme>>(),
                NullLogger<ImportOffersWorker>.Instance);

            var context = new OffersImportScheme
            {
                AdministratorId = administrator.Id,
                File = new Blob { FileName = "offers.csv", Stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv)) }
            };

            await worker.HandleAsync(context, TestContext.Current.CancellationToken);
        }

        /* assert: read the reconciled table back from the database */
        var repository = factory.Services.GetRequiredService<IOfferRepository>();
        var filters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, TestContext.Current.CancellationToken);

        /* assert: the administrator ends up with three offers, two active and the stale one inactivated */
        Assert.Equal(3, offers.Count);

        var updated = offers.Single(offer => offer.Asset == Assets.RealEstate && offer.TermInMonths == 180);
        Assert.Equal(18.5m, updated.AdministrationFeeRate);
        Assert.True(updated.IsActive);

        var created = offers.Single(offer => offer.Asset == Assets.LightVehicle);
        Assert.True(created.IsActive);
        Assert.Equal(Bids.Free | Bids.Fixed, created.Bids);

        var inactivated = offers.Single(offer => offer.Asset == Assets.Motorcycle);
        Assert.False(inactivated.IsActive);
        Assert.False(inactivated.IsDeleted);
    }

    [Fact(DisplayName = "[integration] - when importing the same table twice, the administrator keeps a single set of offers without duplicates")]
    public async Task When_HandleAsync_IsCalled_Twice_Then_NoDuplicatesArePersisted()
    {
        /* arrange: persist the administrator that owns the table */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Code, "88888888")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        /* act: run the import worker twice with the same file */
        for (var attempt = 0; attempt < 2; attempt++)
        {
            using var scope = factory.Services.CreateScope();

            var worker = new ImportOffersWorker(
                scope.ServiceProvider.GetRequiredService<IOfferRepository>(),
                scope.ServiceProvider.GetRequiredService<IAdministratorRepository>(),
                scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                scope.ServiceProvider.GetRequiredService<IOfferParser>(),
                scope.ServiceProvider.GetRequiredService<IValidator<OfferCreationScheme>>(),
                NullLogger<ImportOffersWorker>.Instance);

            var context = new OffersImportScheme
            {
                AdministratorId = administrator.Id,
                File = new Blob { FileName = "offers.csv", Stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv)) }
            };

            await worker.HandleAsync(context, TestContext.Current.CancellationToken);
        }

        /* assert: the administrator still has exactly the two offers from the file */
        var repository = factory.Services.GetRequiredService<IOfferRepository>();
        var filters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, TestContext.Current.CancellationToken);

        Assert.Equal(2, offers.Count);
        Assert.All(offers, offer => Assert.True(offer.IsActive));
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
