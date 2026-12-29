namespace Apta.Application.Handlers.Quotas;

public sealed class QuotaCreationHandler(IQuotaRepository repository, IProposalRepository proposalRepository, IInstallmentRepository installmentRepository, IUnitOfWork unitOfWork, IMapper mapper) :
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

        var installmentFilters = InstallmentFilters.AsBuilder()
            .WithQuotaId(existingQuota?.Id)
            .WithPagination(PaginationFilters.From(1, 1))
            .WithIsDeleted(false)
            .Build();

        var existingInstallments = existingQuota is null
            ? []
            : await installmentRepository.FilterInstallmentsAsync(installmentFilters, cancellation);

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

                foreach (var installment in Enumerable.Range(1, proposal.TermInMonths)
                        .Select(number => new Installment()
                            .SetQuotaId(persistedQuota.Id)
                            .SetNumber(number)
                            .SetAmount(proposal.Installment)
                            .SetDueDate(parameters.FirstDueDate.AddMonths(number - 1))))
                {
                    await installmentRepository.InsertAsync(installment, cancellation: cancellationToken);
                }

                return mapper.Map<QuotaScheme>((persistedQuota, proposal));
            }

            existingQuota.Group = parameters.Group.Trim();
            existingQuota.Number = parameters.Number.Trim();

            var updatedQuota = await repository.UpdateAsync(existingQuota, cancellationToken);

            if (existingInstallments.Count == 0)
            {
                foreach (var installment in Enumerable.Range(1, proposal.TermInMonths)
                        .Select(number => new Installment()
                            .SetQuotaId(updatedQuota.Id)
                            .SetNumber(number)
                            .SetAmount(proposal.Installment)
                            .SetDueDate(parameters.FirstDueDate.AddMonths(number - 1))))
                {
                    await installmentRepository.InsertAsync(installment, cancellation: cancellationToken);
                }
            }

            return mapper.Map<QuotaScheme>(updatedQuota);
        });

        return Result<QuotaScheme>.Success(details);
    }
}
