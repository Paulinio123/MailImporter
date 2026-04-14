using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddReceivedDateTimeToEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedDateTime",
                table: "Emails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceivedDateTime",
                table: "Emails");
        }
    }
}
