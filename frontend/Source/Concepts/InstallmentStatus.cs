namespace Apta.WebUI.Concepts;

public enum InstallmentStatus
{
    [Display(Name = "Pendente", Description = "Parcela ainda não paga, dentro do vencimento.")]
    Pending,

    [Display(Name = "Paga", Description = "Parcela paga e confirmada pelo operador.")]
    Paid,

    [Display(Name = "Atrasada", Description = "Parcela pendente com vencimento passado.")]
    Overdue
}
