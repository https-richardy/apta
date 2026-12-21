namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class OfferFilteringPipeline
{
    public static IQueryable<Offer> FilterOffers(this IQueryable<Offer> query, OfferFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, offer => offer.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.AdministratorId), offer => offer.AdministratorId == filters.AdministratorId)
            .FilterWhenNotNull(filters.Assets, offer => offer.Assets)
            .FilterWhenContainsBids(filters.Bids)
            .FilterWhenNotNull(filters.CreditAmount.HasValue, offer => offer.MinimumCreditAmount <= filters.CreditAmount!.Value && offer.MaximumCreditAmount >= filters.CreditAmount!.Value)
            .FilterWhenNotNull(filters.IsActive, offer => offer.IsActive)
            .FilterWhenNotNull(filters.IsDeleted, offer => offer.IsDeleted);
    }

    public static IQueryable<Offer> FilterWhenContainsBids(this IQueryable<Offer> query, Bids? bids)
    {
        if (!bids.HasValue || bids.Value == Bids.None)
            return query;

        foreach (var bid in Enum.GetValues<Bids>())
        {
            if (bid == Bids.None || !bids.Value.HasFlag(bid))
                continue;

            var name = bid.ToString();
            query = query.Where(offer => EF.Property<string>(offer, nameof(Offer.Bids)).Contains(name));
        }

        return query;
    }
}
