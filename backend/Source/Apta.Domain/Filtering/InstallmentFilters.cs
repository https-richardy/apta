namespace Apta.Domain.Filtering;

public sealed class InstallmentFilters : Filters
{
    public string? QuotaId { get; set; }
    public bool? IsPaid { get; set; }

    public DateOnly? DueUntil { get; set; }

    public static InstallmentFilters WithoutFilters => new();
    public static InstallmentFiltersBuilder AsBuilder() => new();
}
