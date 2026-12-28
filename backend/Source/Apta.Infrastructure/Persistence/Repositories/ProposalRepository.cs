namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class ProposalRepository(DatabaseContext database, ILogger<ProposalRepository> logger) :
    AggregateRepository<Proposal>(database, logger),
    IProposalRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Proposal>> FilterProposalsAsync(ProposalFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Proposal>()
            .AsNoTracking()
            .FilterProposals(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountProposalsAsync(ProposalFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Proposal>()
            .AsNoTracking()
            .FilterProposals(filters);

        return await pipeline.CountAsync(cancellation);
    }
}
