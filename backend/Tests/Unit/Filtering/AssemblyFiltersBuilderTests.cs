namespace Apta.Tests.Unit.Filtering;

public sealed class AssemblyFiltersBuilderTests
{
    [Fact(DisplayName = "when quota is provided, filters carry the value")]
    public void When_Build_IsCalled_WithQuota_Then_FiltersCarryTheValue()
    {
        /* arrange: build filters with quota */
        var filters = AssemblyFilters.AsBuilder()
            .WithQuotaId("quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .Build();

        /* assert: verify the value was kept */
        Assert.Equal("quota_d3TjZUiCvu32Uq2LiapbNWjKa", filters.QuotaId);
    }

    [Fact(DisplayName = "when quota is not provided, filters stay empty")]
    public void When_Build_IsCalled_WithoutQuota_Then_FiltersStayEmpty()
    {
        /* arrange: build filters without quota */
        var filters = AssemblyFilters.AsBuilder()
            .WithQuotaId(" ")
            .Build();

        /* assert: verify the value stayed empty */
        Assert.Null(filters.QuotaId);
    }
}
