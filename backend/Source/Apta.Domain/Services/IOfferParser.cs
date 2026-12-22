namespace Apta.Domain.Services;

public interface IOfferParser
{
    public Task<Result<IReadOnlyCollection<OfferImportRow>>> ParseOffersAsync(
        Stream stream,
        CancellationToken cancellation = default
    );
}
