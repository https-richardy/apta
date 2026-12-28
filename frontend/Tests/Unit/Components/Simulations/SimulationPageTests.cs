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

    [Fact(DisplayName = "[component] - when rendered, the simulation form and the empty history are shown")]
    public void When_Rendered_Then_SimulationFormAndEmptyHistoryAreShown()
    {
        /* arrange: history query returns no recorded simulation yet */
        _client.Setup(client => client.GetSimulationsAsync(It.IsAny<SimulationFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<SimulationResultScheme>>.Success(new Pagination<SimulationResultScheme>()));

        var component = Render<Pages.Simulations.Simulations>();

        /* assert: form fields are displayed */
        Assert.Contains("Tipo de bem", component.Markup);
        Assert.Contains("Valor da carta", component.Markup);
        Assert.Contains("Realizar simulação", component.Markup);

        /* assert: history section shows the empty state */
        component.WaitForAssertion(() =>
        {
            Assert.Contains("Histórico de simulações", component.Markup);
            Assert.Contains("Nenhuma simulação registrada ainda", component.Markup);
        });
    }
}
