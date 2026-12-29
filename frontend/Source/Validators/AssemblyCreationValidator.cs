namespace Apta.WebUI.Validators;

public sealed class AssemblyCreationValidator : AbstractValidator<AssemblyCreationScheme>
{
    public AssemblyCreationValidator()
    {
        RuleFor(assembly => assembly.Date)
            .NotNull()
            .WithMessage("Informe a data da assembleia.");

        RuleFor(assembly => assembly.Date)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
            .When(assembly => assembly.Date.HasValue)
            .WithMessage("A data da assembleia não pode ser futura.");

        RuleFor(assembly => assembly.BidAmount)
            .GreaterThan(0)
            .When(assembly => assembly.BidAmount.HasValue)
            .WithMessage("O valor do lance deve ser maior que zero.");
    }
}
