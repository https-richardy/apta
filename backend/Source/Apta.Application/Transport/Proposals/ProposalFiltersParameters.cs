namespace Apta.Application.Transport.Proposals;

public sealed record ProposalFiltersParameters : IDispatchable<Result<Pagination<ProposalScheme>>>
{
    [Description("the unique identifier of the proposal, for example, 'proposal_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? Id { get; init; }

    [Description("the unique identifier of the customer, for example, 'customer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? CustomerId { get; init; }

    [Description("the unique identifier of the administrator, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? AdministratorId { get; init; }

    [Description("the stage to filter proposals by, for example, 'Negotiation'")]
    public Stage? Stage { get; init; }

    [Description("the field to sort the proposals by, for example, 'CreatedAt'")]
    public string? By { get; init; }

    [Description("the sort direction, either 'Ascending' or 'Descending'")]
    public string? Order { get; init; }

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
