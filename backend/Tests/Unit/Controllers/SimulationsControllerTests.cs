namespace Apta.Tests.Unit.Controllers;

public sealed class SimulationsControllerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IDispatcher> _dispatcher = new();

    [Fact(DisplayName = "when simulate is called and the simulation succeeds, 200 OK is returned with the result")]
    public async Task When_SimulateAsync_IsCalled_WithSuccessfulSimulation_Then_OkIsReturned()
    {
        /* arrange: create the request body and the dispatched success result */
        var request = _fixture.Create<SimulationScheme>();
        var scheme = _fixture.Create<SimulationResultScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<SimulationResultScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SimulationResultScheme>.Success(scheme));

        var controller = new SimulationsController(_dispatcher.Object);

        /* act: invoke the simulate endpoint */
        var response = await controller.SimulateAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the simulation result */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when simulate is called and the identified customer does not exist, 404 Not Found is returned with the error")]
    public async Task When_SimulateAsync_IsCalled_WithUnknownCustomer_Then_NotFoundIsReturned()
    {
        /* arrange: create the request body and the dispatched failure result */
        var request = _fixture.Create<SimulationScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<SimulationResultScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SimulationResultScheme>.Failure(SimulationErrors.CustomerDoesNotExist));

        var controller = new SimulationsController(_dispatcher.Object);

        /* act: invoke the simulate endpoint */
        var response = await controller.SimulateAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(SimulationErrors.CustomerDoesNotExist, result.Value);
    }

    [Fact(DisplayName = "when filter simulations is called and the search succeeds, 200 OK is returned with the recorded simulations")]
    public async Task When_FilterSimulationsAsync_IsCalled_WithSuccessfulSearch_Then_OkIsReturned()
    {
        /* arrange: create the query parameters and the dispatched success result */
        var request = _fixture.Create<SimulationFiltersParameters>();
        var scheme = _fixture.Create<Pagination<SimulationResultScheme>>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<Pagination<SimulationResultScheme>>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<SimulationResultScheme>>.Success(scheme));

        var controller = new SimulationsController(_dispatcher.Object);

        /* act: invoke the filter simulations endpoint */
        var response = await controller.FilterSimulationsAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the recorded simulations */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }
}
