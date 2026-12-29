namespace Apta.Application.Transport.Quotas;

public sealed record InstallmentScheme
{
    [Description("the unique identifier of the installment, for example, 'installment_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;

    [Description("the unique identifier of the quota the installment belongs to, for example, 'quota_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string QuotaId { get; init; } = default!;

    [Description("the name of the customer as quoted in the proposal, for example, 'Maria Silva'")]
    public string CustomerName { get; init; } = default!;

    [Description("the name of the administrator as quoted in the proposal, for example, 'Embracon'")]
    public string AdministratorName { get; init; } = default!;

    [Description("the group number assigned by the administrator, for example, '1234'")]
    public string Group { get; init; } = default!;

    [Description("the quota number inside the group, for example, '087'")]
    public string QuotaNumber { get; init; } = default!;

    [Description("the installment number inside the quota schedule, for example, 1")]
    public int Number { get; init; }

    [Description("the installment amount as quoted in the proposal, for example, 2373.00")]
    public decimal Amount { get; init; }

    [Description("the installment due date, for example, '2027-01-10'")]
    public DateOnly DueDate { get; init; }

    [Description("the date the installment was paid, when it was paid, for example, '2027-01-09'")]
    public DateOnly? PaidAt { get; init; }

    [Description("the status of the installment, derived from the due date and the payment, for example, 'Pending', 'Paid' or 'Overdue'")]
    public InstallmentStatus Status { get; init; }

    [Description("when the installment was created")]
    public DateTime CreatedAt { get; init; } = default!;

    [Description("when the installment was last updated")]
    public DateTime UpdatedAt { get; init; } = default!;
}
