namespace Apta.Application.Handlers.Offers;

public sealed class FilterOffersHandler(IOfferRepository repository, IMapper mapper) :
    IDispatchHandler<OfferFiltersParameters, Result<Pagination<OfferScheme>>>
{
    public async Task<Result<Pagination<OfferScheme>>> HandleAsync(OfferFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By, Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Descending.ToString(), ignoreCase: true));

        var filters = OfferFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithAdministratorId(parameters.AdministratorId)
            .WithAssets(parameters.Assets)
            .WithBids(parameters.Bids)
            .WithCreditAmount(parameters.CreditAmount)
            .WithIsActive(parameters.IsActive)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var offers = await repository.FilterOffersAsync(filters, cancellation);
        var total = await repository.CountOffersAsync(filters, cancellation);

        var result = new Pagination<OfferScheme>()
            .WithItems([.. offers.Select(offer => mapper.Map<OfferScheme>(offer))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<OfferScheme>>.Success(result);
    }
}
