namespace Apta.WebUI.Tests.Unit.Components.Simulations;

public sealed class CustomerSelectFormTests : BunitContext
{
    private readonly Fixture _fixture = new();
    private readonly Mock<ICustomersClient> _client = new();

    public CustomerSelectFormTests()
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
        Services.AddScoped<CustomersService>();
        Services.AddScoped<IValidator<ProposalCreationScheme>, ProposalCreationValidator>();
    }

    [Fact(DisplayName = "[component] - when rendered, the customer select and the create proposal action are shown")]
    public void When_Rendered_Then_CustomerSelectAndActionAreShown()
    {
        /* arrange: the client serves a page of customers */
        var customers = _fixture.CreateMany<CustomerScheme>(3).ToList();
        var page = _fixture.Build<Pagination<CustomerScheme>>()
            .With(pagination => pagination.Items, customers)
            .Create();

        _client.Setup(client => client.GetCustomersAsync(It.IsAny<CustomerFiltersParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Pagination<CustomerScheme>>.Success(page));

        /* act: render the form */
        var form = Render<CustomerSelectForm>();

        /* assert: the customer field and both actions are present */
        Assert.Contains("Cliente", form.Markup);
        Assert.Contains("Criar proposta", form.Markup);
        Assert.Contains("Cancelar", form.Markup);
    }

    [Fact(DisplayName = "[component] - when submitted with a selected customer, OnValidSubmit is invoked")]
    public void When_SubmittedWithCustomer_Then_OnValidSubmitIsInvoked()
    {
        /* arrange: a proposal already carrying the selected customer */
        var model = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        var submitted = false;
        var form = Render<CustomerSelectForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create(this, () => submitted = true)));

        /* act: submit the form */
        form.Find("form").Submit();

        /* assert: the valid submit callback was invoked */
        Assert.True(submitted);
    }

    [Fact(DisplayName = "[component] - when submitted without a customer, OnValidSubmit is blocked and the required message is shown")]
    public void When_SubmittedWithoutCustomer_Then_OnValidSubmitIsBlockedAndRequiredMessageIsShown()
    {
        /* arrange: a proposal without a customer, as an anonymous simulation leaves it */
        var model = _fixture.Build<ProposalCreationScheme>()
            .With(proposal => proposal.CustomerId, string.Empty)
            .With(proposal => proposal.OfferId, "offer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(proposal => proposal.CreditAmount, 250000m)
            .Create();

        var submitted = false;
        var form = Render<CustomerSelectForm>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.OnValidSubmit, EventCallback.Factory.Create(this, () => submitted = true)));

        /* act: submit the invalid form */
        form.Find("form").Submit();

        /* assert: the submit was blocked and the required customer message surfaced */
        Assert.False(submitted);
        Assert.Contains("Selecione o cliente da proposta.", form.Markup);
    }
}
