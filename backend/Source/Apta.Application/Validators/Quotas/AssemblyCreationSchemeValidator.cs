namespace Apta.Application.Validators.Quotas;

public sealed class AssemblyCreationSchemeValidator : AbstractValidator<AssemblyCreationScheme>
{
    public AssemblyCreationSchemeValidator()
    {
        RuleFor(assembly => assembly.Date)
            .NotEqual(default(DateOnly))
            .WithMessage("assembly date is required.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("assembly date must not be in the future.");

        RuleFor(assembly => assembly.BidAmount)
            .GreaterThan(0)
            .When(assembly => assembly.BidAmount.HasValue)
            .WithMessage("bid amount must be greater than 0.");

        RuleFor(assembly => assembly.Result)
            .IsInEnum()
            .WithMessage("assembly result is invalid.");
    }
}
