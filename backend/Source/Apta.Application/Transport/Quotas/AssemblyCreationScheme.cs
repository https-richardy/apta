namespace Apta.Application.Transport.Quotas;

public sealed record AssemblyCreationScheme : IDispatchable<Result<AssemblyScheme>>
{
    [JsonIgnore]
    public string QuotaId { get; init; } = default!;

    [Description("the bid amount offered by the customer in the assembly, when a bid was offered, for example, 120000.00")]
    public decimal? BidAmount { get; init; }

    [Description("the date the assembly was held, for example, '2027-01-10'")]
    public DateOnly Date { get; init; }

    [Description("the result of the assembly for the quota, for example, 'NotContemplated', 'ContemplatedByDraw' or 'ContemplatedByBid'")]
    public AssemblyResult Result { get; init; }
}
