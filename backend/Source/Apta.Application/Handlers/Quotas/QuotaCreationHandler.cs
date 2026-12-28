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
        var quota = quotas.FirstOrDefault();

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            if (quota is null)
            {
                var persistedQuota = await repository.InsertAsync(new Quota
                {
                    ProposalId = proposal.Id,
                    Group = parameters.Group.Trim(),
                    Number = parameters.Number.Trim(),
                    Status = QuotaStatus.AwaitingContemplation
                }, cancellation: cancellationToken);

                persistedQuota.Proposal = proposal;

                return mapper.Map<QuotaScheme>(persistedQuota);
            }

            quota.Group = parameters.Group.Trim();
            quota.Number = parameters.Number.Trim();

            var updatedQuota = await repository.UpdateAsync(quota, cancellationToken);

            return mapper.Map<QuotaScheme>(updatedQuota);
        });

        return Result<QuotaScheme>.Success(details);
    }
}
