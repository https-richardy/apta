namespace Apta.Domain.Services;

public interface IOfferParser
{
    public Task<Result<IReadOnlyCollection<Offer>>> ParseOffersAsync(
        Stream stream,
        CancellationToken cancellation = default
    );
}
