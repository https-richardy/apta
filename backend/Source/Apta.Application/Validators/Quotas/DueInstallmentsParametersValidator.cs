namespace Apta.Application.Validators.Quotas;

public sealed class DueInstallmentsParametersValidator : AbstractValidator<DueInstallmentsParameters>
{
    public DueInstallmentsParametersValidator()
    {
        RuleFor(parameters => parameters.Days)
            .GreaterThanOrEqualTo(0)
            .WithMessage("days must be greater than or equal to 0.")
            .LessThanOrEqualTo(90)
            .WithMessage("days must be less than or equal to 90.");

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
