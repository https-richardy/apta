namespace Apta.Application.Validators.Proposals;

public sealed class ProposalCustomerViewParametersValidator : AbstractValidator<ProposalCustomerViewParameters>
{
    public ProposalCustomerViewParametersValidator()
    {
        RuleFor(parameters => parameters.Id)
            .NotEmpty()
            .WithMessage("proposal identifier is required.")
            .Matches(@"^proposal_[A-Za-z0-9]+$")
            .WithMessage("proposal identifier format is invalid.");
    }
}
