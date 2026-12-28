namespace Apta.Application.Validators.Proposals;

public sealed class ProposalMoveSchemeValidator : AbstractValidator<ProposalMoveScheme>
{
    public ProposalMoveSchemeValidator()
    {
        RuleFor(proposal => proposal.Stage)
            .IsInEnum()
            .WithMessage("stage must be a valid stage.");
    }
}
