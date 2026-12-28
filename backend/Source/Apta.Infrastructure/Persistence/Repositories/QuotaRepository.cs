namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class QuotaRepository(DatabaseContext database, ILogger<QuotaRepository> logger) :
    AggregateRepository<Quota>(database, logger),
    IQuotaRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Quota>> FilterQuotasAsync(QuotaFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Quota>()
            .AsNoTracking()
            .FilterQuotas(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountQuotasAsync(QuotaFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Quota>()
            .AsNoTracking()
            .FilterQuotas(filters);

        return await pipeline.CountAsync(cancellation);
    }
}
