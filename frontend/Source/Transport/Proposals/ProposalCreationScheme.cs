namespace Apta.WebUI.Transport.Proposals;

public sealed record ProposalCreationScheme
{
    public string CustomerId { get; set; } = string.Empty;
    public string OfferId { get; set; } = string.Empty;

    public decimal CreditAmount { get; set; }
}
