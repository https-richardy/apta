namespace Apta.Application.Validators.Offers;

public sealed class OfferCreationSchemeValidator : AbstractValidator<OfferCreationScheme>
{
    public OfferCreationSchemeValidator()
    {
        RuleFor(offer => offer.AdministratorId)
            .NotEmpty()
            .WithMessage("administrator identifier is required.")
            .Matches(@"^administrator_[A-Za-z0-9]+$")
            .WithMessage("administrator identifier format is invalid.");

        RuleFor(offer => offer.Assets)
            .IsInEnum()
            .WithMessage("assets must be a valid asset segment.");

        RuleFor(offer => offer.Bids)
            .Must(bids => bids != Bids.None && (bids & ~(Bids.Free | Bids.Fixed | Bids.Embedded)) == 0)
            .WithMessage("bids must contain at least one valid bidding modality.");

        RuleFor(offer => offer.Description)
            .MaximumLength(500)
            .WithMessage("description must be at most 500 characters long.");

        RuleFor(offer => offer.TermInMonths)
            .GreaterThan(0)
            .WithMessage("term in months must be greater than 0.")
            .LessThanOrEqualTo(600)
            .WithMessage("term in months must be less than or equal to 600.");

        RuleFor(offer => offer.MinimumCreditAmount)
            .GreaterThan(0)
            .WithMessage("minimum credit amount must be greater than 0.");

        RuleFor(offer => offer.MaximumCreditAmount)
            .GreaterThan(0)
            .WithMessage("maximum credit amount must be greater than 0.")
            .GreaterThanOrEqualTo(offer => offer.MinimumCreditAmount)
            .WithMessage("maximum credit amount must be greater than or equal to the minimum credit amount.");

        RuleFor(offer => offer.AdministrationFeeRate)
            .InclusiveBetween(0, 100)
            .WithMessage("administration fee rate must be between 0 and 100.");

        RuleFor(offer => offer.AdvanceAdministrationFeeRate)
            .InclusiveBetween(0, 100)
            .WithMessage("advance administration fee rate must be between 0 and 100.")
            .LessThanOrEqualTo(offer => offer.AdministrationFeeRate)
            .WithMessage("advance administration fee rate must be less than or equal to the administration fee rate.");

        RuleFor(offer => offer.ReserveFundRate)
            .InclusiveBetween(0, 100)
            .WithMessage("reserve fund rate must be between 0 and 100.");

        RuleFor(offer => offer.InsuranceRate)
            .InclusiveBetween(0, 100)
            .WithMessage("insurance rate must be between 0 and 100.");

        RuleFor(offer => offer.CommissionRate)
            .InclusiveBetween(0, 100)
            .WithMessage("commission rate must be between 0 and 100.");
    }
}
