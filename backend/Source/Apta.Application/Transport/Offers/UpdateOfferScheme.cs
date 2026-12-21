namespace Apta.Application.Transport.Offers;

public sealed record UpdateOfferScheme : IDispatchable<Result<OfferScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("the unique identifier of the administrator that owns the offer table, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string AdministratorId { get; init; } = default!;

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Assets { get; init; }

    [Description("the bidding modalities accepted by the administrator table, combinable, for example, 'Free, Fixed, Embedded'")]
    public Bids Bids { get; init; }

    [Description("free-text description of the bidding conditions defined by the administrator for this table, empty when not informed, for example, 'free, fixed and embedded bids are accepted'")]
    public string Description { get; init; } = string.Empty;

    [Description("the group term in months, for example, 80")]
    public int TermInMonths { get; init; }

    [Description("the minimum credit letter amount covered by the offer, for example, 50000.00")]
    public decimal MinimumCreditAmount { get; init; }

    [Description("the maximum credit letter amount covered by the offer, for example, 500000.00")]
    public decimal MaximumCreditAmount { get; init; }

    [Description("the administration fee rate as a percentage over the credit letter amount, for example, 18.50")]
    public decimal AdministrationFeeRate { get; init; }

    [Description("the part of the administration fee rate charged upfront as a percentage, for example, 2.00")]
    public decimal AdvanceAdministrationFeeRate { get; init; }

    [Description("the reserve fund rate as a percentage over the credit letter amount, for example, 1.00")]
    public decimal ReserveFundRate { get; init; }

    [Description("the credit life insurance rate as a percentage over the credit letter amount, for example, 0.50")]
    public decimal InsuranceRate { get; init; }

    [Description("the commission rate paid to the office as a percentage over the credit letter amount, for example, 4.00")]
    public decimal CommissionRate { get; init; }
}
