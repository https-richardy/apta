namespace Apta.WebUI.Tests.Unit.Components.Portfolio;

public sealed class AssembliesTableTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public AssembliesTableTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
    }

    [Fact(DisplayName = "[component] - when rendered with assemblies, date, bid and result are shown")]
    public void When_RenderedWithAssemblies_Then_DateBidAndResultAreShown()
    {
        /* arrange: create an assembly without a bid and one contemplated by bid */
        var notContemplated = _fixture.Build<AssemblyScheme>()
            .With(assembly => assembly.CustomerName, "Maria Silva")
            .With(assembly => assembly.AdministratorName, "Embracon")
            .With(assembly => assembly.Group, "1234")
            .With(assembly => assembly.QuotaNumber, "087")
            .With(assembly => assembly.Date, new DateOnly(2026, 12, 10))
            .With(assembly => assembly.BidAmount, (decimal?)null)
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .Create();

        var contemplated = _fixture.Build<AssemblyScheme>()
            .With(assembly => assembly.CustomerName, "Maria Silva")
            .With(assembly => assembly.AdministratorName, "Embracon")
            .With(assembly => assembly.Group, "1234")
            .With(assembly => assembly.QuotaNumber, "087")
            .With(assembly => assembly.Date, new DateOnly(2027, 1, 10))
            .With(assembly => assembly.BidAmount, 105000m)
            .With(assembly => assembly.Result, AssemblyResult.ContemplatedByBid)
            .Create();

        /* act: render the table */
        var component = Render<AssembliesTable>(parameters => parameters
            .Add(table => table.Assemblies, [contemplated, notContemplated]));

        /* assert: verify dates and results are displayed */
        Assert.Contains("10/01/2027", component.Markup);
        Assert.Contains("10/12/2026", component.Markup);
        Assert.Contains("Contemplada por lance", component.Markup);
        Assert.Contains("Não contemplada", component.Markup);

        /* assert: verify the assembly without a bid says so */
        Assert.Contains("Sem lance", component.Markup);
    }
}
