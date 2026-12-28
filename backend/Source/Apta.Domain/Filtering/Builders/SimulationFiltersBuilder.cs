namespace Apta.Domain.Filtering.Builders;

public sealed class SimulationFiltersBuilder :
    FiltersBuilderBase<SimulationFilters, SimulationFiltersBuilder>
{
    public SimulationFiltersBuilder WithCustomerId(string? customerId)
    {
        if (!string.IsNullOrWhiteSpace(customerId))
            _filters.CustomerId = customerId.Trim();

        return this;
    }

    public SimulationFiltersBuilder WithAsset(Assets? asset)
    {
        if (asset.HasValue)
            _filters.Asset = asset.Value;

        return this;
    }

    public SimulationFiltersBuilder WithIsExpired(bool? isExpired)
    {
        if (isExpired.HasValue)
            _filters.IsExpired = isExpired.Value;

        return this;
    }
}
