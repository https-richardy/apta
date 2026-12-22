namespace Apta.Domain.Importing;

public sealed record OfferImportRejection
{
    public int Line { get; init; }
    public string Reason { get; init; } = string.Empty;
}
