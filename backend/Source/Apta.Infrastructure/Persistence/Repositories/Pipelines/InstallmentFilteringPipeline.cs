namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class InstallmentFilteringPipeline
{
    public static IQueryable<Installment> FilterInstallments(this IQueryable<Installment> query, InstallmentFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, installment => installment.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.QuotaId), installment => installment.QuotaId == filters.QuotaId)
            .FilterWhenNotNull(filters.IsPaid.HasValue, installment => installment.PaidAt.HasValue == filters.IsPaid!.Value)
            .FilterWhenNotNull(filters.DueUntil.HasValue, installment => installment.DueDate <= filters.DueUntil!.Value)
            .FilterWhenNotNull(filters.IsDeleted, installment => installment.IsDeleted);
    }
}
