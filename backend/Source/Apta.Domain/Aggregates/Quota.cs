namespace Apta.Domain.Aggregates;

public sealed class Quota : Aggregate
{
    public string ProposalId { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string Number { get; set; } = default!;

    public Proposal Proposal { get; set; } = default!;
    public QuotaStatus Status { get; set; } = QuotaStatus.AwaitingContemplation;

    public Quota SetProposalId(string proposalId) { ProposalId = proposalId; return this; }
    public Quota SetGroup(string group) { Group = group; return this; }
    public Quota SetNumber(string number) { Number = number; return this; }

    public Quota SetProposal(Proposal proposal) { Proposal = proposal; return this; }
    public Quota SetStatus(QuotaStatus status) { Status = status; return this; }
}
