namespace Apta.Application.Handlers.Simulations;

public sealed class SimulationHandler(IOfferRepository offerRepository, IAdministratorRepository administratorRepository, ICustomerRepository customerRepository, ISimulationRepository simulationRepository, IUnitOfWork unitOfWork, IMapper mapper) :
    IDispatchHandler<SimulationScheme, Result<SimulationResultScheme>>
{
    public async Task<Result<SimulationResultScheme>> HandleAsync(SimulationScheme parameters, CancellationToken cancellation = default)
    {
        var customerFilters = CustomerFilters.AsBuilder()
            .WithDocument(parameters.Document)
            .WithPhone(parameters.Phone)
            .WithPagination(PaginationFilters.From(1, 1))
            .WithIsDeleted(false)
            .Build();

        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithPagination(PaginationFilters.From(1, 100))
            .WithIsDeleted(false)
            .Build();

        var offerFilters = OfferFilters.AsBuilder()
            .WithPagination(PaginationFilters.From(1, 1000))
            .WithAsset(parameters.Asset)
            .WithCreditAmount(parameters.CreditAmount)
            .WithIsActive(true)
            .WithIsDeleted(false)
            .Build();

        var expiredFilters = SimulationFilters.AsBuilder()
            .WithIsExpired(true)
            .WithPagination(PaginationFilters.From(1, 1000))
            .WithIsDeleted(false)
            .Build();

        var customers = customerFilters.Document is null && customerFilters.Phone is null ? [] : await customerRepository.FilterCustomersAsync(customerFilters, cancellation);
        var customer = customers.FirstOrDefault();

        if (customer is null && (parameters.Document is not null || parameters.Phone is not null))
        {
            return Result<SimulationResultScheme>.Failure(SimulationErrors.CustomerDoesNotExist);
        }

        var eligibleOffers = await offerRepository.FilterOffersAsync(offerFilters, cancellation);
        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);

        var directory = administrators.ToDictionary(administrator => administrator.Id);
        var offers = eligibleOffers
            .Where(offer => !parameters.TermInMonths.HasValue || offer.TermInMonths == parameters.TermInMonths.Value)
            .Where(offer => directory.ContainsKey(offer.AdministratorId))
            .Select(offer => mapper.Map<SimulationOfferScheme>((offer, directory[offer.AdministratorId], parameters.CreditAmount)))
            .Select(offer => offer with { Installment = offer.CommonFund + offer.AdministrationFee + offer.ReserveFund + offer.Insurance })
            .Select(offer => offer with { TotalCost = offer.Installment * offer.TermInMonths })
            .Where(offer => !parameters.MaximumInstallment.HasValue || offer.Installment <= parameters.MaximumInstallment.Value)
            .OrderBy(offer => offer.TotalCost)
            .ThenBy(offer => offer.Installment)
            .ThenBy(offer => offer.OfferId, StringComparer.Ordinal)
            .ToList();

        var simulation = new Simulation
        {
            CustomerId = customer?.Id,
            CustomerName = customer?.Name,
            Asset = parameters.Asset,
            TermInMonths = parameters.TermInMonths,
            CreditAmount = parameters.CreditAmount,
            MaximumInstallment = parameters.MaximumInstallment,
            ExpiresAt = customer is null ? DateTime.UtcNow.AddDays(Simulation.AnonymousRetentionInDays) : null,
            Offers = [.. offers.Select((offer, position) =>
            {
                var snapshot = mapper.Map<SimulationOffer>(offer);
                snapshot.Position = position;

                return snapshot;
            })]
        };

        var result = await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            var expired = await simulationRepository.FilterSimulationsAsync(expiredFilters, cancellationToken);

            foreach (var expiredSimulation in expired)
            {
                await simulationRepository.DeleteAsync(expiredSimulation, DeletionBehavior.Hard, cancellationToken);
            }

            var persisted = await simulationRepository.InsertAsync(simulation, cancellation: cancellationToken);

            return mapper.Map<SimulationResultScheme>(persisted);
        });

        return Result<SimulationResultScheme>.Success(result);
    }
}
