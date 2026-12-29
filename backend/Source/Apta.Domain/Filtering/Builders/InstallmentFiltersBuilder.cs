namespace Apta.Domain.Filtering.Builders;

public sealed class InstallmentFiltersBuilder :
    FiltersBuilderBase<InstallmentFilters, InstallmentFiltersBuilder>
{
    public InstallmentFiltersBuilder WithQuotaId(string? quotaId)
    {
        if (!string.IsNullOrWhiteSpace(quotaId))
            _filters.QuotaId = quotaId.Trim();

        return this;
    }

    public InstallmentFiltersBuilder WithIsPaid(bool? isPaid)
    {
        if (isPaid.HasValue)
            _filters.IsPaid = isPaid.Value;

        return this;
    }

    public InstallmentFiltersBuilder WithDueUntil(DateOnly? dueUntil)
    {
        if (dueUntil.HasValue)
            _filters.DueUntil = dueUntil.Value;

        return this;
    }
}
