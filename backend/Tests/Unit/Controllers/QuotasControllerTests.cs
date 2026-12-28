namespace Apta.Tests.Unit.Controllers;

public sealed class QuotasControllerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IDispatcher> _dispatcher = new();

    [Fact(DisplayName = "when filter quotas is called, 200 OK is returned with the paginated quotas")]
    public async Task When_FilterQuotasAsync_IsCalled_Then_OkIsReturned()
    {
        /* arrange: create the request and the dispatched success result */
        var request = _fixture.Create<QuotaFiltersParameters>();
        var page = _fixture.Create<Pagination<QuotaScheme>>();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<Pagination<QuotaScheme>>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<QuotaScheme>>.Success(page));

        /* act: invoke the filter endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.FilterQuotasAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the page */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(page, result.Value);
    }

    [Fact(DisplayName = "when update quota status is called and the update succeeds, 200 OK is returned with the quota")]
    public async Task When_UpdateQuotaStatusAsync_IsCalled_WithSuccessfulUpdate_Then_OkIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched success result */
        var id = _fixture.Create<string>();
        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        var scheme = _fixture.Build<QuotaScheme>()
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<QuotaScheme>>>(dispatchable => ((QuotaStatusUpdateScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<QuotaScheme>.Success(scheme));

        /* act: invoke the update status endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.UpdateQuotaStatusAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the quota */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when update quota status is called and the quota does not exist, 404 Not Found is returned with the error")]
    public async Task When_UpdateQuotaStatusAsync_IsCalled_WithUnknownQuota_Then_NotFoundIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched failure result */
        var id = _fixture.Create<string>();
        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<QuotaScheme>>>(dispatchable => ((QuotaStatusUpdateScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<QuotaScheme>.Failure(QuotaErrors.DoesNotExist));

        /* act: invoke the update status endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.UpdateQuotaStatusAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(QuotaErrors.DoesNotExist, result.Value);
    }

    [Fact(DisplayName = "when create quota is called and the creation succeeds, 201 Created is returned with the quota")]
    public async Task When_CreateQuotaAsync_IsCalled_WithSuccessfulCreation_Then_CreatedIsReturned()
    {
        /* arrange: create the request body and the dispatched success result */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(quota => quota.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .Create();

        var scheme = _fixture.Build<QuotaScheme>()
            .With(quota => quota.ProposalId, request.ProposalId)
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<QuotaScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<QuotaScheme>.Success(scheme));

        /* act: invoke the create endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.CreateQuotaAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 201 Created carrying the quota */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when create quota is called and the proposal does not exist, 404 Not Found is returned with the error")]
    public async Task When_CreateQuotaAsync_IsCalled_WithUnknownProposal_Then_NotFoundIsReturned()
    {
        /* arrange: create the request body and the dispatched failure result */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(quota => quota.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<QuotaScheme>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<QuotaScheme>.Failure(ProposalErrors.DoesNotExist));

        /* act: invoke the create endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.CreateQuotaAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(ProposalErrors.DoesNotExist, result.Value);
    }
}
