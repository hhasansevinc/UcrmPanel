using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_updateapprole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "AspNetRoles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_LicenceKeys_LicenceId",
                table: "LicenceKeys",
                column: "LicenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_LicenceKeys_Licences_LicenceId",
                table: "LicenceKeys",
                column: "LicenceId",
                principalTable: "Licences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LicenceKeys_Licences_LicenceId",
                table: "LicenceKeys");

            migrationBuilder.DropIndex(
                name: "IX_LicenceKeys_LicenceId",
                table: "LicenceKeys");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "AspNetRoles");
        }
    }
}
