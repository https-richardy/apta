namespace Apta.WebUI.Transport.Proposals;

public sealed record ProposalScheme
{
    public string Id { get; init; } = default!;
    public string CustomerId { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public string AdministratorId { get; init; } = default!;
    public string AdministratorName { get; init; } = default!;
    public string OfferId { get; init; } = default!;
    public string Description { get; init; } = string.Empty;

    public Assets Asset { get; init; }
    public Bids Bids { get; init; }
    public Stage Stage { get; init; }

    public int TermInMonths { get; init; }

    public decimal CreditAmount { get; init; }
    public decimal AdministrationFeeRate { get; init; }
    public decimal AdvanceAdministrationFeeRate { get; init; }
    public decimal ReserveFundRate { get; init; }
    public decimal InsuranceRate { get; init; }
    public decimal CommissionRate { get; init; }
    public decimal CommonFund { get; init; }
    public decimal AdministrationFee { get; init; }
    public decimal AdvanceAdministrationFee { get; init; }
    public decimal ReserveFund { get; init; }
    public decimal Insurance { get; init; }
    public decimal Installment { get; init; }
    public decimal TotalCost { get; init; }
    public decimal Commission { get; init; }

    public DateTime CreatedAt { get; init; } = default!;
    public DateTime UpdatedAt { get; init; } = default!;
}
