namespace Apta.WebUI.Concepts;

[Flags]
public enum Bids
{
    [Display(Name = "Nenhum", Description = "Nenhuma modalidade de lance selecionada.")]
    None = 0,

    [Display(Name = "Livre", Description = "Lance de valor livre definido pelo consorciado.")]
    Free = 1,

    [Display(Name = "Fixo", Description = "Lance de percentual fixo definido pela administradora.")]
    Fixed = 2,

    [Display(Name = "Embutido", Description = "Parte da própria carta de crédito usada como lance.")]
    Embedded = 4
}
