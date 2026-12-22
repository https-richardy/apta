namespace Apta.Domain.Importing;

public sealed record OfferImportRow
{
    public int Line { get; init; }
    public string AdministratorCode { get; init; } = string.Empty;

    public Offer Offer { get; init; } = default!;
}
