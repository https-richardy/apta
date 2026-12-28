namespace Apta.Application.Validators.Quotas;

public sealed class QuotaStatusUpdateSchemeValidator : AbstractValidator<QuotaStatusUpdateScheme>
{
    public QuotaStatusUpdateSchemeValidator()
    {
        RuleFor(quota => quota.Status)
            .IsInEnum()
            .WithMessage("status must be a valid quota status.");
    }
}
