namespace Apta.Tests.Unit.Handlers;

public sealed class QuotaCreationHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotaRepository> _repository = new();
    private readonly Mock<IProposalRepository> _proposalRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the proposal does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownProposal_Then_FailureResultIsReturned()
    {
        /* arrange: create a quota creation request and configure an empty proposal lookup */
        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(scheme => scheme.Group, "1234")
            .With(scheme => scheme.Number, "087")
            .Create();

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new QuotaCreationHandler(_repository.Object, _proposalRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the quota creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(ProposalErrors.DoesNotExist, result.Error);

        /* assert: verify no quota is inserted */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the proposal exists and has no quota, the quota is created linked to the proposal")]
    public async Task When_HandleAsync_IsCalled_WithProposalWithoutQuota_Then_QuotaIsCreated()
    {
        /* arrange: create a quota creation request for a formalized proposal */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Formalized)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, proposal.Id)
            .With(scheme => scheme.Group, "1234")
            .With(scheme => scheme.Number, "087")
            .Create();

        var scheme = _fixture.Build<QuotaScheme>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .Create();

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quota quota, InsertionBehavior behavior, CancellationToken token) => quota);

        _mapper.Setup(mapper => mapper.Map<QuotaScheme>(It.IsAny<Quota>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<QuotaScheme>> action) => action(token));

        var handler = new QuotaCreationHandler(_repository.Object, _proposalRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the quota creation request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);

        /* assert: verify the quota was created linked to the proposal, awaiting contemplation */
        _repository.Verify(repository => repository.InsertAsync(
            It.Is<Quota>(quota => quota.ProposalId == proposal.Id && quota.Group == "1234" && quota.Number == "087" && quota.Status == QuotaStatus.AwaitingContemplation),
            It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Quota>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when the proposal already has a quota, the existing quota is updated instead of duplicated")]
    public async Task When_HandleAsync_IsCalled_WithProposalWithQuota_Then_QuotaIsNotDuplicated()
    {
        /* arrange: create a quota creation request for a proposal that already has a quota */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Formalized)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Proposal, proposal)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<QuotaCreationScheme>()
            .With(scheme => scheme.ProposalId, proposal.Id)
            .With(scheme => scheme.Group, "5678")
            .With(scheme => scheme.Number, "042")
            .Create();

        var scheme = _fixture.Build<QuotaScheme>()
            .With(entity => entity.Id, quota.Id)
            .With(entity => entity.Group, "5678")
            .With(entity => entity.Number, "042")
            .Create();

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        _repository.Setup(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quota);

        _mapper.Setup(mapper => mapper.Map<QuotaScheme>(It.IsAny<Quota>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<QuotaScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<QuotaScheme>> action) => action(token));

        var handler = new QuotaCreationHandler(_repository.Object, _proposalRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the quota creation request again */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success and the quota kept its identity with corrected group and number */
        Assert.True(result.IsSuccess);
        Assert.Equal("5678", quota.Group);
        Assert.Equal("042", quota.Number);

        /* assert: verify no second quota was inserted */
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()), Times.Once);
    }
}
