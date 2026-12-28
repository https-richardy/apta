namespace Apta.Tests.Unit.Handlers;

public sealed class ProposalStageUpdateHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalRepository> _repository = new();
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

        var handler = new ProposalStageUpdateHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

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
            .Create();

        var scheme = _fixture.Build<ProposalScheme>()
            .With(entity => entity.Id, proposal.Id)
            .With(entity => entity.Stage, stage)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _repository.Setup(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);


        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(proposal))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<ProposalScheme>> action) => action(token));

        var handler = new ProposalStageUpdateHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the stage update request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and updated proposal */
        Assert.True(result.IsSuccess);
        Assert.Equal(stage, proposal.Stage);

        /* assert: verify the proposal was updated inside a transaction */
        _repository.Verify(repository => repository.UpdateAsync(proposal, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<ProposalScheme>>>()), Times.Once);
    }

}
