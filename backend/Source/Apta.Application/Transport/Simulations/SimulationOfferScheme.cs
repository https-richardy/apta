namespace Apta.Application.Transport.Simulations;

public sealed record SimulationOfferScheme
{
    [Description("the unique identifier of the offer the simulation offer came from, for example, 'offer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string OfferId { get; init; } = default!;

    [Description("the unique identifier of the administrator that owns the offer table, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string AdministratorId { get; init; } = default!;

    [Description("the name of the administrator that owns the offer table, for example, 'Embracon'")]
    public string AdministratorName { get; init; } = default!;

    [Description("free-text description of the bidding conditions defined by the administrator for this table, empty when not informed, for example, 'free, fixed and embedded bids are accepted'")]
    public string Description { get; init; } = string.Empty;

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Asset { get; init; }

    [Description("the bidding modalities accepted by the administrator table, combinable, for example, 'Free, Fixed, Embedded'")]
    public Bids Bids { get; init; }

    [Description("the group term in months, for example, 80")]
    public int TermInMonths { get; init; }

    [Description("the simulated credit letter amount, for example, 250000.00")]
    public decimal CreditAmount { get; init; }

    [Description("the administration fee rate over the credit letter amount, in percent, for example, 18.5")]
    public decimal AdministrationFeeRate { get; init; }

    [Description("the advance administration fee rate over the credit letter amount, in percent, for example, 2")]
    public decimal AdvanceAdministrationFeeRate { get; init; }

    [Description("the reserve fund rate over the credit letter amount, in percent, for example, 1")]
    public decimal ReserveFundRate { get; init; }

    [Description("the credit life insurance rate over the credit letter amount, in percent, for example, 0.5")]
    public decimal InsuranceRate { get; init; }

    [Description("the commission rate paid to the office over the credit letter amount, in percent, for example, 4")]
    public decimal CommissionRate { get; init; }

    [Description("the monthly common fund amount, the part of the installment that becomes the credit letter, for example, 3125.00")]
    public decimal CommonFund { get; init; }

    [Description("the monthly administration fee amount, for example, 578.13")]
    public decimal AdministrationFee { get; init; }

    [Description("the part of the administration fee charged upfront, outside the monthly installment, for example, 5000.00")]
    public decimal AdvanceAdministrationFee { get; init; }

    [Description("the monthly reserve fund amount, for example, 31.25")]
    public decimal ReserveFund { get; init; }

    [Description("the monthly credit life insurance amount, for example, 15.63")]
    public decimal Insurance { get; init; }

    [Description("the monthly installment, the sum of the common fund, administration fee, reserve fund and insurance amounts, for example, 3750.01")]
    public decimal Installment { get; init; }

    [Description("the total cost of the plan, the monthly installment multiplied by the term in months, for example, 300000.80")]
    public decimal TotalCost { get; init; }

    [Description("the commission paid to the office over the credit letter amount, for example, 10000.00")]
    public decimal Commission { get; init; }
}
