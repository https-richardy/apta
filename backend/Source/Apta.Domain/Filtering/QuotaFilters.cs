namespace Apta.Domain.Filtering;

public sealed class QuotaFilters : Filters
{
    public string? ProposalId { get; set; }

    public QuotaStatus? Status { get; set; }

    public static QuotaFilters WithoutFilters => new();
    public static QuotaFiltersBuilder AsBuilder() => new();
}
