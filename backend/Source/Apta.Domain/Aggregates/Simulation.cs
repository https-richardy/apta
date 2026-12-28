namespace Apta.Domain.Aggregates;

public sealed class Simulation : Aggregate
{
    public const int AnonymousRetentionInDays = 30;

    public string? CustomerId { get; set; }
    public string? CustomerName { get; set; }

    public Assets Asset { get; set; }

    public int? TermInMonths { get; set; }

    public decimal CreditAmount { get; set; }
    public decimal? MaximumInstallment { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public IReadOnlyCollection<SimulationOffer> Offers { get; set; } = [];
}
