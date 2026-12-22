namespace Apta.Application.Transport.Offers;

public sealed record OffersImportScheme : IDispatchable<Result>
{
    [Description("the csv file containing the offers to be imported in batch")]
    public Blob File { get; init; } = default!;
}
