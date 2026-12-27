namespace Apta.WebUI.Validators;

public sealed class SimulationValidator : AbstractValidator<SimulationScheme>
{
    public SimulationValidator()
    {
        RuleFor(simulation => simulation.Asset)
            .IsInEnum()
            .WithMessage("Selecione o tipo de bem.");

        RuleFor(simulation => simulation.CreditAmount)
            .GreaterThan(0)
            .WithMessage("Informe o valor da carta.");

        RuleFor(simulation => simulation.TermInMonths)
            .InclusiveBetween(1, 600)
            .When(simulation => simulation.TermInMonths.HasValue)
            .WithMessage("O prazo deve estar entre 1 e 600 meses.");

        RuleFor(simulation => simulation.MaximumInstallment)
            .GreaterThan(0)
            .When(simulation => simulation.MaximumInstallment.HasValue)
            .WithMessage("Informe um teto de parcela maior que zero.");
    }
}
