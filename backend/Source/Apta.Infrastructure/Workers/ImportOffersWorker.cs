namespace Apta.Infrastructure.Workers;

public sealed class ImportOffersWorker(
    IOfferRepository repository,
    IAdministratorRepository administratorRepository,
    IUnitOfWork unitOfWork,
    IOfferParser parser,
    IValidator<OfferCreationScheme> validator,
    ILogger<ImportOffersWorker> logger) :
    IQueueHandler<OffersImportScheme>
{
    public async Task HandleAsync(OffersImportScheme context, CancellationToken cancellation = default)
    {
        var administratorFilters = AdministratorFilters.AsBuilder()
            .WithIdentifier(context.AdministratorId)
            .WithIsDeleted(false)
            .Build();

        var administrators = await administratorRepository.FilterAdministratorsAsync(administratorFilters, cancellation);
        var administrator = administrators.FirstOrDefault();

        if (administrator is null)
        {
            logger.LogWarning("offer import aborted because administrator {AdministratorId} does not exist.", context.AdministratorId);
            return;
        }

        var parsed = await parser.ParseOffersAsync(context.File.Stream, cancellation);
        if (parsed.IsFailure || parsed.Data is null)
        {
            logger.LogWarning("offer import aborted while parsing the file: {Error}.", parsed.Error);
            return;
        }

        var rejections = parsed.Data.Rejections.ToList();
        var accepted = new Dictionary<(Assets Asset, int TermInMonths, decimal MinimumCreditAmount, decimal MaximumCreditAmount), Offer>();

        foreach (var row in parsed.Data.Rows)
        {
            if (!string.Equals(row.AdministratorCode, administrator.Code, StringComparison.OrdinalIgnoreCase))
            {
                rejections.Add(new OfferImportRejection { Line = row.Line, Reason = $"código da administradora '{row.AdministratorCode}' não corresponde à administradora selecionada." });
                continue;
            }

            var scheme = new OfferCreationScheme
            {
                AdministratorId = administrator.Id,
                Asset = row.Offer.Asset,
                Bids = row.Offer.Bids,
                Description = row.Offer.Description,
                TermInMonths = row.Offer.TermInMonths,
                MinimumCreditAmount = row.Offer.MinimumCreditAmount,
                MaximumCreditAmount = row.Offer.MaximumCreditAmount,
                AdministrationFeeRate = row.Offer.AdministrationFeeRate,
                AdvanceAdministrationFeeRate = row.Offer.AdvanceAdministrationFeeRate,
                ReserveFundRate = row.Offer.ReserveFundRate,
                InsuranceRate = row.Offer.InsuranceRate,
                CommissionRate = row.Offer.CommissionRate
            };

            var validation = await validator.ValidateAsync(scheme, cancellation);
            if (!validation.IsValid)
            {
                rejections.Add(new OfferImportRejection { Line = row.Line, Reason = string.Join(" ", validation.Errors.Select(error => error.ErrorMessage)) });
                continue;
            }

            var key = (row.Offer.Asset, row.Offer.TermInMonths, row.Offer.MinimumCreditAmount, row.Offer.MaximumCreditAmount);
            if (!accepted.TryAdd(key, row.Offer))
            {
                rejections.Add(new OfferImportRejection { Line = row.Line, Reason = "oferta duplicada no arquivo para o mesmo tipo de bem, prazo e faixa de carta." });
            }
        }

        if (accepted.Count == 0)
        {
            logger.LogWarning("offer import for administrator {AdministratorId} finished with no valid rows to persist, {Rejected} rejected.", administrator.Id, rejections.Count);
            return;
        }

        var offerFilters = OfferFilters.AsBuilder()
            .WithAdministratorId(administrator.Id)
            .WithIsDeleted(false)
            .Build();

        var existing = await repository.FilterOffersAsync(offerFilters, cancellation);
        var existingByKey = new Dictionary<(Assets Asset, int TermInMonths, decimal MinimumCreditAmount, decimal MaximumCreditAmount), Offer>();

        foreach (var offer in existing)
        {
            existingByKey.TryAdd((offer.Asset, offer.TermInMonths, offer.MinimumCreditAmount, offer.MaximumCreditAmount), offer);
        }

        var inserts = new List<Offer>();
        var updates = new List<Offer>();

        foreach (var entry in accepted)
        {
            if (existingByKey.TryGetValue(entry.Key, out var current))
            {
                current.Bids = entry.Value.Bids;
                current.Description = entry.Value.Description;
                current.AdministrationFeeRate = entry.Value.AdministrationFeeRate;
                current.AdvanceAdministrationFeeRate = entry.Value.AdvanceAdministrationFeeRate;
                current.ReserveFundRate = entry.Value.ReserveFundRate;
                current.InsuranceRate = entry.Value.InsuranceRate;
                current.CommissionRate = entry.Value.CommissionRate;
                current.IsActive = true;

                updates.Add(current);
                continue;
            }

            entry.Value.AdministratorId = administrator.Id;
            inserts.Add(entry.Value);
        }

        var inactivations = existing
            .Where(offer => offer.IsActive && !accepted.ContainsKey((offer.Asset, offer.TermInMonths, offer.MinimumCreditAmount, offer.MaximumCreditAmount)))
            .ToList();

        foreach (var offer in inactivations)
        {
            offer.IsActive = false;
        }

        await unitOfWork.TransactionAsync(cancellation, async cancellationToken =>
        {
            if (inserts.Count > 0)
            {
                await repository.InsertManyAsync(inserts, cancellation: cancellationToken);
            }

            foreach (var offer in updates)
            {
                await repository.UpdateAsync(offer, cancellationToken);
            }

            foreach (var offer in inactivations)
            {
                await repository.UpdateAsync(offer, cancellationToken);
            }
        });

        logger.LogInformation(
            "offer import for administrator {AdministratorId} finished, {Created} created, {Updated} updated, {Inactivated} inactivated, {Rejected} rejected.",
            administrator.Id,
            inserts.Count,
            updates.Count,
            inactivations.Count,
            rejections.Count);
    }
}
