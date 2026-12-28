namespace Apta.WebUI.Transport.Quotas;

public sealed record QuotaScheme
{
    public string Id { get; init; } = default!;
    public string ProposalId { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public string AdministratorName { get; init; } = default!;
    public string Group { get; init; } = default!;
    public string Number { get; init; } = default!;

    public Assets Asset { get; init; }
    public QuotaStatus Status { get; init; }

    public int TermInMonths { get; init; }

    public decimal CreditAmount { get; init; }

    public DateTime CreatedAt { get; init; } = default!;
    public DateTime UpdatedAt { get; init; } = default!;
}
