namespace Apta.WebUI.Tests.Unit.Components.Proposals;

public sealed class ProposalFormalizationFormTests : BunitContext
{
    private readonly Fixture _fixture = new();

    public ProposalFormalizationFormTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddFluentUIComponents();
        Services.AddScoped<IValidator<ProposalStageUpdateScheme>, ProposalStageUpdateValidator>();
    }

    [Fact(DisplayName = "[component] - when rendered, group and quota fields with help text are shown")]
    public void When_Rendered_Then_GroupAndQuotaFieldsAreShown()
    {
        /* arrange: create the formalization model */
        var model = _fixture.Build<ProposalStageUpdateScheme>()
            .With(proposal => proposal.Stage, Stage.Formalized)
            .With(proposal => proposal.QuotaGroup, "1234")
            .With(proposal => proposal.QuotaNumber, "087")
            .Create();

        /* act: render the form */
        var component = Render<ProposalFormalizationForm>(parameters => parameters
            .Add(form => form.Model, model));

        /* assert: verify group and quota fields are displayed */
        Assert.Contains("Grupo", component.Markup);
        Assert.Contains("Cota", component.Markup);

        /* assert: verify the help text and submit action are displayed */
        Assert.Contains("Grupo atribuído pela administradora na formalização.", component.Markup);
        Assert.Contains("Formalizar e criar cota", component.Markup);
    }
}
