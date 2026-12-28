namespace Apta.Application.Transport.Quotas;

public sealed record QuotaStatusUpdateScheme : IDispatchable<Result<QuotaScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("the status the quota is updated to, for example, 'Contemplated' or 'CreditUsed'")]
    public QuotaStatus Status { get; init; }
}
