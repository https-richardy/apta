using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class v120 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AssetType",
                table: "Offers",
                newName: "Assets");

            migrationBuilder.RenameIndex(
                name: "IX_Offers_AssetType",
                table: "Offers",
                newName: "IX_Offers_Assets");

            migrationBuilder.Sql(
                """
                UPDATE "Offers"
                SET "Assets" = CASE translate(lower(trim("Assets")), 'áàâãéèêíïóôõöúç', 'aaaaeeeiiioooouc')
                    WHEN 'realestate' THEN 'RealEstate'
                    WHEN 'real estate' THEN 'RealEstate'
                    WHEN 'imovel' THEN 'RealEstate'
                    WHEN 'imoveis' THEN 'RealEstate'
                    WHEN 'lightvehicle' THEN 'LightVehicle'
                    WHEN 'light vehicle' THEN 'LightVehicle'
                    WHEN 'vehicle' THEN 'LightVehicle'
                    WHEN 'veiculo' THEN 'LightVehicle'
                    WHEN 'veiculos' THEN 'LightVehicle'
                    WHEN 'veiculo leve' THEN 'LightVehicle'
                    WHEN 'carro' THEN 'LightVehicle'
                    WHEN 'automovel' THEN 'LightVehicle'
                    WHEN 'heavyvehicle' THEN 'HeavyVehicle'
                    WHEN 'heavy vehicle' THEN 'HeavyVehicle'
                    WHEN 'veiculo pesado' THEN 'HeavyVehicle'
                    WHEN 'caminhao' THEN 'HeavyVehicle'
                    WHEN 'truck' THEN 'HeavyVehicle'
                    WHEN 'motorcycle' THEN 'Motorcycle'
                    WHEN 'moto' THEN 'Motorcycle'
                    WHEN 'motocicleta' THEN 'Motorcycle'
                    WHEN 'durablegoods' THEN 'DurableGoods'
                    WHEN 'durable goods' THEN 'DurableGoods'
                    WHEN 'bens duraveis' THEN 'DurableGoods'
                    WHEN 'electronics' THEN 'DurableGoods'
                    WHEN 'eletroeletronicos' THEN 'DurableGoods'
                    WHEN 'eletro' THEN 'DurableGoods'
                    WHEN 'moveis' THEN 'DurableGoods'
                    WHEN 'services' THEN 'Services'
                    WHEN 'servicos' THEN 'Services'
                    WHEN 'servico' THEN 'Services'
                    ELSE "Assets"
                END;
                """);

            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM "Offers"
                        WHERE "Assets" NOT IN ('RealEstate', 'LightVehicle', 'HeavyVehicle', 'Motorcycle', 'DurableGoods', 'Services')
                    ) THEN
                        RAISE EXCEPTION 'offers with unmapped assets values must be corrected before applying v1.2.0';
                    END IF;
                END $$;
                """);

            migrationBuilder.AddColumn<string>(
                name: "Bids",
                table: "Offers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Free");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bids",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "Assets",
                table: "Offers",
                newName: "AssetType");

            migrationBuilder.RenameIndex(
                name: "IX_Offers_Assets",
                table: "Offers",
                newName: "IX_Offers_AssetType");
        }
    }
}
