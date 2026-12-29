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
            .With(quota => quota.FirstDueDate, new DateOnly(2027, 1, 10))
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
            .With(quota => quota.FirstDueDate, new DateOnly(2027, 1, 10))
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
    [Fact(DisplayName = "when filter installments is called, 200 OK is returned with the paginated schedule")]
    public async Task When_FilterInstallmentsAsync_IsCalled_Then_OkIsReturned()
    {
        /* arrange: create the quota identifier, request and the dispatched success result */
        var id = "quota_d3TjZUiCvu32Uq2LiapbNWjKa";
        var request = _fixture.Create<InstallmentFiltersParameters>();
        var page = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [_fixture.Build<InstallmentScheme>()
                .With(installment => installment.DueDate, new DateOnly(2027, 1, 10))
                .With(installment => installment.PaidAt, (DateOnly?)null)
                .Create()])
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<Pagination<InstallmentScheme>>>>(dispatchable => ((InstallmentFiltersParameters)dispatchable).QuotaId == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<InstallmentScheme>>.Success(page));

        /* act: invoke the schedule endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.FilterInstallmentsAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the page */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(page, result.Value);
    }

    [Fact(DisplayName = "when filter due installments is called, 200 OK is returned with the paginated due installments")]
    public async Task When_FilterDueInstallmentsAsync_IsCalled_Then_OkIsReturned()
    {
        /* arrange: create the request and the dispatched success result */
        var request = _fixture.Build<DueInstallmentsParameters>()
            .With(parameters => parameters.Days, 7)
            .Create();

        var page = _fixture.Build<Pagination<InstallmentScheme>>()
            .With(pagination => pagination.Items, [_fixture.Build<InstallmentScheme>()
                .With(installment => installment.DueDate, new DateOnly(2027, 1, 10))
                .With(installment => installment.PaidAt, (DateOnly?)null)
                .Create()])
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.IsAny<IDispatchable<Result<Pagination<InstallmentScheme>>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<InstallmentScheme>>.Success(page));

        /* act: invoke the due installments endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.FilterDueInstallmentsAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the page */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(page, result.Value);
    }

    [Fact(DisplayName = "when pay installment is called and the payment succeeds, 200 OK is returned with the installment")]
    public async Task When_PayInstallmentAsync_IsCalled_WithSuccessfulPayment_Then_OkIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched success result */
        var id = "installment_d3TjZUiCvu32Uq2LiapbNWjKa";
        var request = _fixture.Build<InstallmentPaymentScheme>()
            .With(payment => payment.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .Create();

        var scheme = _fixture.Build<InstallmentScheme>()
            .With(installment => installment.Id, id)
            .With(installment => installment.DueDate, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1))
            .With(installment => installment.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(installment => installment.Status, InstallmentStatus.Paid)
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<InstallmentScheme>>>(dispatchable => ((InstallmentPaymentScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<InstallmentScheme>.Success(scheme));

        /* act: invoke the payment endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.PayInstallmentAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 200 OK carrying the installment */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal(scheme, result.Value);
    }

    [Fact(DisplayName = "when pay installment is called and the installment does not exist, 404 Not Found is returned with the error")]
    public async Task When_PayInstallmentAsync_IsCalled_WithUnknownInstallment_Then_NotFoundIsReturned()
    {
        /* arrange: create the route identifier, request body and the dispatched failure result */
        var id = "installment_d3TjZUiCvu32Uq2LiapbNWjKa";
        var request = _fixture.Build<InstallmentPaymentScheme>()
            .With(payment => payment.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .Create();

        _dispatcher.Setup(dispatcher => dispatcher.DispatchAsync(It.Is<IDispatchable<Result<InstallmentScheme>>>(dispatchable => ((InstallmentPaymentScheme)dispatchable).Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<InstallmentScheme>.Failure(InstallmentErrors.DoesNotExist));

        /* act: invoke the payment endpoint */
        var controller = new QuotasController(_dispatcher.Object);
        var response = await controller.PayInstallmentAsync(id, request, TestContext.Current.CancellationToken);

        /* assert: verify the response is 404 Not Found carrying the error */
        var result = Assert.IsType<ObjectResult>(response);

        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        Assert.Equal(InstallmentErrors.DoesNotExist, result.Value);
    }
}
