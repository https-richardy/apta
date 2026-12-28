namespace Apta.Application.Handlers.Quotas;

public sealed class QuotaStatusUpdateHandler(IQuotaRepository repository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<QuotaStatusUpdateScheme, Result<QuotaScheme>>
{
    public async Task<Result<QuotaScheme>> HandleAsync(QuotaStatusUpdateScheme parameters, CancellationToken cancellation = default)
    {
        var filters = QuotaFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var quotas = await repository.FilterQuotasAsync(filters, cancellation);
        var quota = quotas.FirstOrDefault();

        if (quota is null)
        {
            return Result<QuotaScheme>.Failure(QuotaErrors.DoesNotExist);
        }

        quota.Status = parameters.Status;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedQuota = await repository.UpdateAsync(quota, cancellationToken);

            return mapper.Map<QuotaScheme>(persistedQuota);
        });

        return Result<QuotaScheme>.Success(details);
    }
}
