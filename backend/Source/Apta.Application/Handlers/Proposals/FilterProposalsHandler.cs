namespace Apta.Application.Handlers.Proposals;

public sealed class FilterProposalsHandler(IProposalRepository repository, IMapper mapper) :
    IDispatchHandler<ProposalFiltersParameters, Result<Pagination<ProposalScheme>>>
{
    public async Task<Result<Pagination<ProposalScheme>>> HandleAsync(ProposalFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By, Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Descending.ToString(), ignoreCase: true));

        var filters = ProposalFilters.AsBuilder()
            .WithIdentifier(parameters.Id)
            .WithCustomerId(parameters.CustomerId)
            .WithAdministratorId(parameters.AdministratorId)
            .WithStage(parameters.Stage)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var proposals = await repository.FilterProposalsAsync(filters, cancellation);
        var total = await repository.CountProposalsAsync(filters, cancellation);

        var result = new Pagination<ProposalScheme>()
            .WithItems([.. proposals.Select(proposal => mapper.Map<ProposalScheme>(proposal))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<ProposalScheme>>.Success(result);
    }
}
