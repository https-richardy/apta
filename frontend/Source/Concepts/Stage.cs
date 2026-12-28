namespace Apta.WebUI.Concepts;

public enum Stage
{
    [Display(Name = "Em negociação", Description = "Proposta em negociação com o cliente.")]
    Negotiation,

    [Display(Name = "Digitação", Description = "Proposta submetida e lançada na administradora.")]
    Submission,

    [Display(Name = "Em análise", Description = "Proposta em análise pela administradora.")]
    Analysis,

    [Display(Name = "Aprovada", Description = "Proposta aprovada pela administradora.")]
    Approved,

    [Display(Name = "Formalizada", Description = "Proposta formalizada, com grupo e cota atribuídos.")]
    Formalized,

    [Display(Name = "Perdida", Description = "Proposta perdida, sem fechamento com o cliente.")]
    Lost,

    [Display(Name = "Recusada", Description = "Proposta de adesão recusada pela administradora.")]
    Refused
}
