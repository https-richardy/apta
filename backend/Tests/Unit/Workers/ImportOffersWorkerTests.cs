namespace Apta.Tests.Unit.Workers;

public sealed class ImportOffersWorkerTests
{
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IOfferParser> _parser = new();

    private readonly Administrator _administrator = new()
    {
        Id = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
        Code = "88888888",
        Name = "Administradora Exemplo"
    };

    [Fact(DisplayName = "when the file carries offer rows, they are inserted for the administrator identified by the code column")]
    public async Task When_HandleAsync_IsCalled_WithOfferRows_Then_OffersAreInserted()
    {
        /* arrange: the parser returns two rows carrying the administrator code */
        var rows = new List<OfferImportRow>
        {
            new()
            {
                AdministratorCode = _administrator.Code,
                Offer = new Offer
                {
                    Asset = Assets.RealEstate,
                    Bids = Bids.Free | Bids.Embedded,
                    Description = string.Empty,
                    TermInMonths = 180,
                    MinimumCreditAmount = 200000m,
                    MaximumCreditAmount = 500000m,
                    AdministrationFeeRate = 18.5m,
                    AdvanceAdministrationFeeRate = 2m,
                    ReserveFundRate = 1m,
                    InsuranceRate = 0.5m,
                    CommissionRate = 3m
                }
            },
            new()
            {
                AdministratorCode = _administrator.Code,
                Offer = new Offer
                {
                    Asset = Assets.LightVehicle,
                    Bids = Bids.Free | Bids.Fixed,
                    Description = string.Empty,
                    TermInMonths = 60,
                    MinimumCreditAmount = 40000m,
                    MaximumCreditAmount = 120000m,
                    AdministrationFeeRate = 16m,
                    AdvanceAdministrationFeeRate = 2m,
                    ReserveFundRate = 0.8m,
                    InsuranceRate = 0.4m,
                    CommissionRate = 2.5m
                }
            }
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<OfferImportRow>>.Success(rows));

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        var inserted = new List<Offer>();

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((IEnumerable<Offer> batch, InsertionBehavior behavior, CancellationToken token) => inserted = batch.ToList())
            .Returns(Task.CompletedTask);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify both offers were inserted carrying the administrator identifier */
        Assert.Equal(2, inserted.Count);
        Assert.All(inserted, offer => Assert.Equal(_administrator.Id, offer.AdministratorId));

        /* assert: verify the administrator was resolved once by its code */
        _administratorRepository.Verify(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "when parsing fails, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithParsingFailure_Then_NothingIsPersisted()
    {
        /* arrange: the parser reports a failure */
        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<OfferImportRow>>.Failure(OfferErrors.NoFileContent));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no administrator was queried and no transaction happened */
        _administratorRepository.Verify(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when the file carries no rows, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithNoRows_Then_NothingIsPersisted()
    {
        /* arrange: the parser returns no rows */
        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<OfferImportRow>>.Success([]));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no administrator was queried and no transaction happened */
        _administratorRepository.Verify(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }
}
