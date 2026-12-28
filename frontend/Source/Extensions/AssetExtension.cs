namespace Apta.WebUI.Extensions;

public static class AssetExtension
{
    public static string ToAccentColor(this Assets asset) => asset switch
    {
        Assets.RealEstate => "#0f6cbd",
        Assets.LightVehicle => "#107c10",
        Assets.HeavyVehicle => "#0e7490",
        Assets.Motorcycle => "#ca8a00",
        Assets.DurableGoods => "#8764b8",
        Assets.Services => "#c239b3",

        _ => "#0f6cbd"
    };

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
