namespace Apta.Tests.Unit.Handlers;

public sealed class FilterDueInstallmentsHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IInstallmentRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when due installments are filtered, only unpaid installments due within the window are requested")]
    public async Task When_HandleAsync_IsCalled_Then_UnpaidDueInstallmentsAreRequested()
    {
        /* arrange: create parameters and capture the filters sent to the repository */
        var parameters = _fixture.Build<DueInstallmentsParameters>()
            .With(filters => filters.Days, 7)
            .With(filters => filters.Page, 1)
            .With(filters => filters.PageSize, 100)
            .Create();

        var installment = _fixture.Build<Installment>()
            .With(entity => entity.Number, 1)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .Create();

        var captured = new List<InstallmentFilters>();

        _repository.Setup(repository => repository.FilterInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .Callback((InstallmentFilters filters, CancellationToken token) => captured.Add(filters))
            .ReturnsAsync([installment]);

        _repository.Setup(repository => repository.CountInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new System.Numerics.BigInteger(1));

        _mapper.Setup(mapper => mapper.Map<InstallmentScheme>(It.IsAny<Installment>()))
            .Returns((Installment source) => new InstallmentScheme { Id = source.Id, QuotaId = source.QuotaId, Status = source.Status });

        var handler = new FilterDueInstallmentsHandler(_repository.Object, _mapper.Object);

        /* act: handle the due installments request */
        var result = await handler.HandleAsync(parameters, TestContext.Current.CancellationToken);

        /* assert: verify success and the overdue installment mapped */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data.Items);
        Assert.Equal(InstallmentStatus.Overdue, result.Data.Items.First().Status);

        /* assert: verify the filters ask for unpaid installments due within seven days */
        var filters = Assert.Single(captured);

        Assert.Equal(false, filters.IsPaid);
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7), filters.DueUntil);
    }
}
