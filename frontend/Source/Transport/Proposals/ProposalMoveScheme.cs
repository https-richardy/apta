namespace Apta.WebUI.Transport.Proposals;

public sealed record ProposalMoveScheme
{
    public string Id { get; init; } = default!;

    public Stage Stage { get; init; }
}
