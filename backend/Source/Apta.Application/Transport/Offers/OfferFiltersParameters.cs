namespace Apta.Application.Transport.Offers;

public sealed record OfferFiltersParameters : IDispatchable<Result<Pagination<OfferScheme>>>
{
    [Description("the unique identifier of the offer, for example, 'offer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? Id { get; init; }

    [Description("the unique identifier of the administrator, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? AdministratorId { get; init; }

    [Description("the asset segment to filter offers by, for example, 'RealEstate'")]
    public Assets? Assets { get; init; }

    [Description("the bidding modality offers must accept, for example, 'Embedded'")]
    public Bids? Bids { get; init; }

    [Description("the desired credit letter amount, matched against the offer credit range, for example, 250000.00")]
    public decimal? CreditAmount { get; init; }

    [Description("whether to return only active or only inactive offers, for example, true")]
    public bool? IsActive { get; init; }

    [Description("the field to sort the offers by, for example, 'CreatedAt' or 'AdministrationFeeRate'")]
    public string? By { get; init; }

    [Description("the sort direction, either 'Ascending' or 'Descending'")]
    public string? Order { get; init; }

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
