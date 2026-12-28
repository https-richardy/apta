namespace Apta.WebUI.Clients.Interfaces;

public interface ISimulationsClient
{
    public Task<Result<SimulationResultScheme>> SimulateAsync(
        SimulationScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<Pagination<SimulationResultScheme>>> GetSimulationsAsync(
        SimulationFiltersParameters parameters,
        CancellationToken cancellation = default
    );
}
