using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAdministrationIdToMailBox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox");

            migrationBuilder.AddColumn<int>(
                name: "AdministrationId",
                table: "MailBox",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MailBox_UserId_AdministrationId_Type_Status",
                table: "MailBox",
                columns: new[] { "UserId", "AdministrationId", "Type", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MailBox_UserId_AdministrationId_Type_Status",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "AdministrationId",
                table: "MailBox");

            migrationBuilder.CreateIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox",
                column: "UserId");
        }
    }
}
