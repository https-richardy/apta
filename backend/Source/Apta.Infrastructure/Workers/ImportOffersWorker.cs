namespace Apta.Infrastructure.Workers;

public sealed class ImportOffersWorker(IOfferRepository repository, IAdministratorRepository administratorRepository, IUnitOfWork unitOfWork, IOfferParser parser, ILogger<ImportOffersWorker> logger) :
    IQueueHandler<OffersImportScheme>
{
    public async Task HandleAsync(OffersImportScheme context, CancellationToken cancellation = default)
    {
        var result = await parser.ParseOffersAsync(context.File.Stream, cancellation);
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

        var offers = new List<Offer>();

        foreach (var group in result.Data.GroupBy(row => row.AdministratorCode))
        {
            var filters = AdministratorFilters.AsBuilder()
                .WithCode(group.Key)
                .WithIsDeleted(false)
                .Build();

            var administrators = await administratorRepository.FilterAdministratorsAsync(filters, cancellation);
            var administrator = administrators.First();

            foreach (var row in group)
            {
                row.Offer.AdministratorId = administrator.Id;
                offers.Add(row.Offer);
            }
        }

        await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            await repository.InsertManyAsync(offers, cancellation: cancellationToken);
        });

        logger.LogInformation("offer import finished, {Count} offers persisted.", offers.Count);
    }
}
