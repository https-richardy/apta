namespace Apta.Domain.Repositories;

public interface IProposalRepository : IAggregateCollection<Proposal>
{
    public Task<IReadOnlyCollection<Proposal>> FilterProposalsAsync(
        ProposalFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountProposalsAsync(
        ProposalFilters filters,
        CancellationToken cancellation = default
    );
}
