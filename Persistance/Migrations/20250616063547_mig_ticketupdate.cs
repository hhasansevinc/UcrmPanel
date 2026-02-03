using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_ticketupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MemberNumber",
                table: "Tickets",
                newName: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_MemberId",
                table: "Tickets",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_CreatedDistributorId",
                table: "Members",
                column: "CreatedDistributorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Distributors_CreatedDistributorId",
                table: "Members",
                column: "CreatedDistributorId",
                principalTable: "Distributors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Members_MemberId",
                table: "Tickets",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Distributors_CreatedDistributorId",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Members_MemberId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_MemberId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Members_CreatedDistributorId",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Tickets",
                newName: "MemberNumber");
        }
    }
}
