namespace Apta.WebUI.Tests.Unit.Components.Simulations;

public sealed class SimulationPageTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<ISimulationsClient> _client = new();

    public SimulationPageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        Services.AddFluentUIComponents();
        Services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.Zero;
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        Services.AddSingleton(_client.Object);
        Services.AddScoped<SimulationsService>();
        Services.AddScoped<IValidator<SimulationScheme>, SimulationValidator>();
    }

    [Fact(DisplayName = "[component] - when rendered, the simulation form is shown")]
    public void When_Rendered_Then_SimulationFormIsShown()
    {
        /* arrange: page renders without any simulation yet */
        var component = Render<Pages.Simulations.Simulations>();

        /* assert: form fields and empty state are displayed */
        Assert.Contains("Tipo de bem", component.Markup);
        Assert.Contains("Valor da carta", component.Markup);
        Assert.Contains("Realizar simulação", component.Markup);
    }
}
