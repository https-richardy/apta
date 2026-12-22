namespace Apta.Infrastructure.Services;

public sealed class CsvOfferParser : IOfferParser
{
    private readonly ICollection<OfferImportRow> _rows = [];
    private readonly ICollection<OfferImportRejection> _rejections = [];
    private readonly CsvConfiguration _configuration = new(cultureInfo: CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = true,
        Delimiter = ";",
        MissingFieldFound = null
    };

    public async Task<Result<OfferImportParsing>> ParseOffersAsync(Stream stream, CancellationToken cancellation = default)
    {
        using var reader = new StreamReader(stream);
        using var parser = new CsvReader(reader, _configuration);

        try
        {
            await parser.ReadAsync();

            /* consume csv header record before processing offer rows. */
            parser.ReadHeader();

            var line = 1;

            while (await parser.ReadAsync())
            {
                line++;

                var administratorCode = parser.GetField<string>(0)?.Trim() ?? string.Empty;
                var rawAsset = parser.GetField<string>(1)?.Trim() ?? string.Empty;
                var rawBids = parser.GetField<string>(2)?.Trim() ?? string.Empty;
                var rawTerm = parser.GetField<string>(3)?.Trim() ?? string.Empty;
                var description = parser.GetField<string>(11)?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(administratorCode))
                {
                    _rejections.Add(new OfferImportRejection { Line = line, Reason = "código da administradora é obrigatório." });
                    continue;
                }

                if (!Enum.TryParse<Assets>(rawAsset, ignoreCase: true, out var asset) || !Enum.IsDefined(asset))
                {
                    _rejections.Add(new OfferImportRejection { Line = line, Reason = $"tipo de bem '{rawAsset}' inválido." });
                    continue;
                }

                var bidTokens = rawBids.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var bids = Bids.None;
                var bidsValid = bidTokens.Length > 0;

                foreach (var token in bidTokens)
                {
                    if (Enum.TryParse<Bids>(token, ignoreCase: true, out var flag) && flag != Bids.None && Enum.IsDefined(flag))
                    {
                        bids |= flag;
                        continue;
                    }

                    bidsValid = false;
                }

                if (!bidsValid || bids == Bids.None)
                {
                    _rejections.Add(new OfferImportRejection { Line = line, Reason = $"regras de lance '{rawBids}' inválidas." });
                    continue;
                }

                if (!int.TryParse(rawTerm, NumberStyles.Integer, CultureInfo.InvariantCulture, out var term))
                {
                    _rejections.Add(new OfferImportRejection { Line = line, Reason = $"prazo em meses '{rawTerm}' inválido." });
                    continue;
                }

                var numerics = new[]
                {
                    parser.GetField<string>(4)?.Trim() ?? string.Empty,
                    parser.GetField<string>(5)?.Trim() ?? string.Empty,
                    parser.GetField<string>(6)?.Trim() ?? string.Empty,
                    parser.GetField<string>(7)?.Trim() ?? string.Empty,
                    parser.GetField<string>(8)?.Trim() ?? string.Empty,
                    parser.GetField<string>(9)?.Trim() ?? string.Empty,
                    parser.GetField<string>(10)?.Trim() ?? string.Empty
                };

                var amounts = new decimal[numerics.Length];
                var numericsValid = true;

                for (var index = 0; index < numerics.Length; index++)
                {
                    var normalized = numerics[index].Replace(',', '.');
                    if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
                    {
                        amounts[index] = amount;
                        continue;
                    }

                    numericsValid = false;
                }

                if (!numericsValid)
                {
                    _rejections.Add(new OfferImportRejection { Line = line, Reason = "valores numéricos inválidos." });
                    continue;
                }

                _rows.Add(new OfferImportRow
                {
                    Line = line,
                    AdministratorCode = administratorCode,
                    Offer = new Offer
                    {
                        Asset = asset,
                        Bids = bids,
                        Description = description,
                        TermInMonths = term,
                        MinimumCreditAmount = amounts[0],
                        MaximumCreditAmount = amounts[1],
                        AdministrationFeeRate = amounts[2],
                        AdvanceAdministrationFeeRate = amounts[3],
                        ReserveFundRate = amounts[4],
                        InsuranceRate = amounts[5],
                        CommissionRate = amounts[6]
                    }
                });
            }
        }
        catch (CsvHelperException)
        {
            return Result<OfferImportParsing>.Failure(OfferErrors.InvalidImportFile);
        }

        return Result<OfferImportParsing>.Success(new OfferImportParsing
        {
            Rows = [.. _rows],
            Rejections = [.. _rejections]
        });
    }
}
