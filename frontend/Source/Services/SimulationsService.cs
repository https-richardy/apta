namespace Apta.WebUI.Services;

public sealed class SimulationsService
{
    public IQuery<SimulationScheme, SimulationResultScheme> Query { get; private set; }
    public IQuery<SimulationFiltersParameters, Pagination<SimulationResultScheme>> HistoryQuery { get; private set; }

    public SimulationsService(IQueryClient queryClient, ISimulationsClient simulationsClient)
    {
        HistoryQuery = queryClient.CreateQuery(new QueryOptions<SimulationFiltersParameters, Pagination<SimulationResultScheme>>
        {
            KeyFactory = filters => QueryKey.From("simulations-history", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await simulationsClient.GetSimulationsAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar o histórico de simulações");
                }

                return result.Data;
            }
        });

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

                HistoryQuery.Refetch();

                return result.Data;
            }
        });
    }
}
