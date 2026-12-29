namespace Apta.Application.Handlers.Quotas;

public sealed class FilterDueInstallmentsHandler(IInstallmentRepository repository, IMapper mapper) :
    IDispatchHandler<DueInstallmentsParameters, Result<Pagination<InstallmentScheme>>>
{
    public async Task<Result<Pagination<InstallmentScheme>>> HandleAsync(DueInstallmentsParameters parameters, CancellationToken cancellation = default)
    {
        var pagination = PaginationFilters.From(parameters.Page, parameters.PageSize);
        var sort = SortFilters.From(nameof(Installment.DueDate), SortDirection.Ascending);
        var dueUntil = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(parameters.Days);

        var filters = InstallmentFilters.AsBuilder()
            .WithIsPaid(false)
            .WithDueUntil(dueUntil)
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
