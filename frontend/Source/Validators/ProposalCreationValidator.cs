namespace Apta.WebUI.Validators;

public sealed class ProposalCreationValidator : AbstractValidator<ProposalCreationScheme>
{
    public ProposalCreationValidator()
    {
        RuleFor(proposal => proposal.CustomerId)
            .NotEmpty()
            .WithMessage("Selecione o cliente da proposta.");

        RuleFor(proposal => proposal.OfferId)
            .NotEmpty()
            .WithMessage("Selecione a oferta da proposta.");

        RuleFor(proposal => proposal.CreditAmount)
            .GreaterThan(0)
            .WithMessage("Informe o valor da carta da proposta.");
    }
}
