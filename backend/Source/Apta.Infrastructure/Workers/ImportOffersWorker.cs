namespace Apta.Infrastructure.Workers;

public sealed class ImportOffersWorker(IOfferRepository repository, IAdministratorRepository administratorRepository, IUnitOfWork unitOfWork, IOfferParser parser, ILogger<ImportOffersWorker> logger) :
    IQueueHandler<OffersImportScheme>
{
    public async Task HandleAsync(OffersImportScheme context, CancellationToken cancellation = default)
    {
        var filters = AdministratorFilters.AsBuilder()
            .WithIdentifier(context.AdministratorId)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(filters, cancellation);
        var administrator = administrators.FirstOrDefault();

        if (administrator is null)
        {
            logger.LogWarning("offer import aborted: administrator not found for identifier {Identifier}.", context.AdministratorId);
            return;
        }

        var result = await parser.ParseOffersAsync(administrator, context.File.Stream, cancellation);
        if (result.IsFailure || result.Data is null)
        {
            logger.LogWarning("offer import aborted while parsing the file: {Error}.", result.Error);
            return;
        }

        if (result.Data.Count == 0)
        {
            logger.LogWarning("offer import finished with no rows to persist.");
            return;
        }

        await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            await repository.InsertManyAsync(result.Data, cancellation: cancellationToken);
        });

        logger.LogInformation("offer import finished, {Count} offers persisted.", result.Data.Count);
    }
}
