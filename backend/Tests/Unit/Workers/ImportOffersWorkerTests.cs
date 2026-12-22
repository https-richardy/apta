namespace Apta.Tests.Unit.Workers;

public sealed class ImportOffersWorkerTests
{
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IOfferParser> _parser = new();

    private readonly string _administratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa";

    [Fact(DisplayName = "when the file carries offers, they are inserted for the selected administrator")]
    public async Task When_HandleAsync_IsCalled_WithOffers_Then_OffersAreInserted()
    {
        /* arrange: the parser returns two offers carrying the selected administrator */
        var offers = new List<Offer>
        {
            new()
            {
                AdministratorId = _administratorId,
                Description = string.Empty,

                Asset = Assets.RealEstate,
                Bids = Bids.Free | Bids.Embedded,

                TermInMonths = 180,

                MinimumCreditAmount = 200000m,
                MaximumCreditAmount = 500000m,
                AdministrationFeeRate = 18.5m,
                AdvanceAdministrationFeeRate = 2m,
                ReserveFundRate = 1m,
                InsuranceRate = 0.5m,
                CommissionRate = 3m
            },
            new()
            {
                AdministratorId = _administratorId,
                Description = string.Empty,

                Asset = Assets.LightVehicle,
                Bids = Bids.Free | Bids.Fixed,

                TermInMonths = 60,

                MinimumCreditAmount = 40000m,
                MaximumCreditAmount = 120000m,
                AdministrationFeeRate = 16m,
                AdvanceAdministrationFeeRate = 2m,
                ReserveFundRate = 0.8m,
                InsuranceRate = 0.4m,
                CommissionRate = 2.5m
            }
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Success(offers));

        var inserted = new List<Offer>();

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((IEnumerable<Offer> batch, InsertionBehavior behavior, CancellationToken token) => inserted = batch.ToList())
            .Returns(Task.CompletedTask);

        var worker = new ImportOffersWorker(_repository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administratorId,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify both offers were inserted carrying the administrator identifier */
        Assert.Equal(2, inserted.Count);
        Assert.All(inserted, offer => Assert.Equal(_administratorId, offer.AdministratorId));

        /* assert: verify the parser received the selected administrator and the offers were inserted */
        _parser.Verify(parser => parser.ParseOffersAsync(_administratorId, It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "when parsing fails, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithParsingFailure_Then_NothingIsPersisted()
    {
        /* arrange: the parser reports a failure */
        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Failure(OfferErrors.NoFileContent));

        var worker = new ImportOffersWorker(_repository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administratorId,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no transaction happened */
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when the file carries no offers, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithNoOffers_Then_NothingIsPersisted()
    {
        /* arrange: the parser returns no offers */
        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Success([]));

        var worker = new ImportOffersWorker(_repository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administratorId,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no transaction happened */
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }
}
