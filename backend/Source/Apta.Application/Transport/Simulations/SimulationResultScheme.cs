namespace Apta.Application.Transport.Simulations;

public sealed record SimulationResultScheme
{
    [Description("the unique identifier of the customer the simulation is for, null when the customer was not identified, for example, 'customer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? CustomerId { get; init; }

    [Description("the name of the customer the simulation is for, null when the customer was not identified, for example, 'Maria Silva'")]
    public string? CustomerName { get; init; }

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Asset { get; init; }

    [Description("the simulated credit letter amount, for example, 250000.00")]
    public decimal CreditAmount { get; init; }

    [Description("the eligible offers ranked by the lowest total cost for the customer")]
    public IReadOnlyCollection<SimulationOfferScheme> Offers { get; init; } = [];
}
