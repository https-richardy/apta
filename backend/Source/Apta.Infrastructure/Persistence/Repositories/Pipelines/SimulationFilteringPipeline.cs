namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class SimulationFilteringPipeline
{
    public static IQueryable<Simulation> FilterSimulations(this IQueryable<Simulation> query, SimulationFilters filters)
    {
        var now = DateTime.UtcNow;

        return filters is null ? query : query
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.Id), simulation => simulation.Id == filters.Id)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.CustomerId), simulation => simulation.CustomerId == filters.CustomerId)
            .FilterWhenNotNull(filters.Asset, simulation => simulation.Asset)
            .FilterWhenNotNull(filters.IsExpired == true, simulation => simulation.ExpiresAt != null && simulation.ExpiresAt <= now)
            .FilterWhenNotNull(filters.IsExpired == false, simulation => simulation.ExpiresAt == null || simulation.ExpiresAt > now)
            .FilterWhenNotNull(filters.IsDeleted, simulation => simulation.IsDeleted);
    }
}
