namespace Apta.Tests.Unit.Mapping;

public sealed class InstallmentMappingTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public InstallmentMappingTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<InstallmentMapping>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when an unpaid installment past its due date is mapped, the scheme reads the quota and proposal and derives the overdue status")]
    public void When_Map_IsCalled_WithOverdueInstallment_Then_SchemeReadsQuotaAndProposalWithOverdueStatus()
    {
        /* arrange: create the proposal, the quota and its overdue first installment */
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

        var installment = _fixture.Build<Installment>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Quota, quota)
            .With(entity => entity.Number, 1)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1))
            .With(entity => entity.PaidAt, (DateOnly?)null)
            .Create();

        /* act: map the installment */
        var scheme = _mapper.Map<InstallmentScheme>(installment);

        /* assert: verify the installment identity, number and amount */
        Assert.Equal(installment.Id, scheme.Id);
        Assert.Equal(quota.Id, scheme.QuotaId);
        Assert.Equal(1, scheme.Number);
        Assert.Equal(2373m, scheme.Amount);

        /* assert: verify the customer, administrator, group and quota number come from the quota and proposal */
        Assert.Equal("Maria Silva", scheme.CustomerName);
        Assert.Equal("Embracon", scheme.AdministratorName);
        Assert.Equal("1234", scheme.Group);
        Assert.Equal("087", scheme.QuotaNumber);

        /* assert: verify the overdue status is derived from the due date */
        Assert.Equal(InstallmentStatus.Overdue, scheme.Status);
        Assert.Null(scheme.PaidAt);
    }

    [Fact(DisplayName = "when a paid installment is mapped, the scheme carries the payment date and the paid status")]
    public void When_Map_IsCalled_WithPaidInstallment_Then_SchemeCarriesPaymentDateAndPaidStatus()
    {
        /* arrange: create the proposal, the quota and its paid first installment */
        var paidAt = DateOnly.FromDateTime(DateTime.UtcNow);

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

        var installment = _fixture.Build<Installment>()
            .With(entity => entity.QuotaId, quota.Id)
            .With(entity => entity.Quota, quota)
            .With(entity => entity.Number, 1)
            .With(entity => entity.Amount, 2373m)
            .With(entity => entity.DueDate, paidAt.AddDays(-1))
            .With(entity => entity.PaidAt, paidAt)
            .Create();

        /* act: map the installment */
        var scheme = _mapper.Map<InstallmentScheme>(installment);

        /* assert: verify the paid status and payment date */
        Assert.Equal(InstallmentStatus.Paid, scheme.Status);
        Assert.Equal(paidAt, scheme.PaidAt);
    }
}
