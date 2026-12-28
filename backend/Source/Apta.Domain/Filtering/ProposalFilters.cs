namespace Apta.Domain.Filtering;

public sealed class ProposalFilters : Filters
{
    public IReadOnlyCollection<string> Identifiers { get; set; } = [];
    public string? CustomerId { get; set; }
    public string? AdministratorId { get; set; }

    public Stage? Stage { get; set; }

    public static ProposalFilters WithoutFilters => new();
    public static ProposalFiltersBuilder AsBuilder() => new();
}
