namespace Apta.WebUI.Tests.Unit.Mapping;

public sealed class OfferMapperTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public OfferMapperTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<OfferMapper>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with offer profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<OfferMapper>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when offer scheme is mapped, update offer scheme fields are copied")]
    public void When_Map_IsCalled_WithOfferScheme_Then_UpdateOfferSchemeFieldsAreMapped()
    {
        /* arrange: create offer scheme with representative values */
        var scheme = _fixture.Build<OfferScheme>()
            .With(offer => offer.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Fixed)
            .With(offer => offer.Description, "lance livre, fixo e embutido aceitos")
            .Create();

        /* act: map offer scheme into update offer scheme */
        var update = _mapper.Map<UpdateOfferScheme>(scheme);

        /* assert: verify mapped properties */
        Assert.Equal(scheme.Id, update.Id);
        Assert.Equal(scheme.AdministratorId, update.AdministratorId);
        Assert.Equal(scheme.Assets, update.Assets);
        Assert.Equal(scheme.Bids, update.Bids);
        Assert.Equal(scheme.Description, update.Description);

        /* assert: verify commercial terms */
        Assert.Equal(scheme.TermInMonths, update.TermInMonths);
        Assert.Equal(scheme.CommissionRate, update.CommissionRate);
    }
}
