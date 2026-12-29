namespace Apta.Application.Handlers.Quotas;

public sealed class InstallmentPaymentHandler(IInstallmentRepository repository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<InstallmentPaymentScheme, Result<InstallmentScheme>>
{
    public async Task<Result<InstallmentScheme>> HandleAsync(InstallmentPaymentScheme parameters, CancellationToken cancellation = default)
    {
        var filters = InstallmentFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var installments = await repository.FilterInstallmentsAsync(filters, cancellation);
        var installment = installments.FirstOrDefault();

        if (installment is null)
        {
            return Result<InstallmentScheme>.Failure(InstallmentErrors.DoesNotExist);
        }

        installment.PaidAt = parameters.PaidAt;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedInstallment = await repository.UpdateAsync(installment, cancellationToken);

            return mapper.Map<InstallmentScheme>(persistedInstallment);
        });

        return Result<InstallmentScheme>.Success(details);
    }
}
