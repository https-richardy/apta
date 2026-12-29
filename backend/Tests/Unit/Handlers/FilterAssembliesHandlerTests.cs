namespace Apta.Tests.Unit.Handlers;

public sealed class FilterAssembliesHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IAssemblyRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when assemblies are filtered by quota, a paginated success result with mapped items is returned")]
    public async Task When_HandleAsync_IsCalled_Then_PaginatedMappedResultIsReturned()
    {
        /* arrange: create parameters, matching assemblies and configure repository and mapper */
        var parameters = _fixture.Build<AssemblyFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        var assemblies = _fixture.Build<Assembly>()
            .With(entity => entity.QuotaId, parameters.QuotaId)
            .With(entity => entity.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(entity => entity.BidAmount, 75000m)
            .With(entity => entity.Result, AssemblyResult.NotContemplated)
            .CreateMany(3)
            .ToList();

        _repository.Setup(repository => repository.FilterAssembliesAsync(It.IsAny<AssemblyFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(assemblies);

        _repository.Setup(repository => repository.CountAssembliesAsync(It.IsAny<AssemblyFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(3));

        _mapper.Setup(mapper => mapper.Map<AssemblyScheme>(It.IsAny<Assembly>()))
            .Returns((Assembly source) => new AssemblyScheme { Id = source.Id, QuotaId = source.QuotaId, Date = source.Date });

        var handler = new FilterAssembliesHandler(_repository.Object, _mapper.Object);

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
        _mapper.Verify(mapper => mapper.Map<AssemblyScheme>(It.IsAny<Assembly>()), Times.Exactly(3));
    }

    [Fact(DisplayName = "when no assemblies match, an empty paginated success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoMatches_Then_EmptyPaginatedResultIsReturned()
    {
        /* arrange: create parameters and configure repository to return no assemblies */
        var parameters = _fixture.Build<AssemblyFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.By, "Date")
            .With(filters => filters.Order, SortDirection.Descending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        _repository.Setup(repository => repository.FilterAssembliesAsync(It.IsAny<AssemblyFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.CountAssembliesAsync(It.IsAny<AssemblyFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(System.Numerics.BigInteger.Zero);

        var handler = new FilterAssembliesHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and empty items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);

        /* assert: verify total and that the mapper is never called */
        Assert.Equal(0, result.Data.Total);
        _mapper.Verify(mapper => mapper.Map<AssemblyScheme>(It.IsAny<Assembly>()), Times.Never);
    }
}
