namespace Apta.WebUI.Services;

public sealed class OffersService
{
    public IQuery<OfferFiltersParameters, Pagination<OfferScheme>> Query { get; private set; }
    public IMutation<OfferCreationScheme, OfferScheme> CreateMutation { get; private set; }
    public IMutation<UpdateOfferScheme, OfferScheme> UpdateMutation { get; private set; }
    public IMutation<OfferDeletionScheme, Result> DeletionMutation { get; private set; }
    public IMutation<OfferActivationScheme, OfferScheme> ActivationMutation { get; private set; }
    public IMutation<OffersImportScheme, Result> ImportMutation { get; private set; }

    public OffersService(IQueryClient queryClient, IOffersClient offersClient, INotificationService notification)
    {
        Query = queryClient.CreateQuery(new QueryOptions<OfferFiltersParameters, Pagination<OfferScheme>>
        {
            KeyFactory = filters => QueryKey.From("offers", filters),
            Fetcher = async (filters, cancellation) =>
            {
                var result = await offersClient.GetOffersAsync(filters, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível carregar as ofertas");
                }

                return result.Data;
            }
        });

        CreateMutation = queryClient.CreateMutation(new MutationOptions<OfferCreationScheme, OfferScheme>
        {
            OnSuccess = (_, _) => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await offersClient.CreateOfferAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível criar a oferta");
                }

                return result.Data;
            }
        });

        UpdateMutation = queryClient.CreateMutation(new MutationOptions<UpdateOfferScheme, OfferScheme>
        {
            OnSuccess = (_, _) => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await offersClient.UpdateOfferAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível atualizar a oferta");
                }

                return result.Data;
            }
        });

        DeletionMutation = queryClient.CreateMutation(new MutationOptions<OfferDeletionScheme, Result>
        {
            OnSuccess = (_, _) => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await offersClient.DeleteOfferAsync(scheme, cancellation);
                if (result.IsFailure)
                {
                    throw new InvalidOperationException("não foi possível excluir a oferta");
                }

                return result;
            }
        });

        ActivationMutation = queryClient.CreateMutation(new MutationOptions<OfferActivationScheme, OfferScheme>
        {
            OnSuccess = (_, _) => Query.Refetch(),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await offersClient.ActivateOfferAsync(scheme, cancellation);
                if (result.IsFailure || result.Data is null)
                {
                    throw new InvalidOperationException("não foi possível atualizar o status da oferta");
                }

                return result.Data;
            }
        });

        ImportMutation = queryClient.CreateMutation(new MutationOptions<OffersImportScheme, Result>
        {
            OnSuccess = (_, _) => notification.ShowSuccessToastAsync("Importação iniciada", "O arquivo foi recebido e as ofertas estão sendo importadas em segundo plano."),
            Mutator = async (scheme, cancellation) =>
            {
                var result = await offersClient.ImportOffersAsync(scheme, cancellation);
                if (result.IsFailure)
                {
                    throw new InvalidOperationException("não foi possível importar as ofertas");
                }

                return result;
            }
        });
    }
}
