namespace Apta.Application.Validators.Proposals;

public sealed class ProposalCreationSchemeValidator : AbstractValidator<ProposalCreationScheme>
{
    public ProposalCreationSchemeValidator()
    {
        RuleFor(proposal => proposal.CustomerId)
            .NotEmpty()
            .WithMessage("customer identifier is required.")
            .Matches(@"^customer_[A-Za-z0-9]+$")
            .WithMessage("customer identifier format is invalid.");

        RuleFor(proposal => proposal.OfferId)
            .NotEmpty()
            .WithMessage("offer identifier is required.")
            .Matches(@"^offer_[A-Za-z0-9]+$")
            .WithMessage("offer identifier format is invalid.");

        RuleFor(proposal => proposal.CreditAmount)
            .GreaterThan(0)
            .WithMessage("credit amount must be greater than 0.");
    }
}
