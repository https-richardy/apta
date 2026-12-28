namespace Apta.Application.Validators.Proposals;

public sealed class ProposalStageUpdateSchemeValidator : AbstractValidator<ProposalStageUpdateScheme>
{
    public ProposalStageUpdateSchemeValidator()
    {
        RuleFor(proposal => proposal.Stage)
            .IsInEnum()
            .WithMessage("stage must be a valid stage.");

        RuleFor(proposal => proposal.QuotaGroup)
            .NotEmpty()
            .When(proposal => proposal.Stage == Stage.Formalized)
            .WithMessage("quota group is required when formalizing the proposal.")
            .MaximumLength(50)
            .WithMessage("quota group must be at most 50 characters long.");

        RuleFor(proposal => proposal.QuotaNumber)
            .NotEmpty()
            .When(proposal => proposal.Stage == Stage.Formalized)
            .WithMessage("quota number is required when formalizing the proposal.")
            .MaximumLength(50)
            .WithMessage("quota number must be at most 50 characters long.");
    }
}
