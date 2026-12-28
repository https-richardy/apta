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

        /* assert: verify the quoted rates travel with the simulation offer */
        Assert.Equal(18.5m, simulationOffer.AdministrationFeeRate);
        Assert.Equal(2m, simulationOffer.AdvanceAdministrationFeeRate);
        Assert.Equal(1m, simulationOffer.ReserveFundRate);
        Assert.Equal(0.5m, simulationOffer.InsuranceRate);
        Assert.Equal(4m, simulationOffer.CommissionRate);

        /* assert: verify calculated composition and commission */
        Assert.Equal(1250.00m, simulationOffer.CommonFund);
        Assert.Equal(231.25m, simulationOffer.AdministrationFee);
        Assert.Equal(2000.00m, simulationOffer.AdvanceAdministrationFee);
        Assert.Equal(4000.00m, simulationOffer.Commission);
    }

    [Fact(DisplayName = "when simulation offer scheme is mapped into the snapshot and back, the quoted terms are kept")]
    public void When_Map_IsCalled_WithSimulationOfferScheme_Then_SnapshotKeepsQuotedTerms()
    {
        /* arrange: create a simulation offer scheme with the quoted terms */
        var scheme = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorId, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorName, "Embracon")
            .With(simulation => simulation.Description, "free, fixed and embedded bids are accepted")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.Bids, Bids.Free | Bids.Embedded)
            .With(simulation => simulation.TermInMonths, 80)
            .With(simulation => simulation.CreditAmount, 100000m)
            .With(simulation => simulation.AdministrationFeeRate, 18.5m)
            .With(simulation => simulation.AdvanceAdministrationFeeRate, 2m)
            .With(simulation => simulation.ReserveFundRate, 1m)
            .With(simulation => simulation.InsuranceRate, 0.5m)
            .With(simulation => simulation.CommissionRate, 4m)
            .With(simulation => simulation.CommonFund, 1250.00m)
            .With(simulation => simulation.AdministrationFee, 231.25m)
            .With(simulation => simulation.AdvanceAdministrationFee, 2000.00m)
            .With(simulation => simulation.ReserveFund, 12.50m)
            .With(simulation => simulation.Insurance, 6.25m)
            .With(simulation => simulation.Installment, 1500.00m)
            .With(simulation => simulation.TotalCost, 120000.00m)
            .With(simulation => simulation.Commission, 4000.00m)
            .Create();

        /* act: map the scheme into the snapshot and back into a scheme */
        var snapshot = _mapper.Map<SimulationOffer>(scheme);
        var mapped = _mapper.Map<SimulationOfferScheme>(snapshot);

        /* assert: verify the snapshot keeps the quoted terms */
        Assert.Equal(scheme.OfferId, snapshot.OfferId);
        Assert.Equal(scheme.AdministrationFeeRate, snapshot.AdministrationFeeRate);
        Assert.Equal(scheme.Installment, snapshot.Installment);
        Assert.Equal(scheme.TotalCost, snapshot.TotalCost);

        /* assert: verify the scheme mapped back is identical */
        Assert.Equal(scheme, mapped);
    }

    [Fact(DisplayName = "when recorded simulation is mapped, the result carries the criteria and the offers in ranking order")]
    public void When_Map_IsCalled_WithRecordedSimulation_Then_ResultCarriesCriteriaAndRankedOffers()
    {
        /* arrange: create a recorded simulation with offers stored out of ranking order */
        var second = _fixture.Build<SimulationOffer>()
            .With(entity => entity.OfferId, "offer_second")
            .With(entity => entity.Position, 1)
            .Create();

        var first = _fixture.Build<SimulationOffer>()
            .With(entity => entity.OfferId, "offer_first")
            .With(entity => entity.Position, 0)
            .Create();

        var simulation = _fixture.Build<Simulation>()
            .With(entity => entity.Id, "simulation_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 100000m)
            .With(entity => entity.MaximumInstallment, 2000m)
            .With(entity => entity.ExpiresAt, (DateTime?)null)
            .With(entity => entity.Offers, [second, first])
            .Create();

        /* act: map the recorded simulation into the result scheme */
        var result = _mapper.Map<SimulationResultScheme>(simulation);

        /* assert: verify the result identifies the simulation and the customer */
        Assert.Equal(simulation.Id, result.Id);
        Assert.Equal(simulation.CustomerId, result.CustomerId);
        Assert.Equal(simulation.CustomerName, result.CustomerName);

        /* assert: verify the informed criteria and the recording dates are carried */
        Assert.Equal(Assets.RealEstate, result.Asset);
        Assert.Equal(80, result.TermInMonths);
        Assert.Equal(100000m, result.CreditAmount);
        Assert.Equal(2000m, result.MaximumInstallment);
        Assert.Equal(simulation.CreatedAt, result.CreatedAt);
        Assert.Null(result.ExpiresAt);

        /* assert: verify the offers come back in ranking order */
        Assert.Equal(["offer_first", "offer_second"], result.Offers.Select(offer => offer.OfferId));
    }
}
