namespace Apta.WebUI.Transport.Quotas;

public sealed record InstallmentScheme
{
    public string Id { get; init; } = default!;
    public string QuotaId { get; init; } = default!;
    public string CustomerName { get; init; } = default!;
    public string AdministratorName { get; init; } = default!;
    public string Group { get; init; } = default!;
    public string QuotaNumber { get; init; } = default!;

    public int Number { get; init; }

    public decimal Amount { get; init; }

    public DateOnly DueDate { get; init; }
    public DateOnly? PaidAt { get; init; }

    public InstallmentStatus Status { get; init; }

    public DateTime CreatedAt { get; init; } = default!;
    public DateTime UpdatedAt { get; init; } = default!;
}
