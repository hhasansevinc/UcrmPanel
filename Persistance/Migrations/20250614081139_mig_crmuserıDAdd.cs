using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_crmuserıDAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "LicenceKeyId",
            //    table: "LicenceSales");

            //migrationBuilder.AddColumn<string>(
            //    name: "InvoiceNumber",
            //    table: "LicenceSales",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<int>(
            //    name: "SaleId",
            //    table: "LicenceKeys",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CrmUserId",
                table: "BasketItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "InvoiceNumber",
            //    table: "LicenceSales");

            //migrationBuilder.DropColumn(
            //    name: "SaleId",
            //    table: "LicenceKeys");

            migrationBuilder.DropColumn(
                name: "CrmUserId",
                table: "BasketItems");

            //migrationBuilder.AddColumn<int>(
            //    name: "LicenceKeyId",
            //    table: "LicenceSales",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);
        }
    }
}
