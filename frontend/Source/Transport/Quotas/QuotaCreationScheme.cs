namespace Apta.WebUI.Transport.Quotas;

public sealed record QuotaCreationScheme
{
    public string ProposalId { get; set; } = default!;
    public string Group { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public DateOnly? FirstDueDate { get; set; }
}
