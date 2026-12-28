namespace Apta.Application.Handlers.Proposals;

public sealed class ProposalMoveHandler(IProposalRepository repository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<ProposalMoveScheme, Result<ProposalScheme>>
{
    public async Task<Result<ProposalScheme>> HandleAsync(ProposalMoveScheme parameters, CancellationToken cancellation = default)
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

        proposal.Stage = parameters.Stage;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedProposal = await repository.UpdateAsync(proposal, cancellationToken);

            return mapper.Map<ProposalScheme>(persistedProposal);
        });

        return Result<ProposalScheme>.Success(details);
    }
}
