namespace Apta.Domain.Aggregates;

public sealed class Quota : Aggregate
{
    public string ProposalId { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string Number { get; set; } = default!;
    public QuotaStatus Status { get; set; } = QuotaStatus.AwaitingContemplation;

    public Proposal Proposal { get; set; } = default!;
}
