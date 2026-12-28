namespace Apta.Application.Handlers.Proposals;

public sealed class ProposalStageUpdateHandler(IProposalRepository repository, IQuotaRepository quotaRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<ProposalStageUpdateScheme, Result<ProposalScheme>>
{
    public async Task<Result<ProposalScheme>> HandleAsync(ProposalStageUpdateScheme parameters, CancellationToken cancellation = default)
    {
        var filters = ProposalFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var proposals = await repository.FilterProposalsAsync(filters, cancellation);
        var proposal = proposals.FirstOrDefault();

        if (proposal is null)
        {
            return Result<ProposalScheme>.Failure(ProposalErrors.DoesNotExist);
        }

        var quotaFilters = QuotaFilters.AsBuilder()
            .WithProposalId(proposal.Id)
            .WithIsDeleted(false)
            .Build();

        var quotas = await quotaRepository.FilterQuotasAsync(quotaFilters, cancellation);
        var quota = quotas.FirstOrDefault();

        proposal.Stage = parameters.Stage;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedProposal = await repository.UpdateAsync(proposal, cancellationToken);

            if (parameters.Stage == Stage.Formalized && quota is null)
            {
                await quotaRepository.InsertAsync(new Quota
                {
                    ProposalId = proposal.Id,
                    Group = parameters.QuotaGroup!.Trim(),
                    Number = parameters.QuotaNumber!.Trim(),
                    Status = QuotaStatus.AwaitingContemplation
                }, cancellation: cancellationToken);
            }

            if (parameters.Stage == Stage.Formalized && quota is not null)
            {
                quota.Group = parameters.QuotaGroup!.Trim();
                quota.Number = parameters.QuotaNumber!.Trim();

                await quotaRepository.UpdateAsync(quota, cancellationToken);
            }

            return mapper.Map<ProposalScheme>(persistedProposal);
        });

        return Result<ProposalScheme>.Success(details);
    }
}
