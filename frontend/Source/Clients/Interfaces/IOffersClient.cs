namespace Apta.WebUI.Clients.Interfaces;

public interface IOffersClient
{
    public Task<Result<OfferScheme>> CreateOfferAsync(
        OfferCreationScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<OfferScheme>> UpdateOfferAsync(
        UpdateOfferScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<OfferScheme>> ActivateOfferAsync(
        OfferActivationScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result> DeleteOfferAsync(
        OfferDeletionScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<Pagination<OfferScheme>>> GetOffersAsync(
        OfferFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result> ImportOffersAsync(
        OffersImportScheme parameters,
        CancellationToken cancellation = default
    );
}
