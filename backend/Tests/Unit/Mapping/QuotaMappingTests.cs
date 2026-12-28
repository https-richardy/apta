namespace Apta.Tests.Unit.Mapping;

public sealed class QuotaMappingTests
{
    private readonly Fixture _fixture = new();
    private readonly IMapper _mapper = new MapperConfiguration(configuration => configuration.AddMaps(typeof(QuotaMapping).Assembly)).CreateMapper();

    [Fact(DisplayName = "when a quota and its proposal are mapped, the scheme reads the quoted terms from the proposal")]
    public void When_Map_IsCalled_WithQuotaAndProposal_Then_SchemeReadsQuotedTermsFromProposal()
    {
        /* arrange: create a formalized proposal and the quota born from it */
        var proposal = _fixture.Build<Proposal>()
            .With(entity => entity.CustomerName, "Maria Silva")
            .With(entity => entity.AdministratorName, "Embracon")
            .With(entity => entity.Asset, Assets.RealEstate)
            .With(entity => entity.Stage, Stage.Formalized)
            .With(entity => entity.TermInMonths, 80)
            .With(entity => entity.CreditAmount, 250000m)
            .Create();

        var quota = _fixture.Build<Quota>()
            .With(entity => entity.ProposalId, proposal.Id)
            .With(entity => entity.Group, "1234")
            .With(entity => entity.Number, "087")
            .With(entity => entity.Status, QuotaStatus.AwaitingContemplation)
            .Create();

        /* act: map the quota with its proposal */
        var scheme = _mapper.Map<QuotaScheme>((quota, proposal));

        /* assert: verify the quota identity, group and number */
        Assert.Equal(quota.Id, scheme.Id);
        Assert.Equal(proposal.Id, scheme.ProposalId);
        Assert.Equal("1234", scheme.Group);
        Assert.Equal("087", scheme.Number);

        /* assert: verify the quoted terms come from the proposal snapshot */
        Assert.Equal("Maria Silva", scheme.CustomerName);
        Assert.Equal("Embracon", scheme.AdministratorName);
        Assert.Equal(250000m, scheme.CreditAmount);
        Assert.Equal(QuotaStatus.AwaitingContemplation, scheme.Status);
    }
}
