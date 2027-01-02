namespace Apta.WebUI.Services;

public sealed class QuotasService
{
    public IQuery<QuotaFiltersParameters, Pagination<QuotaScheme>> Query { get; private set; }
    public IMutation<QuotaCreationScheme, QuotaScheme> CreateMutation { get; private set; }
    public IMutation<QuotaStatusUpdateScheme, QuotaScheme> StatusUpdateMutation { get; private set; }
    public IQuery<InstallmentFiltersParameters, Pagination<InstallmentScheme>> InstallmentsQuery { get; private set; }
    public IQuery<DueInstallmentsParameters, Pagination<InstallmentScheme>> DueInstallmentsQuery { get; private set; }
    public IQuery<DueInstallmentsParameters, Pagination<InstallmentScheme>> DueInstallmentsListQuery { get; private set; }
    public IMutation<InstallmentPaymentScheme, InstallmentScheme> PaymentMutation { get; private set; }
    public IQuery<AssemblyFiltersParameters, Pagination<AssemblyScheme>> AssembliesQuery { get; private set; }
    public IMutation<AssemblyCreationScheme, AssemblyScheme> AssemblyCreationMutation { get; private set; }

    public QuotasService(IQueryClient queryClient, IQuotasClient quotasClient)
    {
        Query = queryClient.CreateQuery(new QueryOptions<QuotaFiltersParameters, Pagination<QuotaScheme>>
        {
            KeyFactory = filters => QueryKey.From("quotas", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await quotasClient.GetQuotasAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar as cotas da carteira");
                }

                return result.Data;
            }
        });

        CreateMutation = queryClient.CreateMutation(new MutationOptions<QuotaCreationScheme, QuotaScheme>
        {
            OnSettled = () => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await quotasClient.CreateQuotaAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível criar a cota");
                }

                return result.Data;
            }
        });

        StatusUpdateMutation = queryClient.CreateMutation(new MutationOptions<QuotaStatusUpdateScheme, QuotaScheme>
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
                    Items = [.. snapshot.Items.Select(quota => quota.Id == scheme.Id
                        ? quota with { Status = scheme.Status }
                        : quota)]
                };

                Query.SetData(optimistic);
            },
            Mutator = async (scheme, cancellation) =>
            {
                var result = await quotasClient.UpdateQuotaStatusAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível atualizar o status da cota");
                }

                return result.Data;
            }
        });

        InstallmentsQuery = queryClient.CreateQuery(new QueryOptions<InstallmentFiltersParameters, Pagination<InstallmentScheme>>
        {
            KeyFactory = filters => QueryKey.From("installments", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await quotasClient.GetInstallmentsAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar as parcelas da cota");
                }

                return result.Data;
            }
        });

        DueInstallmentsQuery = queryClient.CreateQuery(new QueryOptions<DueInstallmentsParameters, Pagination<InstallmentScheme>>
        {
            KeyFactory = parameters => QueryKey.From("due-installments", parameters),
            Fetcher = async (parameters, cancellation) =>
            {
                var result = await quotasClient.GetDueInstallmentsAsync(parameters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar os vencimentos da carteira");
                }

                return result.Data;
            }
        });

        DueInstallmentsListQuery = queryClient.CreateQuery(new QueryOptions<DueInstallmentsParameters, Pagination<InstallmentScheme>>
        {
            KeyFactory = parameters => QueryKey.From("due-installments-list", parameters),
            Fetcher = async (parameters, cancellation) =>
            {
                var result = await quotasClient.GetDueInstallmentsAsync(parameters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar os vencimentos da carteira");
                }

                return result.Data;
            }
        });

        PaymentMutation = queryClient.CreateMutation(new MutationOptions<InstallmentPaymentScheme, InstallmentScheme>
        {
            OnSettled = () =>
            {
                InstallmentsQuery.Refetch();
                DueInstallmentsQuery.Refetch();
                DueInstallmentsListQuery.Refetch();
            },
            Mutator = async (scheme, cancellation) =>
            {
                var result = await quotasClient.PayInstallmentAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível marcar a parcela como paga");
                }

                return result.Data;
            }
        });

        AssembliesQuery = queryClient.CreateQuery(new QueryOptions<AssemblyFiltersParameters, Pagination<AssemblyScheme>>
        {
            KeyFactory = filters => QueryKey.From("assemblies", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await quotasClient.GetAssembliesAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar as assembleias da cota");
                }

                return result.Data;
            }
        });

        AssemblyCreationMutation = queryClient.CreateMutation(new MutationOptions<AssemblyCreationScheme, AssemblyScheme>
        {
            OnSettled = () =>
            {
                AssembliesQuery.Refetch();
                Query.Refetch();
            },
            Mutator = async (scheme, cancellation) =>
            {
                var result = await quotasClient.CreateAssemblyAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível registrar a assembleia da cota");
                }

                return result.Data;
            }
        });
    }
}
