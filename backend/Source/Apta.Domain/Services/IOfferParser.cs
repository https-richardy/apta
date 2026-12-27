namespace Apta.Domain.Services;

public interface IOfferParser
{
    public Task<Result<IReadOnlyCollection<Offer>>> ParseOffersAsync(Administrator administrator, Stream stream, CancellationToken cancellation = default);
}
