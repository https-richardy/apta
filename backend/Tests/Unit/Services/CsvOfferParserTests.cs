namespace Apta.Tests.Unit.Services;

public sealed class CsvOfferParserTests
{
    private readonly Fixture _fixture = new();
    private readonly CsvOfferParser _parser = new();

    [Fact(DisplayName = "when parsing a csv with offer rows, every column is mapped by position")]
    public async Task When_ParseOffersAsync_IsCalled_WithPopulatedCsv_Then_EveryColumnIsMappedByPosition()
    {
        /* arrange: read the semicolon-delimited csv asset carrying the offer rows */
        var content = await File.ReadAllTextAsync("Assets/offers.csv", TestContext.Current.CancellationToken);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        /* act: parse the stream */
        var result = await _parser.ParseOffersAsync(administrator, stream, TestContext.Current.CancellationToken);

        /* assert: verify success and that both rows were parsed */
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data!.Count);

        /* assert: verify the offer carries the selected administrator and the asset concepts by position */
        var offer = result.Data!.First();

        Assert.Equal("administrator_d3TjZUiCvu32Uq2LiapbNWjKa", offer.AdministratorId);
        Assert.Equal("Lance embutido até 25% da carta", offer.Description);

        Assert.Equal(Assets.RealEstate, offer.Asset);
        Assert.Equal(Bids.Free | Bids.Embedded, offer.Bids);

        /* assert: verify the offer mapped the term, credit range, rate and description by position */
        Assert.Equal(200000m, offer.MinimumCreditAmount);
        Assert.Equal(500000m, offer.MaximumCreditAmount);

        Assert.Equal(180, offer.TermInMonths);
        Assert.Equal(18.5m, offer.AdministrationFeeRate);

    }

    [Fact(DisplayName = "when parsing numbers written with a comma, they are normalized to decimals")]
    public async Task When_ParseOffersAsync_IsCalled_WithCommaDecimals_Then_NumbersAreNormalized()
    {
        /* arrange: read the csv asset whose rates use a comma as the decimal separator */
        var content = await File.ReadAllTextAsync("Assets/offers-with-comma-decimals.csv", TestContext.Current.CancellationToken);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        /* act: parse the stream */
        var result = await _parser.ParseOffersAsync(administrator, stream, TestContext.Current.CancellationToken);

        /* assert: verify the comma decimals were parsed into the expected values */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        var offer = result.Data.First();

        Assert.Equal(16.0m, offer.AdministrationFeeRate);
        Assert.Equal(2.0m, offer.AdvanceAdministrationFeeRate);

        Assert.Equal(0.8m, offer.ReserveFundRate);
        Assert.Equal(2.5m, offer.CommissionRate);
    }

    [Fact(DisplayName = "when parsing a csv that only has a header, no rows are produced")]
    public async Task When_ParseOffersAsync_IsCalled_WithHeaderOnly_Then_NoOffersAreProduced()
    {
        /* arrange: read the csv asset containing only the header record */
        var content = await File.ReadAllTextAsync("Assets/offers-header-only.csv", TestContext.Current.CancellationToken);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Create();

        /* act: parse the stream */
        var result = await _parser.ParseOffersAsync(administrator, stream, TestContext.Current.CancellationToken);

        /* assert: verify success with no rows */
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

}
