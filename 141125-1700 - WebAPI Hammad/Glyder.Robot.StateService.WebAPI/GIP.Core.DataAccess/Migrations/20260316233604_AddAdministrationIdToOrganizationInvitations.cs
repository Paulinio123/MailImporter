using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAdministrationIdToOrganizationInvitations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdministrationId",
                table: "OrganizationInvitations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationInvitations_OrganizationId_AdministrationId_Status_CreatedAt",
                table: "OrganizationInvitations",
                columns: new[] { "OrganizationId", "AdministrationId", "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OrganizationInvitations_OrganizationId_AdministrationId_Status_CreatedAt",
                table: "OrganizationInvitations");

            migrationBuilder.DropColumn(
                name: "AdministrationId",
                table: "OrganizationInvitations");
        }
    }
}
