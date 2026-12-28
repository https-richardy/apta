namespace Apta.Application.Handlers.Quotas;

public sealed class FilterQuotasHandler(IQuotaRepository repository, IMapper mapper) :
    IDispatchHandler<QuotaFiltersParameters, Result<Pagination<QuotaScheme>>>
{
    public async Task<Result<Pagination<QuotaScheme>>> HandleAsync(QuotaFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By, Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Descending.ToString(), ignoreCase: true));

        var filters = QuotaFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithProposalId(parameters.ProposalId)
            .WithStatus(parameters.Status)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var quotas = await repository.FilterQuotasAsync(filters, cancellation);
        var total = await repository.CountQuotasAsync(filters, cancellation);

        var result = new Pagination<QuotaScheme>()
            .WithItems([.. quotas.Select(quota => mapper.Map<QuotaScheme>(quota))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<QuotaScheme>>.Success(result);
    }
}
