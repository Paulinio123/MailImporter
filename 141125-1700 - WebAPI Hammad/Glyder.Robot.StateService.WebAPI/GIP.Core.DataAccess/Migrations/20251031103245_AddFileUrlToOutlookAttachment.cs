using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddFileUrlToOutlookAttachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OutlookEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    From = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceivedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MessageId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutlookEmails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutlookAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Base64Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false),
                    OutlookEmailEntityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutlookAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutlookAttachments_OutlookEmails_OutlookEmailEntityId",
                        column: x => x.OutlookEmailEntityId,
                        principalTable: "OutlookEmails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OutlookAttachments_OutlookEmailEntityId",
                table: "OutlookAttachments",
                column: "OutlookEmailEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_OutlookEmails_MessageId",
                table: "OutlookEmails",
                column: "MessageId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OutlookAttachments");

            migrationBuilder.DropTable(
                name: "OutlookEmails");
        }
    }
}
