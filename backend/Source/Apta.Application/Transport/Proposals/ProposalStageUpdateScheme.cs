namespace Apta.Application.Transport.Proposals;

public sealed record ProposalStageUpdateScheme : IDispatchable<Result<ProposalScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("the stage the proposal is updated to, for example, 'Submission' or 'Approved'")]
    public Stage Stage { get; init; }

    [Description("the group number assigned by the administrator, required when formalizing, for example, '1234'")]
    public string? QuotaGroup { get; init; }

    [Description("the quota number inside the group, required when formalizing, for example, '087'")]
    public string? QuotaNumber { get; init; }
}
