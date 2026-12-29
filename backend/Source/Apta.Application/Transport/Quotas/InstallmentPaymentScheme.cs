namespace Apta.Application.Transport.Quotas;

public sealed record InstallmentPaymentScheme : IDispatchable<Result<InstallmentScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("the date the installment was paid, for example, '2027-01-09'")]
    public DateOnly PaidAt { get; init; }
}
