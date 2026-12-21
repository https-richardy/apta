namespace Apta.WebUI.Transport.Offers;

public sealed record UpdateOfferScheme
{
    [JsonIgnore]
    public string Id { get; set; } = default!;

    public string AdministratorId { get; set; } = default!;
    public string Description { get; set; } = string.Empty;

    public Assets Assets { get; set; }
    public Bids Bids { get; set; }

    public int TermInMonths { get; set; }
    public decimal MinimumCreditAmount { get; set; }
    public decimal MaximumCreditAmount { get; set; }
    public decimal AdministrationFeeRate { get; set; }
    public decimal AdvanceAdministrationFeeRate { get; set; }
    public decimal ReserveFundRate { get; set; }
    public decimal InsuranceRate { get; set; }
    public decimal CommissionRate { get; set; }
}
