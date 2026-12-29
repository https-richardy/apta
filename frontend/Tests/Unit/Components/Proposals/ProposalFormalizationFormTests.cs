namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalFormalizationFormTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public ProposalFormalizationFormTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
        Services.AddScoped<IValidator<QuotaCreationScheme>, QuotaCreationValidator>();
    }

    [Fact(DisplayName = "[component] - when rendered, group, quota and first due date fields with help text are shown")]
    public void When_Rendered_Then_GroupAndQuotaFieldsAreShown()
    {
        /* arrange: create the formalization model */
        var model = _fixture.Build<QuotaCreationScheme>()
            .With(quota => quota.ProposalId, "proposal_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(quota => quota.Group, "1234")
            .With(quota => quota.Number, "087")
            .With(quota => quota.FirstDueDate, new DateOnly(2027, 1, 10))
            .Create();

        /* act: render the form */
        var component = Render<ProposalFormalizationForm>(parameters => parameters
            .Add(form => form.Model, model));

        /* assert: verify group and quota fields are displayed */
        Assert.Contains("Grupo", component.Markup);
        Assert.Contains("Cota", component.Markup);
        Assert.Contains("Primeiro vencimento", component.Markup);

        /* assert: verify the help text and submit action are displayed */
        Assert.Contains("Grupo atribuído pela administradora na formalização.", component.Markup);
        Assert.Contains("Formalizar e criar cota", component.Markup);
    }
}
