namespace Apta.Application.Handlers.Offers;

public sealed class OfferUpdateHandler(IOfferRepository repository, IAdministratorRepository administratorRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<UpdateOfferScheme, Result<OfferScheme>>
{
    public async Task<Result<OfferScheme>> HandleAsync(UpdateOfferScheme parameters, CancellationToken cancellation = default)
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

        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithIdentifier(parameters.AdministratorId)
            .WithIsDeleted(false)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);
        var administrator = administrators.FirstOrDefault();

        if (administrator is null)
        {
            return Result<OfferScheme>.Failure(AdministratorErrors.DoesNotExist);
        }

        mapper.Map(parameters, offer);

        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedOffer = await repository.UpdateAsync(offer, cancellationToken);

            return mapper.Map<OfferScheme>(persistedOffer);
        });

        return Result<OfferScheme>.Success(details);
    }
}
