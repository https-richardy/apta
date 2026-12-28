namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class QuotaFilteringPipeline
{
    public static IQueryable<Quota> FilterQuotas(this IQueryable<Quota> query, QuotaFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, quota => quota.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.ProposalId), quota => quota.ProposalId == filters.ProposalId)
            .FilterWhenNotNull(filters.Status, quota => quota.Status)
            .FilterWhenNotNull(filters.IsDeleted, quota => quota.IsDeleted);
    }
}
