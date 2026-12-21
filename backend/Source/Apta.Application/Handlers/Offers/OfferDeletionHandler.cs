namespace Apta.Application.Handlers.Offers;

public sealed class OfferDeletionHandler(IOfferRepository repository, IUnitOfWork unitOfWork) :
    IDispatchHandler<OfferDeletionScheme, Result>
{
    public async Task<Result> HandleAsync(OfferDeletionScheme parameters, CancellationToken cancellation = default)
    {
        var filters = OfferFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, cancellation);
        var offer = offers.FirstOrDefault();

        if (offer is null)
        {
            return Result.Failure(OfferErrors.DoesNotExist);
        }

        await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            await repository.DeleteAsync(offer, cancellation: cancellationToken);
        });

        return Result.Success();
    }
}
