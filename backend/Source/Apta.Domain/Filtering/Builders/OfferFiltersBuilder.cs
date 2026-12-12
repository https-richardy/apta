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

    public OfferFiltersBuilder WithAssetType(string? assetType)
    {
        if (!string.IsNullOrWhiteSpace(assetType))
            _filters.AssetType = assetType.Trim();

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
