namespace Apta.Application.Transport.Proposals;

public sealed record ProposalMoveScheme : IDispatchable<Result<ProposalScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("the stage the proposal moves to, for example, 'Submission' or 'Approved'")]
    public Stage Stage { get; init; }
}
