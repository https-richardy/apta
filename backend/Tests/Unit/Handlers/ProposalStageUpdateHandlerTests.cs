namespace Apta.Tests.Unit.Handlers;

public sealed class ProposalStageUpdateHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalRepository> _repository = new();
    private readonly Mock<IQuotaRepository> _quotaRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the proposal does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownProposal_Then_FailureResultIsReturned()
    {
        /* arrange: create a stage update request and configure an empty lookup */
        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, Stage.Submission)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new ProposalStageUpdateHandler(_repository.Object, _quotaRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the stage update request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(ProposalErrors.DoesNotExist, result.Error);

        /* assert: verify no update happens */
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Proposal>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Never);
    }

    [Theory(DisplayName = "when the proposal exists, its stage is updated to the provided stage and a success result is returned")]
    [InlineData(Stage.Submission)]
    [InlineData(Stage.Analysis)]
    [InlineData(Stage.Approved)]
    [InlineData(Stage.Formalized)]
    [InlineData(Stage.Lost)]
    [InlineData(Stage.Refused)]
    public async Task When_HandleAsync_IsCalled_WithExistingProposal_Then_ProposalStageIsUpdated(Stage stage)
    {
        /* arrange: create a stage update request for a proposal in negotiation */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Negotiation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(scheme => scheme.Id, proposal.Id)
            .With(scheme => scheme.Stage, stage)
            .With(scheme => scheme.QuotaGroup, "1234")
            .With(scheme => scheme.QuotaNumber, "087")
            .Create();

        var scheme = _fixture.Build<ProposalScheme>()
            .With(entity => entity.Id, proposal.Id)
            .With(entity => entity.Stage, stage)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _quotaRepository.Setup(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quota quota, InsertionBehavior behavior, CancellationToken token) => quota);

        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(proposal))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<ProposalScheme>> action) => action(token));

        var handler = new ProposalStageUpdateHandler(_repository.Object, _quotaRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the stage update request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and updated proposal */
        Assert.True(result.IsSuccess);
        Assert.Equal(stage, proposal.Stage);

        /* assert: verify the proposal was updated inside a transaction */
        _repository.Verify(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Once);
    }

    [Fact(DisplayName = "when the proposal is formalized, the quota is created in the portfolio linked to the proposal")]
    public async Task When_HandleAsync_IsCalled_WithFormalizedStage_Then_QuotaIsCreated()
    {
        /* arrange: create a formalization request carrying group and quota number */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Approved)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(scheme => scheme.Id, proposal.Id)
            .With(scheme => scheme.Stage, Stage.Formalized)
            .With(scheme => scheme.QuotaGroup, "1234")
            .With(scheme => scheme.QuotaNumber, "087")
            .Create();

        var scheme = _fixture.Build<ProposalScheme>()
            .With(entity => entity.Id, proposal.Id)
            .With(entity => entity.Stage, Stage.Formalized)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _quotaRepository.Setup(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quota quota, InsertionBehavior behavior, CancellationToken token) => quota);

        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(proposal))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<ProposalScheme>> action) => action(token));

        var handler = new ProposalStageUpdateHandler(_repository.Object, _quotaRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the formalization request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success and formalized proposal */
        Assert.True(result.IsSuccess);
        Assert.Equal(Stage.Formalized, proposal.Stage);

        /* assert: verify the quota was created linked to the proposal, awaiting contemplation */
        _quotaRepository.Verify(repository => repository.InsertAsync(
            It.Is<Quota>(quota => quota.ProposalId == proposal.Id && quota.Group == "1234" && quota.Number == "087" && quota.Status == QuotaStatus.AwaitingContemplation),
            It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Once);
        _quotaRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Quota>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "when the proposal is formalized again, the existing quota is updated instead of duplicated")]
    public async Task When_HandleAsync_IsCalled_WithFormalizedStageAndExistingQuota_Then_QuotaIsNotDuplicated()
    {
        /* arrange: create a formalization request for a proposal that already has a quota */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Approved)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<ProposalStageUpdateScheme>()
            .With(scheme => scheme.Id, proposal.Id)
            .With(scheme => scheme.Stage, Stage.Formalized)
            .With(scheme => scheme.QuotaGroup, "5678")
            .With(scheme => scheme.QuotaNumber, "042")
            .Create();

        var scheme = _fixture.Build<ProposalScheme>()
            .With(entity => entity.Id, proposal.Id)
            .With(entity => entity.Stage, Stage.Formalized)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);

        _quotaRepository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([quota]);

        _quotaRepository.Setup(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quota);

        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(proposal))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<ProposalScheme>> action) => action(token));

        var handler = new ProposalStageUpdateHandler(_repository.Object, _quotaRepository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the formalization request again */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success and the quota kept its identity with corrected group and number */
        Assert.True(result.IsSuccess);
        Assert.Equal("5678", quota.Group);
        Assert.Equal("042", quota.Number);

        /* assert: verify no second quota was inserted */
        _quotaRepository.Verify(repository => repository.InsertAsync(It.IsAny<Quota>(), It.IsAny<InsertionBehavior>(), It.IsAny<CancellationToken>()), Times.Never);
        _quotaRepository.Verify(repository => repository.UpdateAsync(quota, It.IsAny<CancellationToken>()), Times.Once);
    }
}
