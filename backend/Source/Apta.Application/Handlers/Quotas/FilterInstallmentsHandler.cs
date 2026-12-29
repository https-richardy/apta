namespace Apta.Application.Handlers.Quotas;

public sealed class FilterInstallmentsHandler(IInstallmentRepository repository, IMapper mapper) :
    IDispatchHandler<InstallmentFiltersParameters, Result<Pagination<InstallmentScheme>>>
{
    public async Task<Result<Pagination<InstallmentScheme>>> HandleAsync(InstallmentFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(parameters.By ?? nameof(Installment.Number), Enum.Parse<SortDirection>(parameters.Order ?? SortDirection.Ascending.ToString(), ignoreCase: true));

        var filters = InstallmentFilters.AsBuilder()
            .WithQuotaId(parameters.QuotaId)
            .WithPagination(pagination)
            .WithSort(sort)
            .WithIsDeleted(false)
            .Build();

        var installments = await repository.FilterInstallmentsAsync(filters, cancellation);
        var total = await repository.CountInstallmentsAsync(filters, cancellation);

        var result = new Pagination<InstallmentScheme>()
            .WithItems([.. installments.Select(installment => mapper.Map<InstallmentScheme>(installment))])
            .WithTotal((int)total)
            .WithPageNumber(parameters.Page)
            .WithPageSize(parameters.PageSize);

        return Result<Pagination<InstallmentScheme>>.Success(result);
    }
}
