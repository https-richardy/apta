namespace Apta.Application.Handlers.Simulations;

public sealed class SimulationHandler(IOfferRepository offerRepository, IAdministratorRepository administratorRepository, ICustomerRepository customerRepository) :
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

        var isIdentified = !string.IsNullOrWhiteSpace(parameters.Document) || !string.IsNullOrWhiteSpace(parameters.Phone);
        var hasSearchableIdentification = isIdentified && (string.IsNullOrWhiteSpace(parameters.Document) || parameters.Document.Any(char.IsDigit));

        var customers = hasSearchableIdentification
            ? await customerRepository.FilterCustomersAsync(customerFilters, cancellation)
            : [];

        var customer = customers.FirstOrDefault();

        if (customer is null && isIdentified)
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

        var offers = await offerRepository.FilterOffersAsync(offerFilters, cancellation);

        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithPagination(PaginationFilters.From(1, 1000))
            .WithIsDeleted(false)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);
        var administratorsById = administrators.ToDictionary(administrator => administrator.Id);

        var items = (from offer in offers
                     where !parameters.TermInMonths.HasValue || offer.TermInMonths == parameters.TermInMonths.Value
                     where administratorsById.ContainsKey(offer.AdministratorId)
                     let administrator = administratorsById[offer.AdministratorId]
                     let commonFund = Math.Round(parameters.CreditAmount / offer.TermInMonths, 2, MidpointRounding.AwayFromZero)
                     let administrationFee = Math.Round(parameters.CreditAmount * offer.AdministrationFeeRate / 100 / offer.TermInMonths, 2, MidpointRounding.AwayFromZero)
                     let reserveFund = Math.Round(parameters.CreditAmount * offer.ReserveFundRate / 100 / offer.TermInMonths, 2, MidpointRounding.AwayFromZero)
                     let insurance = Math.Round(parameters.CreditAmount * offer.InsuranceRate / 100 / offer.TermInMonths, 2, MidpointRounding.AwayFromZero)
                     let installment = commonFund + administrationFee + reserveFund + insurance
                     where !parameters.MaximumInstallment.HasValue || installment <= parameters.MaximumInstallment.Value
                     select new SimulationOfferScheme
                     {
                         OfferId = offer.Id,
                         AdministratorId = offer.AdministratorId,
                         AdministratorName = administrator.Name,
                         Description = offer.Description ?? string.Empty,
                         Asset = offer.Asset,
                         Bids = offer.Bids,
                         TermInMonths = offer.TermInMonths,
                         CreditAmount = parameters.CreditAmount,
                         CommonFund = commonFund,
                         AdministrationFee = administrationFee,
                         AdvanceAdministrationFee = Math.Round(parameters.CreditAmount * offer.AdvanceAdministrationFeeRate / 100, 2, MidpointRounding.AwayFromZero),
                         ReserveFund = reserveFund,
                         Insurance = insurance,
                         Installment = installment,
                         TotalCost = installment * offer.TermInMonths,
                         Commission = Math.Round(parameters.CreditAmount * offer.CommissionRate / 100, 2, MidpointRounding.AwayFromZero)
                     })
            .OrderBy(item => item.TotalCost)
            .ThenBy(item => item.Installment)
            .ThenBy(item => item.OfferId, StringComparer.Ordinal)
            .ToList();

        var result = new SimulationResultScheme
        {
            CustomerId = customer?.Id,
            CustomerName = customer?.Name,
            Asset = parameters.Asset,
            CreditAmount = parameters.CreditAmount,
            Items = items
        };

        return Result<SimulationResultScheme>.Success(result);
    }
}
