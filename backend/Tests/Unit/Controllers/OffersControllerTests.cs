namespace Apta.Tests.Unit.Controllers;

public sealed class OffersControllerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IDispatcher> _dispatcher = new();

    [Fact(DisplayName = "when create offer is called and the creation succeeds, 201 Created is returned with the offer")]
    public async Task When_CreateOfferAsync_IsCalled_WithSuccessfulCreation_Then_CreatedIsReturned()
    {
        /* arrange: create the request body and the dispatched success result */
        var request = _fixture.Create<OfferCreationScheme>();
        var scheme = _fixture.Create<OfferScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<OfferScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferScheme>.Success(scheme));

        var controller = new OffersController(_dispatcher.Object);

        /* act: invoke the create endpoint */
        var response = await controller.CreateOfferAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 201 Created carrying the offer */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when activate offer is called and the offer does not exist, 404 Not Found is returned with the error")]
    public async Task When_ActivateOfferAsync_IsCalled_WithUnknownOffer_Then_NotFoundIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched failure result */
        var id = _fixture.Create<string>();
        var request = _fixture.Create<OfferActivationScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<OfferScheme>>>(dispatchable => ((OfferActivationScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<OfferScheme>.Failure(OfferErrors.DoesNotExist));

        var controller = new OffersController(_dispatcher.Object);

        /* act: invoke the activation endpoint */
        var response = await controller.ActivateOfferAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(OfferErrors.DoesNotExist, result.Value);
    }

    [Fact(DisplayName = "when delete offer is called and the deletion succeeds, 204 No Content is returned")]
    public async Task When_DeleteOfferAsync_IsCalled_WithSuccessfulDeletion_Then_NoContentIsReturned()
    {
        /* arrange: create the request and the dispatched success result */
        var request = _fixture.Create<OfferDeletionScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var controller = new OffersController(_dispatcher.Object);

        /* act: invoke the delete endpoint */
        var response = await controller.DeleteOfferAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 204 No Content */
        var result = Assert.IsType<StatusCodeResult>(response);

        Assert.Equal(StatusCodes.Status204NoContent, result.StatusCode);
    }
}
