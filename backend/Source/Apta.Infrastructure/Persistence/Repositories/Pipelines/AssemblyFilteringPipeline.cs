namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class AssemblyFilteringPipeline
{
    public static IQueryable<Assembly> FilterAssemblies(this IQueryable<Assembly> query, AssemblyFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, assembly => assembly.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.QuotaId), assembly => assembly.QuotaId == filters.QuotaId)
            .FilterWhenNotNull(filters.IsDeleted, assembly => assembly.IsDeleted);
    }
}
