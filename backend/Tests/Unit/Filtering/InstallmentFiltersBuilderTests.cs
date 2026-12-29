namespace Apta.Tests.Unit.Filtering;

public sealed class InstallmentFiltersBuilderTests
{
    [Fact(DisplayName = "when quota, payment and due date are provided, filters carry every value")]
    public void When_Build_IsCalled_WithQuotaPaymentAndDueDate_Then_FiltersCarryEveryValue()
    {
        /* arrange: build filters with quota, unpaid and due until */
        var dueUntil = new DateOnly(2027, 1, 17);

        var filters = InstallmentFilters.AsBuilder()
            .WithQuotaId("quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .WithIsPaid(false)
            .WithDueUntil(dueUntil)
            .Build();

        /* assert: verify every value was kept */
        Assert.Equal("quota_d3TjZUiCvu32Uq2LiapbNWjKa", filters.QuotaId);
        Assert.Equal(false, filters.IsPaid);
        Assert.Equal(dueUntil, filters.DueUntil);
    }

    [Fact(DisplayName = "when quota, payment and due date are not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutQuotaPaymentAndDueDate_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without quota, payment and due date */
        var filters = InstallmentFilters.AsBuilder()
            .WithQuotaId(" ")
            .WithIsPaid(null)
            .WithDueUntil(null)
            .Build();

        /* assert: verify every value stayed empty */
        Assert.Null(filters.QuotaId);
        Assert.Null(filters.IsPaid);
        Assert.Null(filters.DueUntil);
    }
}
