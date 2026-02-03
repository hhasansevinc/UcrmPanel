using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_updateDistributor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Adress",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "Distributors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DistributorTitle",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DistrictId",
                table: "Distributors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEInvoicePayer",
                table: "Distributors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PostCode",
                table: "Distributors",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adress",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "DistributorTitle",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "IsEInvoicePayer",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Distributors");

            migrationBuilder.DropColumn(
                name: "PostCode",
                table: "Distributors");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Distributors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
