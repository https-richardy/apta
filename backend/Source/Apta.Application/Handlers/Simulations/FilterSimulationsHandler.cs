namespace Apta.Application.Handlers.Simulations;

public sealed class FilterSimulationsHandler(ISimulationRepository repository, IMapper mapper) :
    IDispatchHandler<SimulationFiltersParameters, Result<Pagination<SimulationResultScheme>>>
{
    public async Task<Result<Pagination<SimulationResultScheme>>> HandleAsync(SimulationFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By ?? nameof(Simulation.CreatedAt), Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Descending.ToString(), ignoreCase: true));

        var filters = SimulationFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithCustomerId(parameters.CustomerId)
            .WithAsset(parameters.Asset)
            .WithIsExpired(false)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var simulations = await repository.FilterSimulationsAsync(filters, cancellation);
        var total = await repository.CountSimulationsAsync(filters, cancellation);

        var result = new Pagination<SimulationResultScheme>()
            .WithItems([.. simulations.Select(simulation => mapper.Map<SimulationResultScheme>(simulation))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<SimulationResultScheme>>.Success(result);
    }
}
