namespace Apta.Tests.Unit.Handlers;

public sealed class InstallmentPaymentHandlerTests
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IInstallmentRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();

    [Fact(DisplayName = "when the installment does not exist, failure result is returned")]
    public async Task When_HandleAsync_IsCalled_WithUnknownInstallment_Then_FailureResultIsReturned()
    {
        /* arrange: create a payment request and configure an empty lookup */
        var request = _fixture.Build<InstallmentPaymentScheme>()
            .With(scheme => scheme.PaidAt, DateOnly.FromDateTime(DateTime.UtcNow))
            .Create();

        _repository.Setup(repository => repository.FilterInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new InstallmentPaymentHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the payment request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify failure result */
        Assert.False(result.IsSuccess);
        Assert.Equal(InstallmentErrors.DoesNotExist, result.Error);

        /* assert: verify no update happens */
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Installment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<InstallmentScheme>>>()), Times.Never);
    }

    [Fact(DisplayName = "when the installment exists, it is marked as paid with the payment date and a success result is returned")]
    public async Task When_HandleAsync_IsCalled_WithExistingInstallment_Then_InstallmentIsPaid()
    {
        /* arrange: create an overdue installment and a payment request for it */
        var paidAt = DateOnly.FromDateTime(DateTime.UtcNow);

        var installment = _fixture.Build<Installment>()
            .With(entity => entity.Number, 1)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, paidAt.AddDays(-1))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .With(entity => entity.IsDeleted, false)
            .Create();

        var request = _fixture.Build<InstallmentPaymentScheme>()
            .With(scheme => scheme.Id, installment.Id)
            .With(scheme => scheme.PaidAt, paidAt)
            .Create();

        var scheme = _fixture.Build<InstallmentScheme>()
            .With(entity => entity.Id, installment.Id)
            .With(entity => entity.DueDate, paidAt.AddDays(-1))
            .With(entity => entity.PaidAt, paidAt)
            .With(entity => entity.Status, InstallmentStatus.Paid)
            .Create();

        _repository.Setup(repository => repository.FilterInstallmentsAsync(It.IsAny<InstallmentFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([installment]);

        _repository.Setup(repository => repository.UpdateAsync(installment, It.IsAny<CancellationToken>()))
            .ReturnsAsync(installment);

        _mapper.Setup(mapper => mapper.Map<InstallmentScheme>(It.IsAny<Installment>()))
            .Returns(scheme);

        _unitOfWork.Setup(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<InstallmentScheme>>>()))
            .Returns((CancellationToken token, Func<CancellationToken, Task<InstallmentScheme>> action) => action(token));

        var handler = new InstallmentPaymentHandler(_repository.Object, _unitOfWork.Object, _mapper.Object);

        /* act: handle the payment request */
        var result = await handler.HandleAsync(request, TestContext.Current.CancellationToken);

        /* assert: verify success result and paid installment */
        Assert.True(result.IsSuccess);
        Assert.Equal(paidAt, installment.PaidAt);
        Assert.Equal(InstallmentStatus.Paid, installment.Status);

        /* assert: verify the installment was updated inside a transaction */
        _repository.Verify(repository => repository.UpdateAsync(installment, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unit => unit.TransactionAsync(It.IsAny<CancellationToken>(), It.IsAny<Func<CancellationToken, Task<InstallmentScheme>>>()), Times.Once);
    }
}
