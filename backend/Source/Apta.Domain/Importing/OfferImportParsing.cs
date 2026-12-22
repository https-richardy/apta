namespace Apta.Domain.Importing;

public sealed record OfferImportParsing
{
    public IReadOnlyCollection<OfferImportRow> Rows { get; init; } = [];
    public IReadOnlyCollection<OfferImportRejection> Rejections { get; init; } = [];
}
