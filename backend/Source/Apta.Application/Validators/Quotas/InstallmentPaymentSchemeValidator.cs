namespace Apta.Application.Validators.Quotas;

public sealed class InstallmentPaymentSchemeValidator : AbstractValidator<InstallmentPaymentScheme>
{
    public InstallmentPaymentSchemeValidator()
    {
        RuleFor(installment => installment.PaidAt)
            .NotEqual(default(DateOnly))
            .WithMessage("payment date is required.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("payment date must not be in the future.");
    }
}
