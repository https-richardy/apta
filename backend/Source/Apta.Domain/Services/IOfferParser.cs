namespace Apta.Domain.Services;

public interface IOfferParser
{
    public Task<Result<OfferImportParsing>> ParseOffersAsync(
        Stream stream,
        CancellationToken cancellation = default
    );
}
