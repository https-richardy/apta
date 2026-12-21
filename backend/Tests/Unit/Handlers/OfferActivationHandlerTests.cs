namespace Apta.Tests.Unit.Handlers;

public sealed class OfferActivationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IOfferRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the offer does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownOffer_Then_FailureResultIsReturned()
    {
        /* arrange: create an activation request and configure an empty lookup */
        var request = _fixture.Create<OfferActivationScheme>();

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new OfferActivationHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the activation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(OfferErrors.DoesNotExist, result.Error);

        /* assert: verify no update happens */
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the offer exists, its activation status is updated and a success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithExistingOffer_Then_ActivationStatusIsUpdated()
    {
        /* arrange: create an inactivation request for an active offer */
        var offer = _fixture.Build<Offer>()
            .With(entity => entity.IsActive, true)
            .With(entity => entity.IsDeleted, false)
            .Create();
        var request = new OfferActivationScheme { Id = offer.Id, IsActive = false };
        var scheme = _fixture.Build<OfferScheme>()
            .With(entity => entity.Id, offer.Id)
            .With(entity => entity.IsActive, false)
            .Create();

        _repository.Setup(repository => repository.FilterOffersAsync(It.IsAny<OfferFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([offer]);

        _repository.Setup(repository => repository.UpdateAsync(offer, It.IsAny<CancellationToken>()))
            .ReturnsAsync(offer);

        _mapper.Setup(mapper => mapper.Map<OfferScheme>(offer))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<OfferScheme>> action) => action(token));

        var handler = new OfferActivationHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the activation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and inactivated offer */
        Assert.True(result.IsSuccess);
        Assert.False(offer.IsActive);

        /* assert: verify the offer was updated inside a transaction */
        _repository.Verify(repository => repository.UpdateAsync(offer, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<OfferScheme>>>()), Times.Once);
    }
}
