namespace Apta.Tests.Unit.Workers;

public sealed class ImportOffersWorkerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IOfferParser> _parser = new();

    [Fact(DisplayName = "when the file carries offers, they are inserted for the selected administrator")]
    public async Task When_HandleAsync_IsCalled_WithOffers_Then_OffersAreInserted()
    {
        /* arrange: the parser returns two offers carrying the selected administrator */
        var inserted = new List<Offer>();
        var offers = _fixture.Build<Offer>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .CreateMany(2)
            .ToList();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Administrator>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Success(offers));

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((IEnumerable<Offer> batch, InsertionBehavior behavior, CancellationToken token) => inserted = [.. batch])
            .Returns(Task.CompletedTask);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify both offers were inserted carrying the administrator identifier */
        Assert.Equal(2, inserted.Count);
        Assert.All(inserted, offer => Assert.Equal("administrator_d3TjZUiCvu32Uq2LiapbNWjKa", offer.AdministratorId));

        /* assert: verify the parser received the selected administrator and the offers were inserted */
        _parser.Verify(parser => parser.ParseOffersAsync(It.Is<Administrator>(entity => entity.Id == "administrator_d3TjZUiCvu32Uq2LiapbNWjKa"), It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "when parsing fails, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithParsingFailure_Then_NothingIsPersisted()
    {
        /* arrange: the administrator exists and the parser reports a failure */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Administrator>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Failure(OfferErrors.NoFileContent));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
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
        /* arrange: the administrator exists and the parser returns no offers */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Administrator>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyCollection<Offer>>.Success([]));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no transaction happened */
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when the administrator does not exist, the file is not parsed and nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithMissingAdministrator_Then_NothingIsParsedOrPersisted()
    {
        /* arrange: the administrator selected for the import cannot be found */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the file was never parsed and no transaction happened */
        _parser.Verify(parser => parser.ParseOffersAsync(It.IsAny<Administrator>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }
}
