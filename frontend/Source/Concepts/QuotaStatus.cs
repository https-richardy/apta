namespace Apta.WebUI.Concepts;

public enum QuotaStatus
{
    [Display(Name = "Aguardando contemplação", Description = "Cota ativa aguardando contemplação por sorteio ou lance.")]
    AwaitingContemplation,

    [Display(Name = "Contemplada", Description = "Cota contemplada, com a carta de crédito liberada.")]
    Contemplated,

    [Display(Name = "Carta utilizada", Description = "Carta de crédito já utilizada na aquisição do bem.")]
    CreditUsed,

    [Display(Name = "Encerrada", Description = "Cota encerrada, sem acompanhamento na carteira.")]
    Closed
}
