namespace Apta.Application.Handlers.Offers;

public sealed class OfferActivationHandler(IOfferRepository repository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<OfferActivationScheme, Result<OfferScheme>>
{
    public async Task<Result<OfferScheme>> HandleAsync(OfferActivationScheme parameters, CancellationToken cancellation = default)
    {
        var filters = OfferFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, cancellation);
        var offer = offers.FirstOrDefault();

        if (offer is null)
        {
            return Result<OfferScheme>.Failure(OfferErrors.DoesNotExist);
        }

        offer.IsActive = parameters.IsActive;

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedOffer = await repository.UpdateAsync(offer, cancellationToken);

            return mapper.Map<OfferScheme>(persistedOffer);
        });

        return Result<OfferScheme>.Success(details);
    }
}
