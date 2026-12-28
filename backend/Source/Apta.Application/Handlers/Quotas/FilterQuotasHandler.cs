namespace Apta.Application.Handlers.Quotas;

public sealed class FilterQuotasHandler(IQuotaRepository repository, IProposalRepository proposalRepository, IMapper mapper) :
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

        var proposalFilters = ProposalFilters.AsBuilder()
            .WithIdentifiers([.. quotas.Select(quota => quota.ProposalId)])
            .WithPagination(PaginationFilters.From(1, 100))
            .WithIsDeleted(false)
            .Build();

        var proposals = await proposalRepository.FilterProposalsAsync(proposalFilters, cancellation);
        var proposalsById = proposals.ToDictionary(proposal => proposal.Id);

        var result = new Pagination<QuotaScheme>()
            .WithItems([.. quotas
                .Where(quota => proposalsById.ContainsKey(quota.ProposalId))
                .Select(quota => mapper.Map<QuotaScheme>((quota, proposalsById[quota.ProposalId])))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<QuotaScheme>>.Success(result);
    }
}
