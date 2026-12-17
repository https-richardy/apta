namespace Apta.Domain.Repositories;

public interface IOfferRepository : IAggregateCollection<Offer>
{
    public Task<IReadOnlyCollection<Offer>> FilterOffersAsync(
        OfferFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountOffersAsync(
        OfferFilters filters,
        CancellationToken cancellation = default
    );
}
