namespace Apta.Tests.Unit.Handlers;

public sealed class ProposalCustomerViewHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the proposal does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownProposal_Then_FailureResultIsReturned()
    {
        /* arrange: create customer view parameters and configure an empty lookup */
        var parameters = _fixture.Build<ProposalCustomerViewParameters>()
            .With(view => view.Id, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new ProposalCustomerViewHandler(_repository.Object, _mapper.Object);

        /* act: handle the customer view request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(ProposalErrors.DoesNotExist, result.Error);
    }

    [Fact(DisplayName = "when the proposal exists, the customer view is returned without commission")]
    public async Task When_HandleAsync_IsCalled_WithExistingProposal_Then_CustomerViewWithoutCommissionIsReturned()
    {
        /* arrange: create an existing proposal with commission and the expected customer view */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Commission, 10000m)
            .With(entity => entity.CommissionRate, 4m)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var parameters = _fixture.Build<ProposalCustomerViewParameters>()
            .With(view => view.Id, proposal.Id)
            .Create();

        var scheme = _fixture.Build<ProposalCustomerViewScheme>()
            .With(entity => entity.Id, proposal.Id)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([proposal]);

        _mapper.Setup(mapper => mapper.Map<ProposalCustomerViewScheme>(proposal))
            .Returns(scheme);

        var handler = new ProposalCustomerViewHandler(_repository.Object, _mapper.Object);

        /* act: handle the customer view request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success result */
        Assert.True(result.IsSuccess);
        Assert.Equal(scheme, result.Data);

        /* assert: verify commission is absent from the customer view contract */
        Assert.Null(typeof(ProposalCustomerViewScheme).GetProperty("Commission"));
        Assert.Null(typeof(ProposalCustomerViewScheme).GetProperty("CommissionRate"));
    }
}
