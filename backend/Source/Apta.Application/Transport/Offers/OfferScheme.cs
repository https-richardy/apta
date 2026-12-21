namespace Apta.Application.Transport.Offers;

public sealed record OfferScheme
{
    public string Id { get; init; } = default!;
    public string AdministratorId { get; init; } = default!;
    public string Description { get; init; } = string.Empty;

    public Assets Assets { get; init; }
    public Bids Bids { get; init; }

    public int TermInMonths { get; init; }

    public decimal MinimumCreditAmount { get; init; }
    public decimal MaximumCreditAmount { get; init; }
    public decimal AdministrationFeeRate { get; init; }
    public decimal AdvanceAdministrationFeeRate { get; init; }
    public decimal ReserveFundRate { get; init; }
    public decimal InsuranceRate { get; init; }
    public decimal CommissionRate { get; init; }

    public bool IsActive { get; init; }

    public DateTime CreatedAt { get; init; } = default!;
    public DateTime UpdatedAt { get; init; } = default!;
}
