namespace Apta.WebUI.Tests.Unit.Components.Simulations;

public sealed class SimulationPageTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<ISimulationsClient> _client = new();
    private readonly Mock<IProposalsClient> _proposalsClient = new();
    private readonly Mock<ICustomersClient> _customersClient = new();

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
        Services.AddSingleton(_proposalsClient.Object);
        Services.AddSingleton(_customersClient.Object);

        Services.AddScoped<SimulationsService>();
        Services.AddScoped<ProposalsService>();
        Services.AddScoped<CustomersService>();

        Services.AddScoped<IValidator<SimulationScheme>, SimulationValidator>();
        Services.AddScoped<IValidator<ProposalCreationScheme>, ProposalCreationValidator>();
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

    [Fact(DisplayName = "[component] - when the simulation identified the customer and a card creates the proposal, it is created for that customer without asking again")]
    public void When_SimulationIdentifiedCustomer_Then_ProposalIsCreatedForThatCustomer()
    {
        /* arrange: an identified simulation serving one offer and a proposals client accepting the creation */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorName, "EMBRACON")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.CreditAmount, 250000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.CustomerName, "Maria Silva")
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.Offers, [offer])
            .Create();

        _client.Setup(client => client.SimulateAsync(It.IsAny<SimulationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SimulationResultScheme>.Success(result));

        var proposal = _fixture.Build<ProposalScheme>()
            .With(created => created.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(created => created.CustomerName, "Maria Silva")
            .With(created => created.Stage, Stage.Negotiation)
            .Create();

        _proposalsClient.Setup(client => client.CreateProposalAsync(It.IsAny<ProposalCreationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalScheme>.Success(proposal));

        var component = Render<Pages.Simulations.Simulations>();

        /* act: run the identified simulation and create the proposal from the card */
        Services.GetRequiredService<SimulationsService>().Query.SetArgs(new SimulationScheme
        {
            Document = "12345678909",
            Asset = Assets.RealEstate,
            CreditAmount = 250000m
        });

        component.WaitForAssertion(() => Assert.Contains("EMBRACON", component.Markup));
        component.FindAll("fluent-button")
            .First(button => button.TextContent.Contains("Criar proposta"))
            .Click();

        /* assert: the proposal was created associating the identified customer, the chosen offer and the quoted amount */
        component.WaitForAssertion(() => _proposalsClient.Verify(client => client.CreateProposalAsync(It.Is<ProposalCreationScheme>(
            scheme => scheme.CustomerId == "customer_d3TjZUiCvu32Uq2LiapbNWjKa" && scheme.OfferId == "offer_d3TjZUiCvu32Uq2LiapbNWjKa" && scheme.CreditAmount == 250000m), It.IsAny<CancellationToken>()), Times.Once));
    }

    [Fact(DisplayName = "[component] - when the simulation was anonymous and a card creates the proposal, the customer sheet opens before any proposal exists")]
    public void When_SimulationWasAnonymous_Then_CustomerSheetOpensBeforeCreating()
    {
        /* arrange: an anonymous simulation serving one offer and a base with customers to select from */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorName, "EMBRACON")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.CreditAmount, 250000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerId, (string?)null)
            .With(simulation => simulation.CustomerName, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.Offers, [offer])
            .Create();

        _client.Setup(client => client.SimulateAsync(It.IsAny<SimulationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SimulationResultScheme>.Success(result));

        var customers = _fixture.CreateMany<CustomerScheme>(3).ToList();
        var page = _fixture.Build<Pagination<CustomerScheme>>()
            .With(pagination => pagination.Items, customers)
            .Create();

        _customersClient.Setup(client => client.GetCustomersAsync(It.IsAny<CustomerFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<CustomerScheme>>.Success(page));

        var providers = Render<FluentProviders>();
        var component = Render<Pages.Simulations.Simulations>();

        /* act: run the anonymous simulation and create the proposal from the card */
        Services.GetRequiredService<SimulationsService>().Query.SetArgs(new SimulationScheme
        {
            Asset = Assets.RealEstate,
            CreditAmount = 250000m
        });

        component.WaitForAssertion(() => Assert.Contains("EMBRACON", component.Markup));
        component.FindAll("fluent-button")
            .First(button => button.TextContent.Contains("Criar proposta"))
            .Click();

        /* assert: the sheet asks for the customer, selecting from the base or registering a new one */
        providers.WaitForAssertion(() => Assert.Contains("Cliente da proposta", providers.Markup));

        Assert.Contains("Cliente da base", providers.Markup);
        Assert.Contains("Novo cliente", providers.Markup);

        /* assert: no proposal was created without a customer */
        _proposalsClient.Verify(client => client.CreateProposalAsync(It.IsAny<ProposalCreationScheme>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact(DisplayName = "[component] - when the anonymous simulation registers a new customer in the sheet, the proposal is created for the new customer")]
    public void When_AnonymousSimulationRegistersNewCustomer_Then_ProposalIsCreatedForNewCustomer()
    {
        /* arrange: an anonymous simulation, a base to select from and clients accepting the new customer and the proposal */
        var offer = _fixture.Build<SimulationOfferScheme>()
            .With(simulation => simulation.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(simulation => simulation.AdministratorName, "EMBRACON")
            .With(simulation => simulation.Bids, Bids.Free)
            .With(simulation => simulation.CreditAmount, 250000m)
            .Create();

        var result = _fixture.Build<SimulationResultScheme>()
            .With(simulation => simulation.CustomerId, (string?)null)
            .With(simulation => simulation.CustomerName, (string?)null)
            .With(simulation => simulation.Asset, Assets.RealEstate)
            .With(simulation => simulation.CreditAmount, 250000m)
            .With(simulation => simulation.Offers, [offer])
            .Create();

        _client.Setup(client => client.SimulateAsync(It.IsAny<SimulationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SimulationResultScheme>.Success(result));

        var page = _fixture.Build<Pagination<CustomerScheme>>()
            .With(pagination => pagination.Items, _fixture.CreateMany<CustomerScheme>(3).ToList())
            .Create();

        _customersClient.Setup(client => client.GetCustomersAsync(It.IsAny<CustomerFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<CustomerScheme>>.Success(page));

        var customer = _fixture.Build<CustomerScheme>()
            .With(created => created.Id, "customer_d3TjZUiCvu22Uf2LkapbNWjKa")
            .With(created => created.Name, "João da Silva")
            .Create();

        _customersClient.Setup(client => client.CreateCustomerAsync(It.IsAny<CustomerCreationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<CustomerScheme>.Success(customer));

        var proposal = _fixture.Build<ProposalScheme>()
            .With(created => created.CustomerId, "customer_d3TjZUiCvu22Uf2LkapbNWjKa")
            .With(created => created.CustomerName, "João da Silva")
            .With(created => created.Stage, Stage.Negotiation)
            .Create();

        _proposalsClient.Setup(client => client.CreateProposalAsync(It.IsAny<ProposalCreationScheme>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProposalScheme>.Success(proposal));

        var providers = Render<FluentProviders>();
        var component = Render<Pages.Simulations.Simulations>();

        /* act: run the anonymous simulation, open the sheet and register the new customer */
        Services.GetRequiredService<SimulationsService>().Query.SetArgs(new SimulationScheme
        {
            Asset = Assets.RealEstate,
            CreditAmount = 250000m
        });

        component.WaitForAssertion(() => Assert.Contains("EMBRACON", component.Markup));
        component.FindAll("fluent-button")
            .First(button => button.TextContent.Contains("Criar proposta"))
            .Click();

        providers.WaitForAssertion(() => Assert.Contains("Cliente da proposta", providers.Markup));

        var tabs = providers.FindComponent<FluentTabs>();

        tabs.InvokeAsync(() => tabs.Instance.ActiveTabIdChanged.InvokeAsync("new"));

        providers.WaitForAssertion(() => Assert.Contains("Cadastrar e criar proposta", providers.Markup));

        providers.FindAll("fluent-text-input")[0].Change("João da Silva");
        providers.FindAll("form").Last().Submit();

        /* assert: the customer was registered and the proposal was created for the new customer */
        component.WaitForAssertion(() => _customersClient.Verify(client => client.CreateCustomerAsync(
            It.Is<CustomerCreationScheme>(scheme => scheme.Name == "João da Silva"),
            It.IsAny<CancellationToken>()), Times.Once));

        component.WaitForAssertion(() => _proposalsClient.Verify(client => client.CreateProposalAsync(
            It.Is<ProposalCreationScheme>(scheme =>
                scheme.CustomerId == "customer_d3TjZUiCvu22Uf2LkapbNWjKa" &&
                scheme.OfferId == "offer_d3TjZUiCvu32Uq2LiapbNWjKa" &&
                scheme.CreditAmount == 250000m), It.IsAny<CancellationToken>()), Times.Once));
    }
}
