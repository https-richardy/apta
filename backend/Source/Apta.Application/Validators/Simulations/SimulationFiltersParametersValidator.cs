namespace Apta.Application.Validators.Simulations;

public sealed class SimulationFiltersParametersValidator : AbstractValidator<SimulationFiltersParameters>
{
    public SimulationFiltersParametersValidator()
    {
        RuleFor(parameters => parameters.Id)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("simulation identifier is invalid.")
            .Matches(@"^simulation_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("simulation identifier format is invalid.");

        RuleFor(parameters => parameters.CustomerId)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.CustomerId))
            .WithMessage("customer identifier is invalid.")
            .Matches(@"^customer_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.CustomerId))
            .WithMessage("customer identifier format is invalid.");

        RuleFor(parameters => parameters.Asset)
            .IsInEnum()
            .When(parameters => parameters.Asset.HasValue)
            .WithMessage("asset must be a valid asset segment.");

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
