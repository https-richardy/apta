namespace Apta.Domain.Repositories;

public interface ISimulationRepository : IAggregateCollection<Simulation>
{
    public Task<IReadOnlyCollection<Simulation>> FilterSimulationsAsync(
        SimulationFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountSimulationsAsync(
        SimulationFilters filters,
        CancellationToken cancellation = default
    );
}
