namespace Apta.WebUI.Transport.Offers;

public sealed record OfferFiltersParameters
{
    public string? Id { get; set; }
    public string? AdministratorId { get; set; }
    public Assets? Assets { get; set; }
    public Bids? Bids { get; set; }
    public decimal? CreditAmount { get; set; }
    public bool? IsActive { get; set; }
    public string? By { get; set; }
    public string? Order { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
