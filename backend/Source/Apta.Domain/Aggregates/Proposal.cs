namespace Apta.Domain.Aggregates;

public sealed class Proposal : Aggregate
{
    public string CustomerId { get; set; } = default!;
    public string CustomerName { get; set; } = default!;
    public string AdministratorId { get; set; } = default!;
    public string AdministratorName { get; set; } = default!;
    public string OfferId { get; set; } = default!;
    public string Description { get; set; } = string.Empty;

    public Assets Asset { get; set; }
    public Bids Bids { get; set; }
    public Stage Stage { get; set; } = Stage.Negotiation;

    public int TermInMonths { get; set; }

    public decimal CreditAmount { get; set; }
    public decimal AdministrationFeeRate { get; set; }
    public decimal AdvanceAdministrationFeeRate { get; set; }
    public decimal ReserveFundRate { get; set; }
    public decimal InsuranceRate { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal CommonFund { get; set; }
    public decimal AdministrationFee { get; set; }
    public decimal AdvanceAdministrationFee { get; set; }
    public decimal ReserveFund { get; set; }
    public decimal Insurance { get; set; }
    public decimal Installment { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Commission { get; set; }
}
