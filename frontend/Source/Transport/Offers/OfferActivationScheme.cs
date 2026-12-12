namespace Apta.WebUI.Transport.Offers;

public sealed record OfferActivationScheme
{
    [JsonIgnore]
    public string Id { get; set; } = default!;

    public bool IsActive { get; set; }
}
