namespace Apta.Tests.Unit.Handlers;

public sealed class FilterQuotasHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IQuotaRepository> _repository = new();
    private readonly Mock<IProposalRepository> _proposalRepository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when quotas are filtered, a paginated success result with mapped items is returned")]
    public async Task When_HandleAsync_IsCalled_Then_PaginatedMappedResultIsReturned()
    {
        /* arrange: create parameters, matching quotas with their proposals and configure repositories and mapper */
        var parameters = _fixture.Build<QuotaFiltersParameters>()
            .With(filters => filters.Status, QuotaStatus.AwaitingContemplation)
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        var proposals = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Formalized)
            .CreateMany(3)
            .ToList();

        var quotas = proposals.Select(proposal => _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .Create()).ToList();

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(quotas);

        _repository.Setup(repository => repository.CountQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(3));

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposals);

        _mapper.Setup(mapper => mapper.Map<QuotaScheme>(It.IsAny<(Quota, Proposal)>()))
            .Returns(((Quota Quota, Proposal Proposal) source) => new QuotaScheme { Id = source.Quota.Id, ProposalId = source.Proposal.Id, Status = source.Quota.Status });

        var handler = new FilterQuotasHandler(_repository.Object, _proposalRepository.Object, _mapper.Object);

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
        _mapper.Verify(mapper => mapper.Map<QuotaScheme>(It.IsAny<(Quota, Proposal)>()), Times.Exactly(3));
    }

    [Fact(DisplayName = "when no quotas match, an empty paginated success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoMatches_Then_EmptyPaginatedResultIsReturned()
    {
        /* arrange: create parameters and configure repositories to return no quotas */
        var parameters = _fixture.Build<QuotaFiltersParameters>()
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        _repository.Setup(repository => repository.FilterQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.CountQuotasAsync(It.IsAny<QuotaFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(System.Numerics.BigInteger.Zero);

        _proposalRepository.Setup(repository => repository.FilterProposalsAsync(It.IsAny<ProposalFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new FilterQuotasHandler(_repository.Object, _proposalRepository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and empty items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);

        /* assert: verify total and that the mapper is never called */
        Assert.Equal(0, result.Data.Total);
        _mapper.Verify(mapper => mapper.Map<QuotaScheme>(It.IsAny<(Quota, Proposal)>()), Times.Never);
    }
}
