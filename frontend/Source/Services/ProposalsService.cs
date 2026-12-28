namespace Apta.WebUI.Services;

public sealed class ProposalsService
{
    public IQuery<ProposalFiltersParameters, Pagination<ProposalScheme>> Query { get; private set; }
    public IMutation<ProposalStageUpdateScheme, ProposalScheme> StageUpdateMutation { get; private set; }

    public ProposalsService(IQueryClient queryClient, IProposalsClient proposalsClient)
    {
        Query = queryClient.CreateQuery(new QueryOptions<ProposalFiltersParameters, Pagination<ProposalScheme>>
        {
            KeyFactory = filters => QueryKey.From("proposals", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await proposalsClient.GetProposalsAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar as propostas");
                }

                return result.Data;
            }
        });

        StageUpdateMutation = queryClient.CreateMutation(new MutationOptions<ProposalStageUpdateScheme, ProposalScheme>
        {
            OnSettled = () => Query.Refetch(),
            OnMutate = scheme =>
            {
                var snapshot = Query.CurrentState.CurrentData;
                if (snapshot is null)
                {
                    return;
                }

                var optimistic = snapshot with
                {
                    Items = [.. snapshot.Items.Select(proposal => proposal.Id == scheme.Id
                        ? proposal with { Stage = scheme.Stage }
                        : proposal)]
                };

                Query.SetData(optimistic);
            },
            Mutator = async (scheme, cancellation) =>
            {
                var result = await proposalsClient.UpdateProposalStageAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível atualizar o estágio da proposta");
                }

                return result.Data;
            }
        });
    }
}
