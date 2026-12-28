namespace Apta.WebUI.Extensions;

public static class AssetExtension
{
    public static Icon ToIcon(this Assets asset) => asset switch
    {
        Assets.RealEstate => new Size20.Building(),
        Assets.LightVehicle => new Size20.VehicleCar(),
        Assets.HeavyVehicle => new Size20.VehicleTruck(),
        Assets.Motorcycle => new Size20.VehicleMotorcycle(),
        Assets.DurableGoods => new Size20.Couch(),
        Assets.Services => new Size20.PersonHeart(),

        _ => new Size20.Building()
    };
}
