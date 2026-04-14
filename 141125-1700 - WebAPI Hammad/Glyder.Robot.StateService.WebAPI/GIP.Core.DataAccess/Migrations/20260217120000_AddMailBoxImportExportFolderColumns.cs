using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddMailBoxImportExportFolderColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImportFolderId",
                table: "MailBox",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImportFolderIds",
                table: "MailBox",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessedFolderId",
                table: "MailBox",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExportFolderId",
                table: "MailBox",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ImportFolderId", table: "MailBox");
            migrationBuilder.DropColumn(name: "ImportFolderIds", table: "MailBox");
            migrationBuilder.DropColumn(name: "ProcessedFolderId", table: "MailBox");
            migrationBuilder.DropColumn(name: "ExportFolderId", table: "MailBox");
        }
    }
}
