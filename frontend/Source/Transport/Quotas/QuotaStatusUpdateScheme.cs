namespace Apta.WebUI.Transport.Quotas;

public sealed record QuotaStatusUpdateScheme
{
    public string Id { get; init; } = default!;

    public QuotaStatus Status { get; init; }
}
