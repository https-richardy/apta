namespace Apta.WebUI.Concepts;

public enum AssemblyResult
{
    [Display(Name = "Não contemplada", Description = "A cota não contemplou nesta assembleia.")]
    NotContemplated,

    [Display(Name = "Contemplada por sorteio", Description = "A cota contemplou pelo sorteio da assembleia.")]
    ContemplatedByDraw,

    [Display(Name = "Contemplada por lance", Description = "A cota contemplou pelo lance ofertado na assembleia.")]
    ContemplatedByBid
}
