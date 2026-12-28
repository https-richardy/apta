namespace Apta.Domain.Filtering;

public sealed class SimulationFilters : Filters
{
    public string? CustomerId { get; set; }

    public Assets? Asset { get; set; }

    public bool? IsExpired { get; set; }

    public static SimulationFilters WithoutFilters => new();
    public static SimulationFiltersBuilder AsBuilder() => new();
}
