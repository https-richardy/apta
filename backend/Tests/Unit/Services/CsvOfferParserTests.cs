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

        /* assert: verify success and that the single row was accepted with no rejections */
        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!.Rows);
        Assert.Empty(result.Data!.Rejections);

        /* assert: verify the row mapped the administrator code and the asset concepts by position */
        var row = result.Data!.Rows.First();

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

        var row = result.Data!.Rows.First();

        Assert.Equal(16.0m, row.Offer.AdministrationFeeRate);
        Assert.Equal(2.0m, row.Offer.AdvanceAdministrationFeeRate);
        Assert.Equal(0.8m, row.Offer.ReserveFundRate);
        Assert.Equal(2.5m, row.Offer.CommissionRate);
    }

    [Fact(DisplayName = "when parsing a csv that only has a header, no rows and no rejections are produced")]
    public async Task When_ParseOffersAsync_IsCalled_WithHeaderOnly_Then_NoRowsAreProduced()
    {
        /* arrange: build a csv containing only the header record */
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Header));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify success with no rows and no rejections */
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!.Rows);
        Assert.Empty(result.Data!.Rejections);
    }

    [Fact(DisplayName = "when a row carries an asset outside the enum, it is rejected with its line number")]
    public async Task When_ParseOffersAsync_IsCalled_WithUnknownAsset_Then_RowIsRejected()
    {
        /* arrange: build a row whose asset value is not one of the supported segments */
        var content = $"{Header}\n88888888;Spaceship;Free;180;200000;500000;18.5;2.5;1.0;0.5;3.0;";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify no rows were produced and the invalid line was rejected */
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!.Rows);
        Assert.Single(result.Data!.Rejections);
        Assert.Equal(2, result.Data!.Rejections.First().Line);
    }

    [Fact(DisplayName = "when a row carries a bid outside the enum, it is rejected with its line number")]
    public async Task When_ParseOffersAsync_IsCalled_WithUnknownBid_Then_RowIsRejected()
    {
        /* arrange: build a row whose bids value contains an unsupported modality */
        var content = $"{Header}\n88888888;RealEstate;Free|Unknown;180;200000;500000;18.5;2.5;1.0;0.5;3.0;";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify no rows were produced and the invalid line was rejected */
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!.Rows);
        Assert.Single(result.Data!.Rejections);
    }

    [Fact(DisplayName = "when a row carries a non numeric amount, it is rejected with its line number")]
    public async Task When_ParseOffersAsync_IsCalled_WithNonNumericAmount_Then_RowIsRejected()
    {
        /* arrange: build a row whose minimum credit amount is not a number */
        var content = $"{Header}\n88888888;RealEstate;Free;180;abc;500000;18.5;2.5;1.0;0.5;3.0;";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify no rows were produced and the invalid line was rejected */
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!.Rows);
        Assert.Single(result.Data!.Rejections);
    }

    [Fact(DisplayName = "when the file carries valid and invalid rows, only the invalid ones are rejected while the valid ones are kept")]
    public async Task When_ParseOffersAsync_IsCalled_WithMixedRows_Then_OnlyInvalidRowsAreRejected()
    {
        /* arrange: build a file with one valid row and one row carrying an unknown asset */
        var content = $"{Header}\n88888888;RealEstate;Free;180;200000;500000;18.5;2.5;1.0;0.5;3.0;\n88888888;Spaceship;Free;180;200000;500000;18.5;2.5;1.0;0.5;3.0;";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var parser = new CsvOfferParser();

        /* act: parse the stream */
        var result = await parser.ParseOffersAsync(stream, TestContext.Current.CancellationToken);

        /* assert: verify the valid row was kept and the invalid one was rejected */
        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!.Rows);
        Assert.Single(result.Data!.Rejections);
        Assert.Equal(3, result.Data!.Rejections.First().Line);
    }
}
