namespace Apta.Application.Validators.Quotas;

public sealed class QuotaCreationSchemeValidator : AbstractValidator<QuotaCreationScheme>
{
    public QuotaCreationSchemeValidator()
    {
        RuleFor(quota => quota.ProposalId)
            .NotEmpty()
            .WithMessage("proposal identifier is required.")
            .MaximumLength(80)
            .WithMessage("proposal identifier is invalid.")
            .Matches(@"^proposal_[A-Za-z0-9]+$")
            .WithMessage("proposal identifier format is invalid.");

        RuleFor(quota => quota.Group)
            .NotEmpty()
            .WithMessage("quota group is required.")
            .MaximumLength(50)
            .WithMessage("quota group must be at most 50 characters long.");

        RuleFor(quota => quota.Number)
            .NotEmpty()
            .WithMessage("quota number is required.")
            .MaximumLength(50)
            .WithMessage("quota number must be at most 50 characters long.");

        RuleFor(quota => quota.FirstDueDate)
            .NotEqual(default(DateOnly))
            .WithMessage("first due date is required.");
    }
}
