namespace Apta.Infrastructure.Persistence.Repositories;

public sealed class OfferRepository(DatabaseContext database, ILogger<OfferRepository> logger) :
    AggregateRepository<Offer>(database, logger),
    IOfferRepository
{
    private readonly DbContext _database = database;

    public async Task<IReadOnlyCollection<Offer>> FilterOffersAsync(OfferFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Offer>()
            .AsNoTracking()
            .FilterOffers(filters)
            .Sort(filters.Sort)
            .Paginate(filters.Pagination);

        return await pipeline.ToListAsync(cancellation);
    }

    public async Task<System.Numerics.BigInteger> CountOffersAsync(OfferFilters filters, CancellationToken cancellation = default)
    {
        var pipeline = _database.Set<Offer>()
            .AsNoTracking()
            .FilterOffers(filters);

        return await pipeline.CountAsync(cancellation);
    }
}
