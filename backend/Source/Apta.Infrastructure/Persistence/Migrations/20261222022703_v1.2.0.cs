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
            migrationBuilder.DropIndex(
                name: "IX_Offers_AssetType",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "AssetType",
                table: "Offers",
                newName: "Bids");

            migrationBuilder.AddColumn<string>(
                name: "Asset",
                table: "Offers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Asset",
                table: "Offers",
                column: "Asset");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offers_Asset",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "Asset",
                table: "Offers");

            migrationBuilder.RenameColumn(
                name: "Bids",
                table: "Offers",
                newName: "AssetType");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_AssetType",
                table: "Offers",
                column: "AssetType");
        }
    }
}
