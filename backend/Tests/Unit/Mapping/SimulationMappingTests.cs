namespace Apta.Tests.Unit.Mapping;

public sealed class SimulationMappingTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public SimulationMappingTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<SimulationMapping>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with simulation profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<SimulationMapping>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when offer is mapped for a credit amount, the installment composition and commission are calculated")]
    public void When_Map_IsCalled_WithOfferAdministratorAndCreditAmount_Then_SimulationOfferIsCalculated()
    {
        /* arrange: create offer and administrator with representative values */
        var administrator = _fixture.Build<Administrator>()
            .With(entity => entity.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Embracon")
            .Create();

        var offer = _fixture.Build<Offer>()
            .With(entity => entity.Id, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.AdministratorId, administrator.Id)
            .With(entity => entity.Description, "free, fixed and embedded bids are accepted")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Bids, Bids.Free | Bids.Fixed | Bids.Embedded)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.AdministrationFeeRate, 18.5m)
            .With(entity => entity.AdvanceAdministrationFeeRate, 2m)
            .With(entity => entity.ReserveFundRate, 1m)
            .With(entity => entity.InsuranceRate, 0.5m)
            .With(entity => entity.CommissionRate, 4m)
            .Create();

        /* act: map offer, administrator and credit amount into simulation offer */
        var simulationOffer = _mapper.Map<SimulationOfferScheme>((offer, administrator, 100000m));

        /* assert: verify mapped identity and terms */
        Assert.Equal(offer.Id, simulationOffer.OfferId);
        Assert.Equal(administrator.Id, simulationOffer.AdministratorId);
        Assert.Equal(administrator.Name, simulationOffer.AdministratorName);
        Assert.Equal(100000m, simulationOffer.CreditAmount);

        /* assert: verify calculated composition and commission */
        Assert.Equal(1250.00m, simulationOffer.CommonFund);
        Assert.Equal(231.25m, simulationOffer.AdministrationFee);
        Assert.Equal(2000.00m, simulationOffer.AdvanceAdministrationFee);
        Assert.Equal(4000.00m, simulationOffer.Commission);
    }
}
