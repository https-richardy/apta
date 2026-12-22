namespace Apta.Domain.Services;

public interface IOfferParser
{
    public Task<Result<IReadOnlyCollection<Offer>>> ParseOffersAsync(
        string administratorId,
        Stream stream,
        CancellationToken cancellation = default
    );
}
