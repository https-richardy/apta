namespace Apta.WebUI.Validators;

public sealed class QuotaCreationValidator : AbstractValidator<QuotaCreationScheme>
{
    public QuotaCreationValidator()
    {
        RuleFor(quota => quota.Group)
            .NotEmpty()
            .WithMessage("Informe o grupo atribuído pela administradora.")
            .MaximumLength(50)
            .WithMessage("O grupo deve ter no máximo 50 caracteres.");

        RuleFor(quota => quota.Number)
            .NotEmpty()
            .WithMessage("Informe o número da cota no grupo.")
            .MaximumLength(50)
            .WithMessage("O número da cota deve ter no máximo 50 caracteres.");

        RuleFor(quota => quota.FirstDueDate)
            .NotNull()
            .WithMessage("Informe o primeiro vencimento da parcela.");
    }
}
