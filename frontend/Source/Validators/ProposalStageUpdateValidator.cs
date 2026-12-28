namespace Apta.WebUI.Validators;

public sealed class ProposalStageUpdateValidator : AbstractValidator<ProposalStageUpdateScheme>
{
    public ProposalStageUpdateValidator()
    {
        RuleFor(proposal => proposal.QuotaGroup)
            .NotEmpty()
            .When(proposal => proposal.Stage == Stage.Formalized)
            .WithMessage("Informe o grupo atribuído pela administradora.")
            .MaximumLength(50)
            .WithMessage("O grupo deve ter no máximo 50 caracteres.");

        RuleFor(proposal => proposal.QuotaNumber)
            .NotEmpty()
            .When(proposal => proposal.Stage == Stage.Formalized)
            .WithMessage("Informe o número da cota no grupo.")
            .MaximumLength(50)
            .WithMessage("O número da cota deve ter no máximo 50 caracteres.");
    }
}
