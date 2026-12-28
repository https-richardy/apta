namespace Apta.Application.Validators.Proposals;

public sealed class ProposalStageUpdateSchemeValidator : AbstractValidator<ProposalStageUpdateScheme>
{
    public ProposalStageUpdateSchemeValidator()
    {
        RuleFor(proposal => proposal.Stage)
            .IsInEnum()
            .WithMessage("stage must be a valid stage.");
    }
}
