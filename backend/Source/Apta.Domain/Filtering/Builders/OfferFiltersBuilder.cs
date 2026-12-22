namespace Apta.Domain.Filtering.Builders;

public sealed class OfferFiltersBuilder :
    FiltersBuilderBase<OfferFilters, OfferFiltersBuilder>
{
    public OfferFiltersBuilder WithAdministratorId(string? administratorId)
    {
        if (!string.IsNullOrWhiteSpace(administratorId))
            _filters.AdministratorId = administratorId.Trim();

        return this;
    }

    public OfferFiltersBuilder WithAsset(Assets? asset)
    {
        if (asset.HasValue)
            _filters.Asset = asset.Value;

        return this;
    }

    public OfferFiltersBuilder WithBids(Bids? bids)
    {
        if (bids.HasValue && bids.Value != Bids.None)
            _filters.Bids = bids.Value;

        return this;
    }

    public OfferFiltersBuilder WithCreditAmount(decimal? creditAmount)
    {
        if (creditAmount.HasValue)
            _filters.CreditAmount = creditAmount.Value;

        return this;
    }

    public OfferFiltersBuilder WithIsActive(bool? isActive)
    {
        if (isActive.HasValue)
            _filters.IsActive = isActive.Value;

        return this;
    }
}
