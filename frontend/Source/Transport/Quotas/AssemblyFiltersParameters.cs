namespace Apta.WebUI.Transport.Quotas;

public sealed record AssemblyFiltersParameters
{
    public string QuotaId { get; set; } = default!;
    public string? By { get; set; }
    public string? Order { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
