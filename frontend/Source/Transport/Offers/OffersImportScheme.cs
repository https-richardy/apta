namespace Apta.WebUI.Transport.Offers;

public sealed record OffersImportScheme
{
    public string AdministratorId { get; set; } = default!;

    public Stream Content { get; set; } = default!;
    public String FileName { get; set; } = default!;
}
