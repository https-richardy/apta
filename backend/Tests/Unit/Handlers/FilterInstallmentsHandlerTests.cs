namespace Apta.Tests.Unit.Handlers;

public sealed class FilterInstallmentsHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IInstallmentRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when installments are filtered by quota, a paginated success result with mapped items is returned")]
    public async Task When_HandleAsync_IsCalled_Then_PaginatedMappedResultIsReturned()
    {
        /* arrange: create parameters, matching installments and configure repository and mapper */
        var parameters = _fixture.Build<InstallmentFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        var installments = _fixture.Build<Installment>()
            .With(entity => entity.QuotaId, parameters.QuotaId)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, new DateOnly(2027, 1, 10))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .CreateMany(3)
            .ToList();

        _repository.Setup(repository => repository.FilterInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(installments);

        _repository.Setup(repository => repository.CountInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(3));

        _mapper.Setup(mapper => mapper.Map<InstallmentScheme>(It.IsAny<Installment>()))
            .Returns((Installment source) => new InstallmentScheme { Id = source.Id, QuotaId = source.QuotaId, Number = source.Number });

        var handler = new FilterInstallmentsHandler(_repository.Object, _mapper.Object);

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
        _mapper.Verify(mapper => mapper.Map<InstallmentScheme>(It.IsAny<Installment>()), Times.Exactly(3));
    }

    [Fact(DisplayName = "when no installments match, an empty paginated success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithNoMatches_Then_EmptyPaginatedResultIsReturned()
    {
        /* arrange: create parameters and configure repository to return no installments */
        var parameters = _fixture.Build<InstallmentFiltersParameters>()
            .With(filters => filters.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(filters => filters.By, "Number")
            .With(filters => filters.Order, SortDirection.Ascending.ToString())
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 10)
            .Create();

        _repository.Setup(repository => repository.FilterInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _repository.Setup(repository => repository.CountInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(System.Numerics.BigInteger.Zero);

        var handler = new FilterInstallmentsHandler(_repository.Object, _mapper.Object);

        /* act: handle the filter request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and empty items */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data.Items);

        /* assert: verify total and that the mapper is never called */
        Assert.Equal(0, result.Data.Total);
        _mapper.Verify(mapper => mapper.Map<InstallmentScheme>(It.IsAny<Installment>()), Times.Never);
    }
}
