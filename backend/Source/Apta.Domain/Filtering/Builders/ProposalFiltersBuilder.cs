namespace Apta.Domain.Filtering.Builders;

public sealed class ProposalFiltersBuilder :
    FiltersBuilderBase<ProposalFilters, ProposalFiltersBuilder>
{
    public ProposalFiltersBuilder WithIdentifiers(IReadOnlyCollection<string> identifiers)
    {
        if (identifiers.Count > 0)
            _filters.Identifiers = [.. identifiers.Where(identifier => !string.IsNullOrWhiteSpace(identifier)).Select(identifier => identifier.Trim())];

        return this;
    }

    public ProposalFiltersBuilder WithCustomerId(string? customerId)
    {
        if (!string.IsNullOrWhiteSpace(customerId))
            _filters.CustomerId = customerId.Trim();

        return this;
    }

    public ProposalFiltersBuilder WithAdministratorId(string? administratorId)
    {
        if (!string.IsNullOrWhiteSpace(administratorId))
            _filters.AdministratorId = administratorId.Trim();

        return this;
    }

    public ProposalFiltersBuilder WithStage(Stage? stage)
    {
        if (stage.HasValue)
            _filters.Stage = stage.Value;

        return this;
    }
}
