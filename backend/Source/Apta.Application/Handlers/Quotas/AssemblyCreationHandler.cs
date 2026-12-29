namespace Apta.Application.Handlers.Quotas;

public sealed class AssemblyCreationHandler(IQuotaRepository quotaRepository, IAssemblyRepository repository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<AssemblyCreationScheme, Result<AssemblyScheme>>
{
    public async Task<Result<AssemblyScheme>> HandleAsync(AssemblyCreationScheme parameters, CancellationToken cancellation = default)
    {
        var quotaFilters = QuotaFilters.AsBuilder()
            .WithIdentifier(parameters.QuotaId)
            .WithIsDeleted(false)
            .Build();

        var quotas = await quotaRepository.FilterQuotasAsync(quotaFilters, cancellation);
        var quota = quotas.FirstOrDefault();

        if (quota is null)
        {
            return Result<AssemblyScheme>.Failure(QuotaErrors.DoesNotExist);
        }

        if (quota.Status != QuotaStatus.AwaitingContemplation)
        {
            return Result<AssemblyScheme>.Failure(AssemblyErrors.QuotaNotAwaitingContemplation);
        }

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var assembly = new Assembly()
                .SetQuotaId(quota.Id.Trim())
                .SetBidAmount(parameters.BidAmount)
                .SetDate(parameters.Date)
                .SetResult(parameters.Result);

            var persistedAssembly = await repository.InsertAsync(assembly, cancellation: cancellationToken);
            if (parameters.Result != AssemblyResult.NotContemplated)
            {
                quota.Status = QuotaStatus.Contemplated;

                await quotaRepository.UpdateAsync(quota, cancellationToken);
            }

            return mapper.Map<AssemblyScheme>((persistedAssembly, quota));
        });

        return Result<AssemblyScheme>.Success(details);
    }
}
