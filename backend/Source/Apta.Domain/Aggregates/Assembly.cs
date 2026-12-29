namespace Apta.Domain.Aggregates;

public sealed class Assembly : Aggregate
{
    public string QuotaId { get; set; } = default!;
    public decimal? BidAmount { get; set; } = default!;

    public DateOnly Date { get; set; } = default!;
    public AssemblyResult Result { get; set; } = default!;
    public Quota Quota { get; set; } = default!;

    public Assembly SetQuotaId(string quotaId) { QuotaId = quotaId; return this; }
    public Assembly SetBidAmount(decimal? bidAmount) { BidAmount = bidAmount; return this; }

    public Assembly SetDate(DateOnly date) { Date = date; return this; }
    public Assembly SetResult(AssemblyResult result) { Result = result; return this; }
    public Assembly SetQuota(Quota quota) { Quota = quota; return this; }
}
