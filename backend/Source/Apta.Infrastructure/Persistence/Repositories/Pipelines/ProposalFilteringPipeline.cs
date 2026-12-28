namespace Apta.Infrastructure.Persistence.Repositories.Pipelines;

public static class ProposalFilteringPipeline
{
    public static IQueryable<Proposal> FilterProposals(this IQueryable<Proposal> query, ProposalFilters filters)
    {
        return filters is null ? query : query
            .FilterWhenNotNull(filters.Id, proposal => proposal.Id)
            .FilterWhenNotNull(filters.Identifiers.Count > 0, proposal => filters.Identifiers.Contains(proposal.Id))
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.CustomerId), proposal => proposal.CustomerId == filters.CustomerId)
            .FilterWhenNotNull(!string.IsNullOrWhiteSpace(filters.AdministratorId), proposal => proposal.AdministratorId == filters.AdministratorId)
            .FilterWhenNotNull(filters.Stage, proposal => proposal.Stage)
            .FilterWhenNotNull(filters.IsDeleted, proposal => proposal.IsDeleted);
    }
}
