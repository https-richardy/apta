namespace Apta.Application.Handlers.Quotas;

public sealed class FilterAssembliesHandler(IAssemblyRepository repository, IMapper mapper) :
    IDispatchHandler<AssemblyFiltersParameters, Result<Pagination<AssemblyScheme>>>
{
    public async Task<Result<Pagination<AssemblyScheme>>> HandleAsync(AssemblyFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By ?? nameof(Assembly.Date), Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Descending.ToString(), ignoreCase: true));

        var filters = AssemblyFilters.AsBuilder()
            .WithQuotaId(parameters.QuotaId)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var assemblies = await repository.FilterAssembliesAsync(filters, cancellation);
        var total = await repository.CountAssembliesAsync(filters, cancellation);

        var result = new Pagination<AssemblyScheme>()
            .WithItems([.. assemblies.Select(assembly => mapper.Map<AssemblyScheme>(assembly))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<AssemblyScheme>>.Success(result);
    }
}
