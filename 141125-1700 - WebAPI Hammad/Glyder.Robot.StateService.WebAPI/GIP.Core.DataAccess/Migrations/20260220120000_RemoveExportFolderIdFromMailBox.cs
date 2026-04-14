using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExportFolderIdFromMailBox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExportFolderId",
                table: "MailBox");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExportFolderId",
                table: "MailBox",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
