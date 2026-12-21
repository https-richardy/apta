namespace Apta.Application.Handlers.Offers;

public sealed class OfferCreationHandler(IOfferRepository repository, IAdministratorRepository administratorRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<OfferCreationScheme, Result<OfferScheme>>
{
    public async Task<Result<OfferScheme>> HandleAsync(OfferCreationScheme parameters, CancellationToken cancellation = default)
    {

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

        var offer = mapper.Map<Offer>(parameters);
        var details = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var persistedOffer = await repository.InsertAsync(offer, cancellation: cancellationToken);

            return mapper.Map<OfferScheme>(persistedOffer);
        });

        return Result<OfferScheme>.Success(details);
    }
}
