namespace Apta.Application.Transport.Quotas;

public sealed record AssemblyScheme
{
    [Description("the unique identifier of the assembly, for example, 'assembly_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;

    [Description("the unique identifier of the quota the assembly belongs to, for example, 'quota_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string QuotaId { get; init; } = default!;

    [Description("the name of the customer as quoted in the proposal, for example, 'Maria Silva'")]
    public string CustomerName { get; init; } = default!;

    [Description("the name of the administrator as quoted in the proposal, for example, 'Embracon'")]
    public string AdministratorName { get; init; } = default!;

    [Description("the group number assigned by the administrator, for example, '1234'")]
    public string Group { get; init; } = default!;

    [Description("the quota number inside the group, for example, '087'")]
    public string QuotaNumber { get; init; } = default!;

    [Description("the date the assembly was held, for example, '2027-01-10'")]
    public DateOnly Date { get; init; }

    [Description("the bid amount offered by the customer in the assembly, when a bid was offered, for example, 120000.00")]
    public decimal? BidAmount { get; init; }

    [Description("the result of the assembly for the quota, for example, 'NotContemplated', 'ContemplatedByDraw' or 'ContemplatedByBid'")]
    public AssemblyResult Result { get; init; }

    [Description("when the assembly was created")]
    public DateTime CreatedAt { get; init; } = default!;

    [Description("when the assembly was last updated")]
    public DateTime UpdatedAt { get; init; } = default!;
}
