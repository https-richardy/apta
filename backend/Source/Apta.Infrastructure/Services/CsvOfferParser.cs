namespace Apta.Infrastructure.Services;

public sealed class CsvOfferParser : IOfferParser
{
    private readonly ICollection<Offer> _offers = [];
    private readonly CsvConfiguration _configuration = new(cultureInfo: CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = true,
        Delimiter = ";"
    };

    public async Task<Result<IReadOnlyCollection<Offer>>> ParseOffersAsync(Administrator administrator, Stream stream, CancellationToken cancellation = default)
    {
        using var reader = new StreamReader(stream);
        using var parser = new CsvReader(reader, _configuration);

        await parser.ReadAsync();

        /* consume csv header record before processing offer rows. */
        parser.ReadHeader();

        while (await parser.ReadAsync())
        {
            _offers.Add(new Offer
            {
                AdministratorId = administrator.Id,
                Description = parser.GetField<string>(10) ?? string.Empty,
                TermInMonths = int.Parse(parser.GetField<string>(2)!, CultureInfo.InvariantCulture),

                Asset = Enum.Parse<Assets>(parser.GetField<string>(0)!, ignoreCase: true),
                Bids = parser.GetField<string>(1)!
                    .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Aggregate(Bids.None, (bids, token) => bids | Enum.Parse<Bids>(token, ignoreCase: true)),

                MinimumCreditAmount = decimal.Parse(parser.GetField<string>(3)!.Replace(',', '.'), CultureInfo.InvariantCulture),
                MaximumCreditAmount = decimal.Parse(parser.GetField<string>(4)!.Replace(',', '.'), CultureInfo.InvariantCulture),

                AdministrationFeeRate = decimal.Parse(parser.GetField<string>(5)!.Replace(',', '.'), CultureInfo.InvariantCulture),
                AdvanceAdministrationFeeRate = decimal.Parse(parser.GetField<string>(6)!.Replace(',', '.'), CultureInfo.InvariantCulture),

                ReserveFundRate = decimal.Parse(parser.GetField<string>(7)!.Replace(',', '.'), CultureInfo.InvariantCulture),
                InsuranceRate = decimal.Parse(parser.GetField<string>(8)!.Replace(',', '.'), CultureInfo.InvariantCulture),
                CommissionRate = decimal.Parse(parser.GetField<string>(9)!.Replace(',', '.'), CultureInfo.InvariantCulture)
            });
        }

        return Result<IReadOnlyCollection<Offer>>.Success([.. _offers]);
    }
}
