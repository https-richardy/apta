namespace Apta.Application.Transport.Proposals;

public sealed record ProposalCustomerViewParameters : IDispatchable<Result<ProposalCustomerViewScheme>>
{
    [Description("the unique identifier of the proposal, for example, 'proposal_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;
}
