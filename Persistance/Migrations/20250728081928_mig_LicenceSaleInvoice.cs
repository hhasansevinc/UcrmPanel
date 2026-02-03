using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_LicenceSaleInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LicenceSales_InvoiceId",
                table: "LicenceSales",
                column: "InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_LicenceSales_InvoiceInfos_InvoiceId",
                table: "LicenceSales",
                column: "InvoiceId",
                principalTable: "InvoiceInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LicenceSales_InvoiceInfos_InvoiceId",
                table: "LicenceSales");

            migrationBuilder.DropIndex(
                name: "IX_LicenceSales_InvoiceId",
                table: "LicenceSales");
        }
    }
}
