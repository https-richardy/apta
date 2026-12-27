namespace Apta.WebUI.Services;

public sealed class SimulationsService
{
    public IQuery<SimulationScheme, SimulationResultScheme> Query { get; private set; }

    public SimulationsService(IQueryClient queryClient, ISimulationsClient simulationsClient)
    {
        Query = queryClient.CreateQuery(new QueryOptions<SimulationScheme, SimulationResultScheme>
        {
            KeyFactory = simulation => QueryKey.From("simulations", simulation),
            Fetcher = async (simulation, cancellation) =>
            {
                var result = await simulationsClient.SimulateAsync(simulation, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível realizar a simulação");
                }

                return result.Data;
            }
        });
    }
}
