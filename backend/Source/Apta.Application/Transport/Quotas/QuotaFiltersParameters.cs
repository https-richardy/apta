namespace Apta.Application.Transport.Quotas;

public sealed record QuotaFiltersParameters : IDispatchable<Result<Pagination<QuotaScheme>>>
{
    [Description("the unique identifier of the quota, for example, 'quota_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? Id { get; init; }

    [Description("the unique identifier of the formalized proposal the quota came from, for example, 'proposal_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? ProposalId { get; init; }

    [Description("the status to filter quotas by, for example, 'AwaitingContemplation'")]
    public QuotaStatus? Status { get; init; }

    [Description("the field to sort the quotas by, for example, 'CreatedAt'")]
    public string? By { get; init; }

    [Description("the sort direction, either 'Ascending' or 'Descending'")]
    public string? Order { get; init; }

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
