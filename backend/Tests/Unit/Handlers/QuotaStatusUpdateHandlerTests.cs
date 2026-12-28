namespace Apta.Tests.Unit.Handlers;

public sealed class QuotaStatusUpdateHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotaRepository> _repository = new();
    private readonly Mock<IProposalRepository> _proposalRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the quota does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownQuota_Then_FailureResultIsReturned()
    {
        /* arrange: create a status update request and configure an empty lookup */
        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(quota => quota.Status, QuotaStatus.Contemplated)
            .Create();

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new QuotaStatusUpdateHandler(_repository.Object, _proposalRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the status update request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(QuotaErrors.DoesNotExist, result.Error);

        /* assert: verify no update happens */
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Quota>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()), Times.Never);
    }

    [Theory(DisplayName = "when the quota exists, its status is updated to the provided status and a success result is returned")]
    [InlineData(QuotaStatus.Contemplated)]
    [InlineData(QuotaStatus.CreditUsed)]
    [InlineData(QuotaStatus.Closed)]
    public async Task When_HandleAsync_IsCalled_WithExistingQuota_Then_QuotaStatusIsUpdated(QuotaStatus status)
    {
        /* arrange: create a status update request for a quota awaiting contemplation */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Formalized)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<QuotaStatusUpdateScheme>()
            .With(scheme => scheme.Id, quota.Id)
            .With(scheme => scheme.Status, status)
            .Create();

        var scheme = _fixture.Build<QuotaScheme>()
            .With(entity => entity.Id, quota.Id)
            .With(entity => entity.Status, status)
            .Create();

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        _repository.Setup(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quota);

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _mapper.Setup(mapper => mapper.Map<QuotaScheme>(It.IsAny<(Quota, Proposal)>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<QuotaScheme>> action) => action(token));

        var handler = new QuotaStatusUpdateHandler(_repository.Object, _proposalRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the status update request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and updated quota */
        Assert.True(result.IsSuccess);
        Assert.Equal(status, quota.Status);

        /* assert: verify the quota was updated inside a transaction */
        _repository.Verify(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()), Times.Once);
    }
}
