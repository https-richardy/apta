namespace Apta.Tests.Unit.Mapping;

public sealed class AssemblyMappingTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public AssemblyMappingTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<AssemblyMapping>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when an assembly is mapped, the scheme reads the quota and proposal and carries the bid and result")]
    public void When_Map_IsCalled_WithAssembly_Then_SchemeReadsQuotaAndProposalWithBidAndResult()
    {
        /* arrange: create the proposal, the quota and its assembly contemplated by bid */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Stage, Stage.Formalized)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Proposal, proposal)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .Create();

        var assembly = _fixture.Build<Assembly>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Quota, quota)
            .With(entity => entity.Date, new DateOnly(2027, 1, 10))
            .With(entity => entity.BidAmount, 105000m)
            .With(entity => entity.Result, AssemblyResult.ContemplatedByBid)
            .Create();

        /* act: map the assembly */
        var scheme = _mapper.Map<AssemblyScheme>(assembly);

        /* assert: verify the assembly identity, date, bid and result */
        Assert.Equal(assembly.Id, scheme.Id);
        Assert.Equal(quota.Id, scheme.QuotaId);
        Assert.Equal(105000m, scheme.BidAmount);

        Assert.Equal(new DateOnly(2027, 1, 10), scheme.Date);
        Assert.Equal(AssemblyResult.ContemplatedByBid, scheme.Result);

        /* assert: verify the customer, administrator, group and quota number come from the quota and proposal */
        Assert.Equal("Maria Silva", scheme.CustomerName);
        Assert.Equal("Embracon", scheme.AdministratorName);

        Assert.Equal("1234", scheme.Group);
        Assert.Equal("087", scheme.QuotaNumber);
    }

    [Fact(DisplayName = "when an assembly with its quota is mapped, the scheme reads the quota in hand and carries the result")]
    public void When_Map_IsCalled_WithAssemblyAndQuota_Then_SchemeReadsQuotaInHand()
    {
        /* arrange: create the proposal, the quota and its assembly without a bid */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Stage, Stage.Formalized)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Proposal, proposal)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .Create();

        var assembly = _fixture.Build<Assembly>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Date, new DateOnly(2027, 1, 10))
            .With(entity => entity.BidAmount, (decimal?)null)
            .With(entity => entity.Result, AssemblyResult.ContemplatedByDraw)
            .Create();

        /* act: map the assembly with its quota */
        var scheme = _mapper.Map<AssemblyScheme>((assembly, quota));

        /* assert: verify the result, the missing bid and the quota data */
        Assert.Equal(AssemblyResult.ContemplatedByDraw, scheme.Result);
        Assert.Null(scheme.BidAmount);

        Assert.Equal("Maria Silva", scheme.CustomerName);
        Assert.Equal("087", scheme.QuotaNumber);
    }
}
