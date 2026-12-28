namespace Apta.Domain.Filtering.Builders;

public sealed class QuotaFiltersBuilder :
    FiltersBuilderBase<QuotaFilters, QuotaFiltersBuilder>
{
    public QuotaFiltersBuilder WithProposalId(string? proposalId)
    {
        if (!string.IsNullOrWhiteSpace(proposalId))
            _filters.ProposalId = proposalId.Trim();

        return this;
    }

    public QuotaFiltersBuilder WithStatus(QuotaStatus? status)
    {
        if (status.HasValue)
            _filters.Status = status.Value;

        return this;
    }
}
