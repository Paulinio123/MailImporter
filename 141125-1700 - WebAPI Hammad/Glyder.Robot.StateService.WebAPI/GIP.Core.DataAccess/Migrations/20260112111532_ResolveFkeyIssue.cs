using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ResolveFkeyIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Emails_EmailId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_EmailId",
                table: "Invoices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Invoices_EmailId",
                table: "Invoices",
                column: "EmailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Emails_EmailId",
                table: "Invoices",
                column: "EmailId",
                principalTable: "Emails",
                principalColumn: "Id");
        }
    }
}
