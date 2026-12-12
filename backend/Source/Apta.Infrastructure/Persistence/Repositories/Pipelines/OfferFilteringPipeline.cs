namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class OfferFilteringPipeline
{
    public static IQueryable<Offer> FilterOffers(this IQueryable<Offer> query, OfferFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, offer => offer.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.AdministratorId), offer => offer.AdministratorId == filters.AdministratorId)
            .FilterWhenNotNull(filters.AssetType, offer => offer.AssetType)
            .FilterWhenNotNull(filters.CreditAmount.HasValue, offer => offer.MinimumCreditAmount <= filters.CreditAmount!.Value && offer.MaximumCreditAmount >= filters.CreditAmount!.Value)
            .FilterWhenNotNull(filters.IsActive, offer => offer.IsActive)
            .FilterWhenNotNull(filters.IsDeleted, offer => offer.IsDeleted);
    }
}
