namespace Apta.WebUI.Concepts;

public static class AssetsExtension
{
    public static string ToLabel(this Assets asset) => asset switch
    {
        Assets.RealEstate => "Imóvel",
        Assets.LightVehicle => "Veículo leve",
        Assets.HeavyVehicle => "Veículo pesado",
        Assets.Motorcycle => "Motocicleta",
        Assets.DurableGoods => "Bens duráveis",
        Assets.Services => "Serviços",
        _ => asset.ToString()
    };
}
