namespace Apta.WebUI.Clients.Interfaces;

public interface IProposalsClient
{
    public Task<Result<ProposalScheme>> CreateProposalAsync(
        ProposalCreationScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<Pagination<ProposalScheme>>> GetProposalsAsync(
        ProposalFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<ProposalScheme>> UpdateProposalStageAsync(
        ProposalStageUpdateScheme parameters,
        CancellationToken cancellation = default
    );
}
