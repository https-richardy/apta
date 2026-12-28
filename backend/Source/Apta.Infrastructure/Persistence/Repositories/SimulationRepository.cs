namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class SimulationRepository(DatabaseContext database, ILogger<SimulationRepository> logger) :
    AggregateRepository<Simulation>(database, logger),
    ISimulationRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Simulation>> FilterSimulationsAsync(SimulationFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Simulation>()
            .AsNoTracking()
            .FilterSimulations(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountSimulationsAsync(SimulationFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Simulation>()
            .AsNoTracking()
            .FilterSimulations(filters)
            .Select(simulation => simulation.Id)
            .Distinct();

        return await pipeline.CountAsync(cancellation);
    }
}
