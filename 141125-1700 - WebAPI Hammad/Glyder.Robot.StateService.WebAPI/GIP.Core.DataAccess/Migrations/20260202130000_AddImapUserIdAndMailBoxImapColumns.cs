using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddImapUserIdAndMailBoxImapColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ImapEmails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImapHost",
                table: "MailBox",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ImapPort",
                table: "MailBox",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImapUsername",
                table: "MailBox",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImapPassword",
                table: "MailBox",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "UserId", table: "ImapEmails");
            migrationBuilder.DropColumn(name: "ImapHost", table: "MailBox");
            migrationBuilder.DropColumn(name: "ImapPort", table: "MailBox");
            migrationBuilder.DropColumn(name: "ImapUsername", table: "MailBox");
            migrationBuilder.DropColumn(name: "ImapPassword", table: "MailBox");
        }
    }
}
