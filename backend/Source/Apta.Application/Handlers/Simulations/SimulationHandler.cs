namespace Apta.Application.Handlers.Simulations;

public sealed class SimulationHandler(IOfferRepository offerRepository, IAdministratorRepository administratorRepository, ICustomerRepository customerRepository, IMapper mapper) :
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

        var customers = customerFilters.Document is null && customerFilters.Phone is null
            ? []
            : await customerRepository.FilterCustomersAsync(customerFilters, cancellation);

        var customer = customers.FirstOrDefault();

        if (customer is null && (parameters.Document is not null || parameters.Phone is not null))
        {
            return Result<SimulationResultScheme>.Failure(SimulationErrors.CustomerDoesNotExist);
        }

        var offerFilters = OfferFilters.AsBuilder()
            .WithAsset(parameters.Asset)
            .WithCreditAmount(parameters.CreditAmount)
            .WithIsActive(true)
            .WithPagination(PaginationFilters.From(1, 1000))
            .WithIsDeleted(false)
            .Build();

        var eligibleOffers = await offerRepository.FilterOffersAsync(offerFilters, cancellation);

        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithPagination(PaginationFilters.From(1, 1000))
            .WithIsDeleted(false)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);
        var administratorsById = administrators.ToDictionary(administrator => administrator.Id);

        var offers = eligibleOffers
            .Where(offer => !parameters.TermInMonths.HasValue || offer.TermInMonths == parameters.TermInMonths.Value)
            .Where(offer => administratorsById.ContainsKey(offer.AdministratorId))
            .Select(offer => mapper.Map<SimulationOfferScheme>((offer, administratorsById[offer.AdministratorId], parameters.CreditAmount)))
            .Select(offer => offer with { Installment = offer.CommonFund + offer.AdministrationFee + offer.ReserveFund + offer.Insurance })
            .Select(offer => offer with { TotalCost = offer.Installment * offer.TermInMonths })
            .Where(offer => !parameters.MaximumInstallment.HasValue || offer.Installment <= parameters.MaximumInstallment.Value)
            .OrderBy(offer => offer.TotalCost)
            .ThenBy(offer => offer.Installment)
            .ThenBy(offer => offer.OfferId, StringComparer.Ordinal)
            .ToList();

        var result = new SimulationResultScheme
        {
            CustomerId = customer?.Id,
            CustomerName = customer?.Name,
            Asset = parameters.Asset,
            CreditAmount = parameters.CreditAmount,
            Offers = offers
        };

        return Result<SimulationResultScheme>.Success(result);
    }
}
