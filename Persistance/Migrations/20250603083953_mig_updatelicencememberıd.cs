using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_updatelicencememberıd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "LicenceSales");

            migrationBuilder.AddColumn<int>(
                name: "MemberId",
                table: "LicenceKeys",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "LicenceKeys");

            migrationBuilder.AddColumn<int>(
                name: "MemberId",
                table: "LicenceSales",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
