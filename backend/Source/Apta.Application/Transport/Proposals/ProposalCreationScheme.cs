namespace Apta.Application.Transport.Proposals;

public sealed record ProposalCreationScheme : IDispatchable<Result<ProposalScheme>>
{
    [Description("the unique identifier of the customer the proposal is for, required, for example, 'customer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string CustomerId { get; init; } = default!;

    [Description("the unique identifier of the offer the proposal snapshot is taken from, for example, 'offer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string OfferId { get; init; } = default!;

    [Description("the quoted credit letter amount, within the range covered by the offer, for example, 250000.00")]
    public decimal CreditAmount { get; init; }
}
