namespace Apta.WebUI.Transport.Simulations;

public sealed record SimulationResultScheme
{
    public string? CustomerId { get; init; }
    public string? CustomerName { get; init; }

    public Assets Asset { get; init; }

    public decimal CreditAmount { get; init; }

    public IReadOnlyCollection<SimulationOfferScheme> Offers { get; init; } = [];
}
