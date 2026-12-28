namespace Apta.WebUI.Transport.Simulations;

public sealed record SimulationFiltersParameters
{
    public string? Id { get; set; }
    public string? CustomerId { get; set; }
    public Assets? Asset { get; set; }
    public string? By { get; set; }
    public string? Order { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
