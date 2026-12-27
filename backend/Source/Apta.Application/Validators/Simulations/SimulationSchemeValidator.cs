namespace Apta.Application.Validators.Simulations;

public sealed class SimulationSchemeValidator : AbstractValidator<SimulationScheme>
{
    public SimulationSchemeValidator()
    {
        RuleFor(simulation => simulation.Document)
            .NotEmpty()
            .When(simulation => simulation.Document is not null)
            .WithMessage("document must not be empty when informed.");

        RuleFor(simulation => simulation.Phone)
            .NotEmpty()
            .When(simulation => simulation.Phone is not null)
            .WithMessage("phone must not be empty when informed.");

        RuleFor(simulation => simulation.Asset)
            .IsInEnum()
            .WithMessage("asset must be a valid asset segment.");

        RuleFor(simulation => simulation.CreditAmount)
            .GreaterThan(0)
            .WithMessage("credit amount must be greater than 0.");

        RuleFor(simulation => simulation.TermInMonths)
            .GreaterThan(0)
            .When(simulation => simulation.TermInMonths.HasValue)
            .WithMessage("term in months must be greater than 0.")
            .LessThanOrEqualTo(600)
            .When(simulation => simulation.TermInMonths.HasValue)
            .WithMessage("term in months must be less than or equal to 600.");

        RuleFor(simulation => simulation.MaximumInstallment)
            .GreaterThan(0)
            .When(simulation => simulation.MaximumInstallment.HasValue)
            .WithMessage("maximum installment must be greater than 0.");
    }
}
