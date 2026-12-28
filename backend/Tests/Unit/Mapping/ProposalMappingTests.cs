namespace Apta.Tests.Unit.Mapping;

public sealed class ProposalMappingTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public ProposalMappingTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<ProposalMapping>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with proposal profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<ProposalMapping>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when customer, administrator and offer are mapped for a credit amount, the quoted snapshot is frozen in negotiation")]
    public void When_Map_IsCalled_WithCustomerAdministratorOfferAndCreditAmount_Then_QuotedSnapshotIsFrozen()
    {
        /* arrange: create customer, administrator and offer with representative values */
        var customer = _fixture.Build<Customer>()
            .With(entity => entity.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(entity => entity.Name, "Maria Silva")
            .Create();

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

        /* act: map the quoted terms into a proposal and then change the offer afterwards */
        var proposal = _mapper.Map<Proposal>((customer, administrator, offer, 100000m));

        offer.AdministrationFeeRate = 25m;
        offer.CommissionRate = 9m;
        offer.Description = "changed table";
        administrator.Name = "Changed Administrator";
        customer.Name = "Changed Customer";

        /* assert: verify identity, names and stage snapshot */
        Assert.Equal(customer.Id, proposal.CustomerId);
        Assert.Equal("Maria Silva", proposal.CustomerName);
        Assert.Equal("Embracon", proposal.AdministratorName);
        Assert.Equal(Stage.Negotiation, proposal.Stage);

        /* assert: verify quoted rates and description did not follow the changed offer */
        Assert.Equal(18.5m, proposal.AdministrationFeeRate);
        Assert.Equal(4m, proposal.CommissionRate);
        Assert.Equal("free, fixed and embedded bids are accepted", proposal.Description);

        /* assert: verify calculated composition and commission */
        Assert.Equal(1250.00m, proposal.CommonFund);
        Assert.Equal(231.25m, proposal.AdministrationFee);
        Assert.Equal(2000.00m, proposal.AdvanceAdministrationFee);
        Assert.Equal(4000.00m, proposal.Commission);
    }

    [Fact(DisplayName = "when proposal is mapped to the customer view, commission is absent from the serialized contract")]
    public void When_Map_IsCalled_WithProposalToCustomerView_Then_CommissionIsAbsent()
    {
        /* arrange: create a proposal with internal commission values */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Stage, Stage.Negotiation)
            .With(entity => entity.Commission, 10000m)
            .With(entity => entity.CommissionRate, 4m)
            .Create();

        var serializer = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        /* act: map and serialize the customer view */
        var customerView = _mapper.Map<ProposalCustomerViewScheme>(proposal);
        var content = JsonSerializer.Serialize(customerView, serializer);

        /* assert: verify customer-facing terms are present */
        Assert.Equal("Maria Silva", customerView.CustomerName);
        Assert.Contains("\"customerName\"", content);

        /* assert: verify commission and stage are absent, not zeroed */
        Assert.DoesNotContain("commission", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"stage\"", content);
    }

    [Fact(DisplayName = "when proposal is mapped to the internal scheme, stage and commission are exposed")]
    public void When_Map_IsCalled_WithProposalToScheme_Then_StageAndCommissionAreExposed()
    {
        /* arrange: create a proposal in analysis with commission */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.Stage, Stage.Analysis)
            .With(entity => entity.Commission, 10000m)
            .Create();

        /* act: map the proposal into the internal scheme */
        var scheme = _mapper.Map<ProposalScheme>(proposal);

        /* assert: verify stage and commission travelled to the scheme */
        Assert.Equal(Stage.Analysis, scheme.Stage);
        Assert.Equal(10000m, scheme.Commission);
    }
}
