namespace Apta.Application.Validators.Offers;

public sealed class OfferFiltersParametersValidator : AbstractValidator<OfferFiltersParameters>
{
    public OfferFiltersParametersValidator()
    {
        RuleFor(parameters => parameters.Id)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("offer identifier is invalid.")
            .Matches(@"^offer_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.Id))
            .WithMessage("offer identifier format is invalid.");

        RuleFor(parameters => parameters.AdministratorId)
            .MaximumLength(80)
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.AdministratorId))
            .WithMessage("administrator identifier is invalid.")
            .Matches(@"^administrator_[A-Za-z0-9]+$")
            .When(parameters => !string.IsNullOrWhiteSpace(parameters.AdministratorId))
            .WithMessage("administrator identifier format is invalid.");

        RuleFor(parameters => parameters.Assets)
            .IsInEnum()
            .When(parameters => parameters.Assets.HasValue)
            .WithMessage("assets must be a valid asset segment.");

        RuleFor(parameters => parameters.Bids)
            .Must(bids => bids is null || (bids.Value != Bids.None && (bids.Value & ~(Bids.Free | Bids.Fixed | Bids.Embedded)) == 0))
            .WithMessage("bids must contain at least one valid bidding modality.");

        RuleFor(parameters => parameters.CreditAmount)
            .GreaterThanOrEqualTo(0)
            .When(parameters => parameters.CreditAmount.HasValue)
            .WithMessage("credit amount must be greater than or equal to 0.");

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
