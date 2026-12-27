namespace Apta.Tests.Integration.Workers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class ImportOffersWorkerTests(ApplicationFixture factory) :
    IClassFixture<ApplicationFixture>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    [Fact(DisplayName = "[integration] - when importing a csv file, its offers are created for the selected administrator")]
    public async Task When_HandleAsync_IsCalled_WithCsvFile_Then_OffersAreCreated()
    {
        /* arrange: persist the administrator selected for the import */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Code, "88888888")
            .With(entity => entity.CreatedAt, DateTime.UtcNow)
            .With(entity => entity.UpdatedAt, DateTime.UtcNow)
            .With(entity => entity.IsDeleted, false)
            .Create();

        await factory.Context.Administrators.AddAsync(administrator, TestContext.Current.CancellationToken);
        await factory.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        /* act: run the import worker with a scope backed by the shared database */
        using (var scope = factory.Services.CreateScope())
        {
            var offerRepository = scope.ServiceProvider.GetRequiredService<IOfferRepository>();
            var administratorRepository = scope.ServiceProvider.GetRequiredService<IAdministratorRepository>();

            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var offerParser = scope.ServiceProvider.GetRequiredService<IOfferParser>();

            var worker = new ImportOffersWorker(offerRepository, administratorRepository, unitOfWork, offerParser, NullLogger<ImportOffersWorker>.Instance);
            var csv = await File.ReadAllTextAsync("Assets/offers.csv", TestContext.Current.CancellationToken);

            var context = new OffersImportScheme
            {
                AdministratorId = administrator.Id,
                File = new Blob { FileName = "offers.csv", Stream = new MemoryStream(Encoding.UTF8.GetBytes(csv)) }
            };

            await worker.HandleAsync(context, TestContext.Current.CancellationToken);
        }

        /* assert: read the imported offers back from the database */
        var repository = factory.Services.GetRequiredService<IOfferRepository>();
        var filters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, TestContext.Current.CancellationToken);

        var realEstate = offers.Single(offer => offer.Asset == Assets.RealEstate);
        var lightVehicle = offers.Single(offer => offer.Asset == Assets.LightVehicle);

        /* assert: both rows became active offers of the administrator */
        Assert.Equal(2, offers.Count);
        Assert.All(offers, offer => Assert.True(offer.IsActive));

        Assert.Equal(Bids.Free | Bids.Embedded, realEstate.Bids);
        Assert.Equal(18.5m, realEstate.AdministrationFeeRate);

        Assert.Equal(Bids.Free | Bids.Fixed, lightVehicle.Bids);
        Assert.Equal(60, lightVehicle.TermInMonths);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
