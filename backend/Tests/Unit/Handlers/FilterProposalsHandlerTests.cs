namespace Apta.Tests.Unit.Handlers;

public sealed class FilterProposalsHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IProposalRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when proposals are filtered, a paginated success result with mapped items is returned")]
    public async Task When_HandleAsync_IsCalled_Then_PaginatedMappedResultIsReturned()
    {
        /* arrange: create parameters, matching proposals and configure repository and mapper */
        var parameters = _fixture.Build<ProposalFiltersParameters>()
            .With(filters => filters.Stage, Stage.Negotiation)
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        var proposals = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Negotiation)
            .CreateMany(3)
            .ToList();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposals);

        _repository.Setup(repository => repository.CountProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(3));

        _mapper.Setup(mapper => mapper.Map<ProposalScheme>(It.IsAny<Proposal>()))
            .Returns((Proposal proposal) => new ProposalScheme { Id = proposal.Id, CustomerId = proposal.CustomerId, Stage = proposal.Stage });

        var handler = new FilterProposalsHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and mapped items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data.Items.Count);

        /* assert: verify pagination metadata */
        Assert.Equal(3, result.Data.Total);
        Assert.Equal(parameters.Page, result.Data.PageNumber);

        /* assert: verify page size and mapping interactions */
        Assert.Equal(parameters.PageSize, result.Data.PageSize);
        _mapper.Verify(mapper => mapper.Map<ProposalScheme>(It.IsAny<Proposal>()), Times.Exactly(3));
    }

    [Fact(DisplayName = "when no proposals match, an empty paginated success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoMatches_Then_EmptyPaginatedResultIsReturned()
    {
        /* arrange: create parameters and configure repository to return no proposals */
        var parameters = _fixture.Build<ProposalFiltersParameters>()
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        _repository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.CountProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(System.Numerics.BigInteger.Zero);

        var handler = new FilterProposalsHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and empty items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);

        /* assert: verify total and that the mapper is never called */
        Assert.Equal(0, result.Data.Total);
        _mapper.Verify(mapper => mapper.Map<ProposalScheme>(It.IsAny<Proposal>()), Times.Never);
    }
}
