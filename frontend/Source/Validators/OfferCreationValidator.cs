namespace Apta.WebUI.Validators;

public sealed class OfferCreationValidator : AbstractValidator<OfferCreationScheme>
{
    public OfferCreationValidator()
    {
        RuleFor(offer => offer.AdministratorId)
            .NotEmpty()
            .WithMessage("Selecione a administradora.");

        RuleFor(offer => offer.AssetType)
            .NotEmpty()
            .WithMessage("Informe o tipo de bem.")
            .MaximumLength(100)
            .WithMessage("O tipo de bem deve ter no máximo 100 caracteres.");

        RuleFor(offer => offer.BiddingRules)
            .NotEmpty()
            .WithMessage("Informe as regras de lance.")
            .MaximumLength(500)
            .WithMessage("As regras de lance devem ter no máximo 500 caracteres.");

        RuleFor(offer => offer.TermInMonths)
            .GreaterThan(0)
            .WithMessage("Informe o prazo em meses.");

        RuleFor(offer => offer.MinimumCreditAmount)
            .GreaterThan(0)
            .WithMessage("Informe o valor mínimo da carta.");

        RuleFor(offer => offer.MaximumCreditAmount)
            .GreaterThan(0)
            .WithMessage("Informe o valor máximo da carta.")
            .GreaterThanOrEqualTo(offer => offer.MinimumCreditAmount)
            .WithMessage("O valor máximo da carta deve ser maior ou igual ao mínimo.");

        RuleFor(offer => offer.AdministrationFeeRate)
            .InclusiveBetween(0, 100)
            .WithMessage("A taxa de administração deve estar entre 0 e 100%.");

        RuleFor(offer => offer.AdvanceAdministrationFeeRate)
            .InclusiveBetween(0, 100)
            .WithMessage("A taxa de administração antecipada deve estar entre 0 e 100%.")
            .LessThanOrEqualTo(offer => offer.AdministrationFeeRate)
            .WithMessage("A taxa antecipada não pode ser maior que a taxa de administração.");

        RuleFor(offer => offer.ReserveFundRate)
            .InclusiveBetween(0, 100)
            .WithMessage("O fundo de reserva deve estar entre 0 e 100%.");

        RuleFor(offer => offer.InsuranceRate)
            .InclusiveBetween(0, 100)
            .WithMessage("O seguro deve estar entre 0 e 100%.");

        RuleFor(offer => offer.CommissionRate)
            .InclusiveBetween(0, 100)
            .WithMessage("A comissão deve estar entre 0 e 100%.");
    }
}
