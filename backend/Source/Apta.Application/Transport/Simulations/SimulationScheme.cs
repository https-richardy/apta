namespace Apta.Application.Transport.Simulations;

public sealed record SimulationScheme : IDispatchable<Result<SimulationResultScheme>>
{
    [Description("the document of the customer the simulation is for, optional, for example, '12345678909'")]
    public string? Document { get; init; }

    [Description("the phone of the customer the simulation is for, optional, for example, '11987654321'")]
    public string? Phone { get; init; }

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Asset { get; init; }

    [Description("the desired credit letter amount, for example, 250000.00")]
    public decimal CreditAmount { get; init; }

    [Description("the desired group term in months, optional, only offers with this exact term are simulated, for example, 80")]
    public int? TermInMonths { get; init; }

    [Description("the maximum monthly installment the customer can afford, optional, for example, 3500.00")]
    public decimal? MaximumInstallment { get; init; }
}
