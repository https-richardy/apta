namespace Apta.WebUI.Transport.Quotas;

public sealed record QuotaFiltersParameters
{
    public string? Id { get; set; }
    public string? ProposalId { get; set; }
    public QuotaStatus? Status { get; set; }
    public string? By { get; set; }
    public string? Order { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
