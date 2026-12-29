namespace Apta.WebUI.Transport.Quotas;

public sealed record InstallmentPaymentScheme
{
    public string Id { get; init; } = default!;

    public DateOnly PaidAt { get; init; }
}
