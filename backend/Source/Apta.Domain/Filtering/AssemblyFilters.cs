namespace Apta.Domain.Filtering;

public sealed class AssemblyFilters : Filters
{
    public string? QuotaId { get; set; }

    public static AssemblyFilters WithoutFilters => new();
    public static AssemblyFiltersBuilder AsBuilder() => new();
}
