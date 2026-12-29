namespace Apta.WebUI.Transport.Quotas;

public sealed record AssemblyScheme
{
    public string Id { get; init; } = default!;
    public string QuotaId { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public string AdministratorName { get; init; } = default!;
    public string Group { get; init; } = default!;
    public string QuotaNumber { get; init; } = default!;
    public decimal? BidAmount { get; init; }

    public DateOnly Date { get; init; }
    public AssemblyResult Result { get; init; }

    public DateTime CreatedAt { get; init; } = default!;
    public DateTime UpdatedAt { get; init; } = default!;
}
