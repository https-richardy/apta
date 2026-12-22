namespace Apta.WebUI.Transport.Offers;

public sealed record OffersImportScheme
{
    public Stream Content { get; set; } = default!;
    public String FileName { get; set; } = default!;
}
