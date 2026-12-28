namespace Apta.WebUI.Services;

public sealed class ProposalsService
{
    public IQuery<ProposalFiltersParameters, Pagination<ProposalScheme>> Query { get; private set; }
    public IMutation<ProposalMoveScheme, ProposalScheme> MoveMutation { get; private set; }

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

        MoveMutation = queryClient.CreateMutation(new MutationOptions<ProposalMoveScheme, ProposalScheme>
        {
            OnSuccess = (_, _) => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await proposalsClient.MoveProposalAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível mover a proposta de estágio");
                }

                return result.Data;
            }
        });
    }
}
