namespace Apta.Tests.Unit.Services;

public sealed class CsvOfferParserTests
{
    private const string Header = "codigo_administradora;ativo;lances;prazo_meses;carta_minima;carta_maxima;taxa_administracao;taxa_antecipada;fundo_reserva;seguro;comissao;descricao";

    [Fact(DisplayName = "when parsing a csv with offer rows, every column is mapped by position")]
    public async Task When_ParseOffersAsync_IsCalled_WithPopulatedCsv_Then_EveryColumnIsMappedByPosition()
    {
        /* arrange: build a semicolon-delimited csv with a header and one offer row */
        var content = $"{Header}\n88888888;RealEstate;Free|Embedded;180;200000;500000;18.5;2.5;1.0;0.5;3.0;Lance embutido até 25% da carta";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify success and that the single row was parsed */
        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!);

        /* assert: verify the row mapped the administrator code and the asset concepts by position */
        var row = result.Data!.First();

        Assert.Equal("88888888", row.AdministratorCode);
        Assert.Equal(Assets.RealEstate, row.Offer.Asset);
        Assert.Equal(Bids.Free | Bids.Embedded, row.Offer.Bids);

        /* assert: verify the row mapped the term, credit range, rate and description by position */
        Assert.Equal(180, row.Offer.TermInMonths);
        Assert.Equal(200000m, row.Offer.MinimumCreditAmount);
        Assert.Equal(500000m, row.Offer.MaximumCreditAmount);
        Assert.Equal(18.5m, row.Offer.AdministrationFeeRate);
        Assert.Equal("Lance embutido até 25% da carta", row.Offer.Description);
    }

    [Fact(DisplayName = "when parsing numbers written with a comma, they are normalized to decimals")]
    public async Task When_ParseOffersAsync_IsCalled_WithCommaDecimals_Then_NumbersAreNormalized()
    {
        /* arrange: build a row whose rates use a comma as the decimal separator */
        var content = $"{Header}\n88888888;LightVehicle;Free|Fixed;60;40000;120000;16,0;2,0;0,8;0,4;2,5;Lance livre e fixo";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify the comma decimals were parsed into the expected values */
        Assert.True(result.IsSuccess);

        var row = result.Data!.First();

        Assert.Equal(16.0m, row.Offer.AdministrationFeeRate);
        Assert.Equal(2.0m, row.Offer.AdvanceAdministrationFeeRate);
        Assert.Equal(0.8m, row.Offer.ReserveFundRate);
        Assert.Equal(2.5m, row.Offer.CommissionRate);
    }

    [Fact(DisplayName = "when parsing a csv that only has a header, no rows are produced")]
    public async Task When_ParseOffersAsync_IsCalled_WithHeaderOnly_Then_NoRowsAreProduced()
    {
        /* arrange: build a csv containing only the header record */
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Header));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify success with no rows */
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!);
    }

}
