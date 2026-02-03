using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_updateLicenceSale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HashData",
                table: "LicenceSales",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "LicenceSaleStep",
                table: "LicenceSales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MerchantOrderId",
                table: "LicenceSales",
                type: "nvarchar(100)",
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HashData",
                table: "LicenceSales");

            migrationBuilder.DropColumn(
                name: "LicenceSaleStep",
                table: "LicenceSales");

            migrationBuilder.DropColumn(
                name: "MerchantOrderId",
                table: "LicenceSales");
        }
    }
}
