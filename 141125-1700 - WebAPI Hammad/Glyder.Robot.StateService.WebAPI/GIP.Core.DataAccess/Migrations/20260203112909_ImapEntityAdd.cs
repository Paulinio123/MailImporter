using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ImapEntityAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImapHost",
                table: "MailBox",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImapPassword",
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

            migrationBuilder.CreateTable(
                name: "ImapEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    From = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FolderType = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MailboxEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImapEmails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImapAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Size = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImapEmailEntityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImapAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImapAttachments_ImapEmails_ImapEmailEntityId",
                        column: x => x.ImapEmailEntityId,
                        principalTable: "ImapEmails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImapAttachments_ImapEmailEntityId",
                table: "ImapAttachments",
                column: "ImapEmailEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ImapEmails_MessageId_FolderType",
                table: "ImapEmails",
                columns: new[] { "MessageId", "FolderType" },
                unique: true,
                filter: "[MessageId] IS NOT NULL AND [FolderType] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImapAttachments");

            migrationBuilder.DropTable(
                name: "ImapEmails");

            migrationBuilder.DropColumn(
                name: "ImapHost",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "ImapPassword",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "ImapPort",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "ImapUsername",
                table: "MailBox");
        }
    }
}
