namespace Apta.Domain.Importing;

public sealed record OfferImportRow
{
    public string AdministratorCode { get; init; } = string.Empty;

    public Offer Offer { get; init; } = default!;
}
