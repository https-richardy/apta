namespace Apta.Tests.Unit.Controllers;

public sealed class ProposalsControllerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IDispatcher> _dispatcher = new();

    [Fact(DisplayName = "when create proposal is called and the creation succeeds, 201 Created is returned with the proposal")]
    public async Task When_CreateProposalAsync_IsCalled_WithSuccessfulCreation_Then_CreatedIsReturned()
    {
        /* arrange: create the request body and the dispatched success result */
        var request = _fixture.Create<ProposalCreationScheme>();
        var scheme = _fixture.Build<ProposalScheme>()
            .With(proposal => proposal.Stage, Stage.Negotiation)
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<ProposalScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalScheme>.Success(scheme));

        var controller = new ProposalsController(_dispatcher.Object);

        /* act: invoke the create endpoint */
        var response = await controller.CreateProposalAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 201 Created carrying the proposal */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when create proposal is called with a credit amount outside the offer range, 422 Unprocessable Entity is returned")]
    public async Task When_CreateProposalAsync_IsCalled_WithCreditAmountOutsideOfferRange_Then_UnprocessableEntityIsReturned()
    {
        /* arrange: create the request body and the dispatched failure result */
        var request = _fixture.Create<ProposalCreationScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<ProposalScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalScheme>.Failure(ProposalErrors.CreditAmountOutsideOfferRange));

        var controller = new ProposalsController(_dispatcher.Object);

        /* act: invoke the create endpoint */
        var response = await controller.CreateProposalAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 422 Unprocessable Entity carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status422UnprocessableEntity, result.StatusCode);
        Assert.Equal(ProposalErrors.CreditAmountOutsideOfferRange, result.Value);
    }

    [Fact(DisplayName = "when move proposal is called and the proposal does not exist, 404 Not Found is returned with the error")]
    public async Task When_MoveProposalAsync_IsCalled_WithUnknownProposal_Then_NotFoundIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched failure result */
        var id = _fixture.Create<string>();
        var request = _fixture.Build<ProposalMoveScheme>()
            .With(proposal => proposal.Stage, Stage.Submission)
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<ProposalScheme>>>(dispatchable => ((ProposalMoveScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalScheme>.Failure(ProposalErrors.DoesNotExist));

        var controller = new ProposalsController(_dispatcher.Object);

        /* act: invoke the move endpoint */
        var response = await controller.MoveProposalAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(ProposalErrors.DoesNotExist, result.Value);
    }

    [Fact(DisplayName = "when proposal customer view is called and the proposal exists, 200 OK is returned with the customer view")]
    public async Task When_ProposalCustomerViewAsync_IsCalled_WithExistingProposal_Then_OkIsReturned()
    {
        /* arrange: create the request and the dispatched success result */
        var request = _fixture.Create<ProposalCustomerViewParameters>();
        var scheme = _fixture.Create<ProposalCustomerViewScheme>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<ProposalCustomerViewScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalCustomerViewScheme>.Success(scheme));

        var controller = new ProposalsController(_dispatcher.Object);

        /* act: invoke the customer view endpoint */
        var response = await controller.ProposalCustomerViewAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the customer view */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when filter proposals is called, 200 OK is returned with the paginated proposals")]
    public async Task When_FilterProposalsAsync_IsCalled_Then_OkIsReturned()
    {
        /* arrange: create the request and the dispatched success result */
        var request = _fixture.Create<ProposalFiltersParameters>();
        var page = _fixture.Create<Pagination<ProposalScheme>>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<Pagination<ProposalScheme>>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<ProposalScheme>>.Success(page));

        var controller = new ProposalsController(_dispatcher.Object);

        /* act: invoke the filter endpoint */
        var response = await controller.FilterProposalsAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the page */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(page, result.Value);
    }
}
