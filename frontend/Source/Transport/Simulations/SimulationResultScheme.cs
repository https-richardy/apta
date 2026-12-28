namespace Apta.WebUI.Transport.Simulations;

public sealed record SimulationResultScheme
{
    public string Id { get; init; } = default!;
    public string? CustomerId { get; init; }
    public string? CustomerName { get; init; }

    public Assets Asset { get; init; }

    public int? TermInMonths { get; init; }

    public decimal CreditAmount { get; init; }
    public decimal? MaximumInstallment { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime? ExpiresAt { get; init; }

    public IReadOnlyCollection<SimulationOfferScheme> Offers { get; init; } = [];
}
