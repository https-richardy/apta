namespace Apta.Application.Transport.Simulations;

public sealed record SimulationResultScheme
{
    [Description("the unique identifier of the recorded simulation, for example, 'simulation_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;

    [Description("the unique identifier of the customer the simulation is for, null when the customer was not identified, for example, 'customer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? CustomerId { get; init; }

    [Description("the name of the customer the simulation is for, null when the customer was not identified, for example, 'Maria Silva'")]
    public string? CustomerName { get; init; }

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Asset { get; init; }

    [Description("the desired group term in months informed in the simulation, null when not informed, for example, 80")]
    public int? TermInMonths { get; init; }

    [Description("the simulated credit letter amount, for example, 250000.00")]
    public decimal CreditAmount { get; init; }

    [Description("the maximum monthly installment informed in the simulation, null when not informed, for example, 3500.00")]
    public decimal? MaximumInstallment { get; init; }

    [Description("when the simulation was recorded, in UTC")]
    public DateTime CreatedAt { get; init; }

    [Description("when the recorded simulation expires and is cleaned up, null for simulations with an identified customer, in UTC")]
    public DateTime? ExpiresAt { get; init; }

    [Description("the eligible offers ranked by the lowest total cost for the customer, with the quoted terms snapshot")]
    public IReadOnlyCollection<SimulationOfferScheme> Offers { get; init; } = [];
}
