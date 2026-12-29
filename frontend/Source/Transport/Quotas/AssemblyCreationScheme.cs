namespace Apta.WebUI.Transport.Quotas;

public sealed record AssemblyCreationScheme
{
    public string QuotaId { get; set; } = default!;
    public decimal? BidAmount { get; set; } = default!;

    public DateOnly? Date { get; set; }
    public AssemblyResult Result { get; set; }
}
