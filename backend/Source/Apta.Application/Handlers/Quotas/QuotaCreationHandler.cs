namespace Apta.Application.Handlers.Quotas;

public sealed class QuotaCreationHandler(IQuotaRepository repository, IProposalRepository proposalRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<QuotaCreationScheme, Result<QuotaScheme>>
{
    public async Task<Result<QuotaScheme>> HandleAsync(QuotaCreationScheme parameters, CancellationToken cancellation = default)
    {
        var proposalFilters = ProposalFilters.AsBuilder()
            .WithIdentifier(parameters.ProposalId)
            .WithIsDeleted(false)
            .Build();

        var proposals = await proposalRepository.FilterProposalsAsync(proposalFilters, cancellation);
        var proposal = proposals.FirstOrDefault();

        if (proposal is null)
        {
            return Result<QuotaScheme>.Failure(ProposalErrors.DoesNotExist);
        }

        var quotaFilters = QuotaFilters.AsBuilder()
            .WithProposalId(proposal.Id)
            .WithIsDeleted(false)
            .Build();

        var quotas = await repository.FilterQuotasAsync(quotaFilters, cancellation);
        var existingQuota = quotas.FirstOrDefault();

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            if (existingQuota is null)
            {
                var quota = new Quota()
                    .SetStatus(QuotaStatus.AwaitingContemplation)
                    .SetProposalId(proposal.Id.Trim())
                    .SetNumber(parameters.Number.Trim())
                    .SetGroup(parameters.Group.Trim());

                var persistedQuota = await repository.InsertAsync(quota, cancellation: cancellationToken);

                return mapper.Map<QuotaScheme>((persistedQuota, proposal));
            }

            existingQuota.Group = parameters.Group.Trim();
            existingQuota.Number = parameters.Number.Trim();

            var updatedQuota = await repository.UpdateAsync(existingQuota, cancellationToken);

            return mapper.Map<QuotaScheme>(updatedQuota);
        });

        return Result<QuotaScheme>.Success(details);
    }
}
