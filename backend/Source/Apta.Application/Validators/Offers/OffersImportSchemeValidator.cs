namespace Apta.Application.Validators.Offers;

public sealed class OffersImportSchemeValidator : AbstractValidator<OffersImportScheme>
{
    public OffersImportSchemeValidator()
    {
        RuleFor(import => import.AdministratorId)
            .NotEmpty()
            .WithMessage("administrator identifier is required.")
            .Matches(@"^administrator_[A-Za-z0-9]+$")
            .WithMessage("administrator identifier format is invalid.");

        RuleFor(import => import.File)
            .NotNull()
            .WithMessage("file is required.");

        RuleFor(import => import.File.FileName)
            .NotEmpty()
            .WithMessage("file name is required.")
            .Must(fileName => fileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            .WithMessage("file must be a csv.")
            .When(import => import.File is not null);

        RuleFor(import => import.File.Stream)
            .NotNull()
            .WithMessage("file content is required.")
            .When(import => import.File is not null);
    }
}
