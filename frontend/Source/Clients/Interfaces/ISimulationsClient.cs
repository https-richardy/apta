namespace Apta.WebUI.Clients.Interfaces;

public interface ISimulationsClient
{
    public Task<Result<SimulationResultScheme>> SimulateAsync(
        SimulationScheme parameters,
        CancellationToken cancellation = default
    );
}
