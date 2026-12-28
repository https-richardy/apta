namespace Apta.WebUI.Transport.Proposals;

public sealed record ProposalFiltersParameters
{
    public string? Id { get; set; }
    public string? CustomerId { get; set; }
    public string? AdministratorId { get; set; }
    public Stage? Stage { get; set; }
    public string? By { get; set; }
    public string? Order { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
