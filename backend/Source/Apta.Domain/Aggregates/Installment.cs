namespace Apta.Domain.Aggregates;

public sealed class Installment : Aggregate
{
    public string QuotaId { get; set; } = default!;
    public int Number { get; set; } = default!;
    public decimal Amount { get; set; } = default!;

    public DateOnly DueDate { get; set; } = default!;
    public DateOnly? PaidAt { get; set; } = default!;
    public Quota Quota { get; set; } = default!;

    public InstallmentStatus Status => PaidAt.HasValue ? InstallmentStatus.Paid : DueDate < DateOnly.FromDateTime(DateTime.UtcNow)
        ? InstallmentStatus.Overdue
        : InstallmentStatus.Pending;

    public Installment SetQuotaId(string quotaId) { QuotaId = quotaId; return this; }
    public Installment SetNumber(int number) { Number = number; return this; }
    public Installment SetAmount(decimal amount) { Amount = amount; return this; }

    public Installment SetDueDate(DateOnly dueDate) { DueDate = dueDate; return this; }
    public Installment SetPaidAt(DateOnly? paidAt) { PaidAt = paidAt; return this; }
    public Installment SetQuota(Quota quota) { Quota = quota; return this; }
}
