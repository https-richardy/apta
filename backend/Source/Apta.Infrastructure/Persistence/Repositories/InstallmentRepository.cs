namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class InstallmentRepository(DatabaseContext database, ILogger<InstallmentRepository> logger) :
    AggregateRepository<Installment>(database, logger),
    IInstallmentRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Installment>> FilterInstallmentsAsync(InstallmentFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Installment>()
            .AsNoTracking()
            .FilterInstallments(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountInstallmentsAsync(InstallmentFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Installment>()
            .AsNoTracking()
            .FilterInstallments(filters);

        return await pipeline.CountAsync(cancellation);
    }
}
