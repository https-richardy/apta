namespace Apta.Tests.Unit.Mapping;

public sealed class OfferMappingTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public OfferMappingTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<OfferMapping>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with offer profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<OfferMapping>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when offer creation scheme is mapped, offer fields are copied and the offer starts active")]
    public void When_Map_IsCalled_WithOfferCreationScheme_Then_OfferFieldsAreMapped()
    {
        /* arrange: create offer creation scheme with representative values */
        var scheme = _fixture.Build<OfferCreationScheme>()
            .With(offer => offer.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(offer => offer.Assets, Assets.RealEstate)
            .With(offer => offer.Bids, Bids.Free | Bids.Fixed)
            .With(offer => offer.TermInMonths, 80)
            .With(offer => offer.MinimumCreditAmount, 50000m)
            .With(offer => offer.MaximumCreditAmount, 500000m)
            .With(offer => offer.AdministrationFeeRate, 18.5m)
            .With(offer => offer.CommissionRate, 4m)
            .Create();

        /* act: map offer creation scheme into offer entity */
        var offer = _mapper.Map<Offer>(scheme);

        /* assert: verify mapped properties */
        Assert.Equal(scheme.AdministratorId, offer.AdministratorId);
        Assert.Equal(scheme.Assets, offer.Assets);
        Assert.Equal(scheme.Bids, offer.Bids);

        /* assert: verify commercial terms and default activation */
        Assert.Equal(scheme.AdministrationFeeRate, offer.AdministrationFeeRate);
        Assert.True(offer.IsActive);
    }

    [Fact(DisplayName = "when offer is mapped, offer scheme fields are copied")]
    public void When_Map_IsCalled_WithOffer_Then_OfferSchemeFieldsAreMapped()
    {
        /* arrange: create offer entity with representative values */
        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Assets, Assets.LightVehicle)
            .With(entity => entity.Bids, Bids.Embedded)
            .With(entity => entity.IsActive, false)
            .Create();

        /* act: map offer entity into offer scheme */
        var scheme = _mapper.Map<OfferScheme>(offer);

        /* assert: verify mapped properties */
        Assert.Equal(offer.Id, scheme.Id);
        Assert.Equal(offer.Assets, scheme.Assets);
        Assert.Equal(offer.Bids, scheme.Bids);

        /* assert: verify activation status is preserved */
        Assert.Equal(offer.CommissionRate, scheme.CommissionRate);
        Assert.False(scheme.IsActive);
    }
}
