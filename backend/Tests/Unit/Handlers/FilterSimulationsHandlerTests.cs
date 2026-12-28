namespace Apta.Tests.Unit.Handlers;

public sealed class FilterSimulationsHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<ISimulationRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when simulations are filtered by customer, a paginated success result with the recorded simulations is returned")]
    public async Task When_HandleAsync_IsCalled_WithCustomer_Then_PaginatedMappedResultIsReturned()
    {
        /* arrange: create parameters, matching simulations and configure repository and mapper */
        var parameters = _fixture.Build<SimulationFiltersParameters>()
            .With(filters => filters.Id, (string?)null)
            .With(filters => filters.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.Asset, Assets.RealEstate)
            .With(filters => filters.By, (string?)null)
            .With(filters => filters.Order, (string?)null)
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        var simulations = _fixture.Build<Simulation>()
            .With(entity => entity.CustomerId, parameters.CustomerId)
            .With(entity => entity.Offers, [])
            .CreateMany(2)
            .ToList();

        var captured = default(SimulationFilters);

        _repository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .Callback((SimulationFilters filters, CancellationToken _) => captured = filters)
            .ReturnsAsync(simulations);

        _repository.Setup(repository => repository.CountSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(2));

        _mapper.Setup(mapper => mapper.Map<SimulationResultScheme>(It.IsAny<Simulation>()))
            .Returns((Simulation simulation) => new SimulationResultScheme { Id = simulation.Id, CustomerId = simulation.CustomerId, Asset = simulation.Asset });

        var handler = new FilterSimulationsHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and mapped items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.Items.Count);
        Assert.All(result.Data.Items, item => Assert.Equal(parameters.CustomerId, item.CustomerId));

        /* assert: verify pagination metadata */
        Assert.Equal(2, result.Data.Total);
        Assert.Equal(parameters.Page, result.Data.PageNumber);
        Assert.Equal(parameters.PageSize, result.Data.PageSize);

        /* assert: verify the history only carries simulations that did not expire, most recent first */
        Assert.NotNull(captured);
        Assert.Equal(parameters.CustomerId, captured.CustomerId);
        Assert.Equal(Assets.RealEstate, captured.Asset);
        Assert.Equal(false, captured.IsExpired);
        Assert.Equal(false, captured.IsDeleted);
        Assert.Equal(nameof(Simulation.CreatedAt), captured.Sort!.Field);
        Assert.Equal(SortDirection.Descending, captured.Sort.Direction);
    }

    [Fact(DisplayName = "when no simulations match, an empty paginated success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoMatches_Then_EmptyPaginatedResultIsReturned()
    {
        /* arrange: create parameters and configure repository to return no simulations */
        var parameters = _fixture.Build<SimulationFiltersParameters>()
            .With(filters => filters.Id, (string?)null)
            .With(filters => filters.CustomerId, (string?)null)
            .With(filters => filters.Asset, (Assets?)null)
            .With(filters => filters.By, nameof(Simulation.CreditAmount))
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        _repository.Setup(repository => repository.FilterSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.CountSimulationsAsync(It.IsAny<SimulationFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(System.Numerics.BigInteger.Zero);

        var handler = new FilterSimulationsHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and empty items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);

        /* assert: verify total and that the mapper is never called */
        Assert.Equal(0, result.Data.Total);
        _mapper.Verify(mapper => mapper.Map<SimulationResultScheme>(It.IsAny<Simulation>()), Times.Never);
    }
}
