namespace Apta.Tests.Unit.Handlers;

public sealed class AssemblyCreationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotaRepository> _quotaRepository = new();
    private readonly Mock<IAssemblyRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the quota does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownQuota_Then_FailureResultIsReturned()
    {
        /* arrange: create an assembly request and configure an empty quota lookup */
        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(scheme => scheme.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(scheme => scheme.BidAmount, (decimal?)null)
            .With(scheme => scheme.Result, AssemblyResult.NotContemplated)
            .Create();

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new AssemblyCreationHandler(_quotaRepository.Object, _repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the assembly request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(QuotaErrors.DoesNotExist, result.Error);

        /* assert: verify no assembly is registered */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Assembly>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<AssemblyScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the quota is already contemplated, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithContemplatedQuota_Then_FailureResultIsReturned()
    {
        /* arrange: create a contemplated quota and an assembly request for it */
        var quota = _fixture.Build<Quota>()
            .With(entity => entity.Id, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.Contemplated)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, quota.Id)
            .With(scheme => scheme.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(scheme => scheme.BidAmount, (decimal?)null)
            .With(scheme => scheme.Result, AssemblyResult.NotContemplated)
            .Create();

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        var handler = new AssemblyCreationHandler(_quotaRepository.Object, _repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the assembly request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(AssemblyErrors.QuotaNotAwaitingContemplation, result.Error);

        /* assert: verify no assembly is registered */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Assembly>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<AssemblyScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the quota is not contemplated in the assembly, the assembly is registered and the quota keeps awaiting contemplation")]
    public async Task When_HandleAsync_IsCalled_WithNotContemplatedResult_Then_AssemblyIsRegistered()
    {
        /* arrange: create a quota awaiting contemplation and an assembly request with a bid */
        var quota = _fixture.Build<Quota>()
            .With(entity => entity.Id, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, quota.Id)
            .With(scheme => scheme.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(scheme => scheme.BidAmount, 75000m)
            .With(scheme => scheme.Result, AssemblyResult.NotContemplated)
            .Create();

        var scheme = _fixture.Build<AssemblyScheme>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Date, request.Date)
            .With(entity => entity.BidAmount, 75000m)
            .With(entity => entity.Result, AssemblyResult.NotContemplated)
            .Create();

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        _repository.Setup(repository => repository.InsertAsync(It.IsAny<Assembly>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assembly assembly, InsertionBehavior behavior, CancellationToken cancellation) => assembly);

        _mapper.Setup(mapper => mapper.Map<AssemblyScheme>(It.IsAny<(Assembly, Quota)>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<AssemblyScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<AssemblyScheme>> action) => action(token));

        var handler = new AssemblyCreationHandler(_quotaRepository.Object, _repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the assembly request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and the quota still awaiting contemplation */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);
        Assert.Equal(QuotaStatus.AwaitingContemplation, quota.Status);

        /* assert: verify the assembly was registered without updating the quota */
        _repository.Verify(repository => repository.InsertAsync(It.Is<Assembly>(assembly => assembly.QuotaId == quota.Id && assembly.BidAmount == 75000m && assembly.Result == AssemblyResult.NotContemplated), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
        _quotaRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Quota>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when the quota contemplates by bid in the assembly, the quota status becomes contemplated in the same transaction")]
    public async Task When_HandleAsync_IsCalled_WithContemplatedByBidResult_Then_QuotaBecomesContemplated()
    {
        /* arrange: create a quota awaiting contemplation and an assembly request contemplated by bid */
        var quota = _fixture.Build<Quota>()
            .With(entity => entity.Id, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(scheme => scheme.QuotaId, quota.Id)
            .With(scheme => scheme.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(scheme => scheme.BidAmount, 105000m)
            .With(scheme => scheme.Result, AssemblyResult.ContemplatedByBid)
            .Create();

        var scheme = _fixture.Build<AssemblyScheme>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Date, request.Date)
            .With(entity => entity.BidAmount, 105000m)
            .With(entity => entity.Result, AssemblyResult.ContemplatedByBid)
            .Create();

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        _repository.Setup(repository => repository.InsertAsync(It.IsAny<Assembly>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assembly assembly, InsertionBehavior behavior, CancellationToken cancellation) => assembly);

        _quotaRepository.Setup(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quota);

        _mapper.Setup(mapper => mapper.Map<AssemblyScheme>(It.IsAny<(Assembly, Quota)>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<AssemblyScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<AssemblyScheme>> action) => action(token));

        var handler = new AssemblyCreationHandler(_quotaRepository.Object, _repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the assembly request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and the quota contemplated */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);
        Assert.Equal(QuotaStatus.Contemplated, quota.Status);

        /* assert: verify the quota was updated inside the transaction */
        _quotaRepository.Verify(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<AssemblyScheme>>>()), Times.Once);
    }
}
