namespace Apta.Tests.Integration.Workers;

[Collection(nameof(DisableParallelizationCollection))]
public sealed class ImportOffersWorkerTests(ApplicationFixture factory) :
    IClassFixture<ApplicationFixture>,
    IAsyncLifetime
{
    private readonly Fixture _fixture = new();

    private const string Csv =
        "codigo_administradora;ativo;lances;prazo_meses;carta_minima;carta_maxima;taxa_administracao;taxa_antecipada;fundo_reserva;seguro;comissao;descricao\n" +
        "88888888;RealEstate;Free|Embedded;180;200000;500000;18.5;2.5;1.0;0.5;3.0;lance embutido\n" +
        "88888888;LightVehicle;Free|Fixed;60;40000;120000;16.0;2.0;0.8;0.4;2.5;lance livre e fixo";

    [Fact(DisplayName = "[integration] - when importing a csv file, its offers are created for the administrator identified by the code column")]
    public async Task When_HandleAsync_IsCalled_WithCsvFile_Then_OffersAreCreated()
    {
        /* arrange: persist the administrator identified by the code column */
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
            var worker = new ImportOffersWorker(
                scope.ServiceProvider.GetRequiredService<IOfferRepository>(),
                scope.ServiceProvider.GetRequiredService<IAdministratorRepository>(),
                scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                scope.ServiceProvider.GetRequiredService<IOfferParser>(),
                NullLogger<ImportOffersWorker>.Instance);

            var context = new OffersImportScheme
            {
                File = new Blob { FileName = "offers.csv", Stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv)) }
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

        /* assert: both rows became active offers of the administrator */
        Assert.Equal(2, offers.Count);
        Assert.All(offers, offer => Assert.True(offer.IsActive));

        var realEstate = offers.Single(offer => offer.Asset == Assets.RealEstate);
        Assert.Equal(Bids.Free | Bids.Embedded, realEstate.Bids);
        Assert.Equal(18.5m, realEstate.AdministrationFeeRate);

        var lightVehicle = offers.Single(offer => offer.Asset == Assets.LightVehicle);
        Assert.Equal(Bids.Free | Bids.Fixed, lightVehicle.Bids);
        Assert.Equal(60, lightVehicle.TermInMonths);
    }

    public async ValueTask DisposeAsync() => await ValueTask.FromResult(ValueTask.CompletedTask);
    public async ValueTask InitializeAsync() => await factory.CleanDatabaseAsync();
}
