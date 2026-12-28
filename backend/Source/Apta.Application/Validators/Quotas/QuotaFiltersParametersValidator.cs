namespace Apta.Application.Validators.Quotas;

public sealed class QuotaFiltersParametersValidator : AbstractValidator<QuotaFiltersParameters>
{
    public QuotaFiltersParametersValidator()
    {
        RuleFor(parameters => parameters.Id)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("quota identifier is invalid.")
            .Matches(@"^quota_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("quota identifier format is invalid.");

        RuleFor(parameters => parameters.ProposalId)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.ProposalId))
            .WithMessage("proposal identifier is invalid.")
            .Matches(@"^proposal_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.ProposalId))
            .WithMessage("proposal identifier format is invalid.");

        RuleFor(parameters => parameters.Status)
            .IsInEnum()
            .When(parameters => parameters.Status.HasValue)
            .WithMessage("status must be a valid quota status.");

        RuleFor(parameters => parameters.By)
            .MaximumLength(100)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.By))
            .WithMessage("sort field must be at most 100 characters long.");

        RuleFor(parameters => parameters.Order)
            .MaximumLength(100)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Order))
            .WithMessage("sort direction must be at most 100 characters long.")
            .Must(order => string.IsNullOrWhiteSpace(order) || new[] { SortDirection.Ascending.ToString(), SortDirection.Descending.ToString() }.Contains(order, StringComparer.OrdinalIgnoreCase))
            .WithMessage("sort direction must be either 'Ascending' or 'Descending'.");

        RuleFor(parameters => parameters.Page)
            .GreaterThan(0)
            .WithMessage("page must be greater than 0.");

        RuleFor(parameters => parameters.PageSize)
            .GreaterThan(0)
            .WithMessage("page size must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("page size must be less than or equal to 100.");
    }
}
