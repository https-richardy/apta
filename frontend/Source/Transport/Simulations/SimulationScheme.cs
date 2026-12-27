namespace Apta.WebUI.Transport.Simulations;

public sealed record SimulationScheme
{
    public string? Document { get; set; }
    public string? Phone { get; set; }

    public Assets Asset { get; set; }

    public decimal CreditAmount { get; set; }
    public int? TermInMonths { get; set; }
    public decimal? MaximumInstallment { get; set; }
}
