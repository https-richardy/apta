namespace Apta.Domain.Filtering.Builders;

public sealed class AssemblyFiltersBuilder :
    FiltersBuilderBase<AssemblyFilters, AssemblyFiltersBuilder>
{
    public AssemblyFiltersBuilder WithQuotaId(string? quotaId)
    {
        if (!string.IsNullOrWhiteSpace(quotaId))
            _filters.QuotaId = quotaId.Trim();

        return this;
    }
}
