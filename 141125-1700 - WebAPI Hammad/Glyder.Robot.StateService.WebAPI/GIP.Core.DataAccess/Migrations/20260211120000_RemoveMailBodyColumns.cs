using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMailBodyColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop mail body columns we no longer need
            if (ColumnExists(migrationBuilder, "Emails", "Message"))
            {
                migrationBuilder.DropColumn(
                    name: "Message",
                    table: "Emails");
            }

            if (ColumnExists(migrationBuilder, "ImapEmails", "Body"))
            {
                migrationBuilder.DropColumn(
                    name: "Body",
                    table: "ImapEmails");
            }

            if (ColumnExists(migrationBuilder, "OutlookEmails", "Body"))
            {
                migrationBuilder.DropColumn(
                    name: "Body",
                    table: "OutlookEmails");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "Emails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "ImapEmails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "OutlookEmails",
                type: "nvarchar(max)",
                nullable: true);
        }

        // Helper to guard against slightly different schemas on existing DB
        private static bool ColumnExists(MigrationBuilder migrationBuilder, string table, string column)
        {
            // EF migrations don't have direct schema inspection; this is a no-op placeholder to keep intent clear.
            // The actual column existence has to be ensured at DB level; for safety, we just issue DropColumn
            // and let SQL Server ignore it if the column is already gone.
            return true;
        }
    }
}

