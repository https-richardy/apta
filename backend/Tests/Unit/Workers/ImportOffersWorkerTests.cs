namespace Apta.Tests.Unit.Workers;

public sealed class ImportOffersWorkerTests
{
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IOfferParser> _parser = new();
    private readonly OfferCreationSchemeValidator _validator = new();

    private readonly Administrator _administrator = new()
    {
        Id = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
        Code = "88888888",
        Name = "Administradora Exemplo"
    };

    [Fact(DisplayName = "when the administrator does not exist, the file is not parsed and nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithUnknownAdministrator_Then_FileIsNotParsedAndNothingIsPersisted()
    {
        /* arrange: the administrator repository returns no administrator for the import */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the file was never parsed and no transaction happened */
        _parser.Verify(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when parsing fails, nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithParsingFailure_Then_NothingIsPersisted()
    {
        /* arrange: the administrator exists but the parser reports a failure */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Failure(OfferErrors.InvalidImportFile));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify no existing offers were queried and no transaction happened */
        _repository.Verify(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when every row is rejected, the table is left untouched and nothing is persisted")]
    public async Task When_HandleAsync_IsCalled_WithOnlyRejectedRows_Then_TableIsLeftUntouched()
    {
        /* arrange: the administrator exists and the only row carries a code from another administrator */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = "00000000",
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free,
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
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the existing table was never read and no transaction happened */
        _repository.Verify(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }

    [Fact(DisplayName = "when a valid row has no existing match, it is inserted as a new offer for the administrator")]
    public async Task When_HandleAsync_IsCalled_WithNewRow_Then_OfferIsInserted()
    {
        /* arrange: the administrator exists with no current offers and the file carries a single valid row */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free,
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
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        var inserted = new List<Offer>();

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((IEnumerable<Offer> batch, InsertionBehavior behavior, CancellationToken token) => inserted = batch.ToList())
            .Returns(Task.CompletedTask);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify a single offer was inserted carrying the administrator identifier */
        Assert.Single(inserted);
        Assert.Equal(_administrator.Id, inserted[0].AdministratorId);
        Assert.Equal(Assets.RealEstate, inserted[0].Asset);

        /* assert: verify no offer was updated */
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when a valid row matches an existing offer by natural key, its rates are updated instead of duplicated")]
    public async Task When_HandleAsync_IsCalled_WithExistingMatch_Then_OfferIsUpdated()
    {
        /* arrange: an existing offer shares the natural key with the incoming row but carries different rates */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        var existing = new Offer
        {
            Id = "offer_existing",
            AdministratorId = _administrator.Id,
            Asset = Assets.RealEstate,
            Bids = Bids.Free,
            Description = string.Empty,
            TermInMonths = 180,
            MinimumCreditAmount = 200000m,
            MaximumCreditAmount = 500000m,
            AdministrationFeeRate = 10m,
            AdvanceAdministrationFeeRate = 2m,
            ReserveFundRate = 1m,
            InsuranceRate = 0.5m,
            CommissionRate = 3m,
            IsActive = true
        };

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([existing]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free | Bids.Embedded,
                        Description = "atualizado",
                        TermInMonths = 180,
                        MinimumCreditAmount = 200000m,
                        MaximumCreditAmount = 500000m,
                        AdministrationFeeRate = 18.5m,
                        AdvanceAdministrationFeeRate = 2m,
                        ReserveFundRate = 1m,
                        InsuranceRate = 0.5m,
                        CommissionRate = 3m
                    }
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.UpdateAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Offer offer, CancellationToken token) => offer);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the existing offer was updated with the new rate and kept active */
        Assert.Equal(18.5m, existing.AdministrationFeeRate);
        Assert.Equal(Bids.Free | Bids.Embedded, existing.Bids);
        Assert.True(existing.IsActive);

        _repository.Verify(repository => repository.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when an active offer is absent from the file, it is inactivated while preserving the record")]
    public async Task When_HandleAsync_IsCalled_WithOfferAbsentFromFile_Then_OfferIsInactivated()
    {
        /* arrange: an active existing offer is not represented by any incoming row */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        var stale = new Offer
        {
            Id = "offer_stale",
            AdministratorId = _administrator.Id,
            Asset = Assets.Motorcycle,
            Bids = Bids.Free,
            Description = string.Empty,
            TermInMonths = 60,
            MinimumCreditAmount = 20000m,
            MaximumCreditAmount = 60000m,
            AdministrationFeeRate = 18.5m,
            AdvanceAdministrationFeeRate = 2m,
            ReserveFundRate = 1m,
            InsuranceRate = 0.5m,
            CommissionRate = 3m,
            IsActive = true
        };

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([stale]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free,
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
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _repository.Setup(repository => repository.UpdateAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Offer offer, CancellationToken token) => offer);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the stale offer was inactivated but not deleted */
        Assert.False(stale.IsActive);
        Assert.False(stale.IsDeleted);

        _repository.Verify(repository => repository.UpdateAsync(stale, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact(DisplayName = "when the file carries a duplicated natural key, the duplicate is rejected and only one offer is inserted")]
    public async Task When_HandleAsync_IsCalled_WithDuplicatedKeyInFile_Then_OnlyOneOfferIsInserted()
    {
        /* arrange: two incoming rows share the same natural key */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free,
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
                new OfferImportRow
                {
                    Line = 3,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Fixed,
                        Description = string.Empty,
                        TermInMonths = 180,
                        MinimumCreditAmount = 200000m,
                        MaximumCreditAmount = 500000m,
                        AdministrationFeeRate = 19m,
                        AdvanceAdministrationFeeRate = 2m,
                        ReserveFundRate = 1m,
                        InsuranceRate = 0.5m,
                        CommissionRate = 3m
                    }
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        var inserted = new List<Offer>();

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task> action) => action(token));

        _repository.Setup(repository => repository.InsertManyAsync(It.IsAny<IEnumerable<Offer>>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .Callback((IEnumerable<Offer> batch, InsertionBehavior behavior, CancellationToken token) => inserted = batch.ToList())
            .Returns(Task.CompletedTask);

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify only the first occurrence of the duplicated key was inserted */
        Assert.Single(inserted);
    }

    [Fact(DisplayName = "when a row fails the manual offer validator, it is rejected and not inserted")]
    public async Task When_HandleAsync_IsCalled_WithInvalidRow_Then_RowIsRejected()
    {
        /* arrange: the incoming row carries a zeroed minimum credit amount that the manual validator rejects */
        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_administrator]);

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var parsing = new OfferImportParsing
        {
            Rows =
            [
                new OfferImportRow
                {
                    Line = 2,
                    AdministratorCode = _administrator.Code,
                    Offer = new Offer
                    {
                        Asset = Assets.RealEstate,
                        Bids = Bids.Free,
                        Description = string.Empty,
                        TermInMonths = 180,
                        MinimumCreditAmount = 0m,
                        MaximumCreditAmount = 500000m,
                        AdministrationFeeRate = 18.5m,
                        AdvanceAdministrationFeeRate = 2m,
                        ReserveFundRate = 1m,
                        InsuranceRate = 0.5m,
                        CommissionRate = 3m
                    }
                }
            ]
        };

        _parser.Setup(parser => parser.ParseOffersAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferImportParsing>.Success(parsing));

        var worker = new ImportOffersWorker(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _parser.Object, _validator, NullLogger<ImportOffersWorker>.Instance);
        var context = new OffersImportScheme
        {
            AdministratorId = _administrator.Id,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: process the import */
        await worker.HandleAsync(context, TestContext.Current.CancellationToken);

        /* assert: verify the invalid row was never persisted */
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task>>()), Times.Never);
    }
}
