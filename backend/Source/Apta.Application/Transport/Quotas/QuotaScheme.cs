namespace Apta.Application.Transport.Quotas;

public sealed record QuotaScheme
{
    [Description("the unique identifier of the quota, for example, 'quota_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;

    [Description("the unique identifier of the formalized proposal the quota came from, for example, 'proposal_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string ProposalId { get; init; } = default!;

    [Description("the name of the customer as quoted in the proposal, for example, 'Maria Silva'")]
    public string CustomerName { get; init; } = default!;

    [Description("the name of the administrator as quoted in the proposal, for example, 'Embracon'")]
    public string AdministratorName { get; init; } = default!;

    [Description("the group number assigned by the administrator, for example, '1234'")]
    public string Group { get; init; } = default!;

    [Description("the quota number inside the group, for example, '087'")]
    public string Number { get; init; } = default!;

    [Description("the asset segment the consortium group is intended for, for example, 'RealEstate' or 'LightVehicle'")]
    public Assets Asset { get; init; }

    [Description("the status of the quota in its life cycle, for example, 'AwaitingContemplation'")]
    public QuotaStatus Status { get; init; }

    [Description("the group term in months as quoted in the proposal, for example, 80")]
    public int TermInMonths { get; init; }

    [Description("the quoted credit letter amount, for example, 250000.00")]
    public decimal CreditAmount { get; init; }

    [Description("when the quota was created")]
    public DateTime CreatedAt { get; init; } = default!;

    [Description("when the quota was last updated")]
    public DateTime UpdatedAt { get; init; } = default!;
}
