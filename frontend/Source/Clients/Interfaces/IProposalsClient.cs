namespace Apta.WebUI.Clients.Interfaces;

public interface IProposalsClient
{
    public Task<Result<Pagination<ProposalScheme>>> GetProposalsAsync(
        ProposalFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<ProposalScheme>> MoveProposalAsync(
        ProposalMoveScheme parameters,
        CancellationToken cancellation = default
    );
}
