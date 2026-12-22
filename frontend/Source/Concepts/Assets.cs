namespace Apta.WebUI.Concepts;

public enum Assets
{
    [Display(Name = "Imóvel", Description = "Imóvel residencial ou comercial objeto do consórcio.")]
    RealEstate,

    [Display(Name = "Veículo leve", Description = "Carro de passeio ou utilitário leve objeto do consórcio.")]
    LightVehicle,

    [Display(Name = "Veículo pesado", Description = "Caminhão, ônibus ou máquina pesada objeto do consórcio.")]
    HeavyVehicle,

    [Display(Name = "Motocicleta", Description = "Motocicleta ou motoneta objeto do consórcio.")]
    Motorcycle,

    [Display(Name = "Bens duráveis", Description = "Eletroeletrônicos, móveis e outros bens duráveis objeto do consórcio.")]
    DurableGoods,

    [Display(Name = "Serviços", Description = "Serviços como viagens, festas, saúde e educação objeto do consórcio.")]
    Services
}
