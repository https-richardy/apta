namespace Apta.Application.Validators.Proposals;

public sealed class ProposalFiltersParametersValidator : AbstractValidator<ProposalFiltersParameters>
{
    public ProposalFiltersParametersValidator()
    {
        RuleFor(parameters => parameters.Id)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("proposal identifier is invalid.")
            .Matches(@"^proposal_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("proposal identifier format is invalid.");

        RuleFor(parameters => parameters.CustomerId)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.CustomerId))
            .WithMessage("customer identifier is invalid.")
            .Matches(@"^customer_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.CustomerId))
            .WithMessage("customer identifier format is invalid.");

        RuleFor(parameters => parameters.AdministratorId)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.AdministratorId))
            .WithMessage("administrator identifier is invalid.")
            .Matches(@"^administrator_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.AdministratorId))
            .WithMessage("administrator identifier format is invalid.");

        RuleFor(parameters => parameters.Stage)
            .IsInEnum()
            .When(parameters => parameters.Stage.HasValue)
            .WithMessage("stage must be a valid stage.");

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
