namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class AssemblyRepository(DatabaseContext database, ILogger<AssemblyRepository> logger) :
    AggregateRepository<Assembly>(database, logger),
    IAssemblyRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Assembly>> FilterAssembliesAsync(AssemblyFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Assembly>()
            .AsNoTracking()
            .FilterAssemblies(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountAssembliesAsync(AssemblyFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Assembly>()
            .AsNoTracking()
            .FilterAssemblies(filters);

        return await pipeline.CountAsync(cancellation);
    }
}
