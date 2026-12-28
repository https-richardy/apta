namespace Apta.Application.Transport.Quotas;

public sealed record QuotaCreationScheme : IDispatchable<Result<QuotaScheme>>
{
    [Description("the unique identifier of the formalized proposal the quota came from, for example, 'proposal_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string ProposalId { get; init; } = default!;

    [Description("the group number assigned by the administrator, for example, '1234'")]
    public string Group { get; init; } = default!;

    [Description("the quota number inside the group, for example, '087'")]
    public string Number { get; init; } = default!;
}
