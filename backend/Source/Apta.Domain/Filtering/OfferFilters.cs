namespace Apta.Domain.Filtering;

public sealed class OfferFilters : Filters
{
    public string? AdministratorId { get; set; }

    public Assets? Assets { get; set; }
    public Bids? Bids { get; set; }

    public decimal? CreditAmount { get; set; }
    public bool? IsActive { get; set; }

    public static OfferFilters WithoutFilters => new();
    public static OfferFiltersBuilder AsBuilder() => new();
}
