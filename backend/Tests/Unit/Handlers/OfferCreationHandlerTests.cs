namespace Apta.Tests.Unit.Handlers;

public sealed class OfferCreationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IAdministratorRepository> _administratorRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the administrator does not exist, failure result is returned and the offer is not persisted")]
    public async Task When_HandleAsync_IsCalled_WithUnknownAdministrator_Then_FailureResultIsReturned()
    {
        /* arrange: create a valid request and configure an empty administrator lookup */

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Embedded)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new OfferCreationHandler(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(AdministratorErrors.DoesNotExist, result.Error);

        /* assert: verify no persistence happens */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Offer>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the administrator exists, the offer is persisted and a success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithExistingAdministrator_Then_OfferIsPersistedAndSuccessResultIsReturned()
    {
        /* arrange: create a valid request, mapped entity and expected response scheme */

        var request = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Embedded)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.AdvanceAdministrationFeeRate, 2m)
            .With(offer => offer.ReserveFundRate, 1m)
            .With(offer => offer.InsuranceRate, 0.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, request.AdministratorId)
            .With(entity => entity.IsDeleted, false)
            .Create();
        var offer = _fixture.Create<Offer>();
        var scheme = _fixture.Create<OfferScheme>();

        _administratorRepository.Setup(repository => repository.FilterAdministratorsAsync(It.IsAny<AdministratorFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([administrator]);

        _mapper.Setup(mapper => mapper.Map<Offer>(request))
            .Returns(offer);

        _repository.Setup(repository => repository.InsertAsync(offer, It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(offer);

        _mapper.Setup(mapper => mapper.Map<OfferScheme>(offer))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<OfferScheme>> action) => action(token));

        var handler = new OfferCreationHandler(_repository.Object, _administratorRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);

        /* assert: verify the offer was persisted inside a transaction */
        _repository.Verify(repository => repository.InsertAsync(offer, It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()), Times.Once);
    }
}
