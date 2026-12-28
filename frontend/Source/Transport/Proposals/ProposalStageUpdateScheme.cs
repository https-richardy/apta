namespace Apta.WebUI.Transport.Proposals;

public sealed record ProposalStageUpdateScheme
{
    public string Id { get; init; } = default!;

    public Stage Stage { get; init; }
    public string? QuotaGroup { get; set; }
    public string? QuotaNumber { get; set; }
}
