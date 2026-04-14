using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveInvoiceAttachmentForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the foreign key constraint if it exists
            // AttachmentId can reference either AttachmentEntity (Gmail) or OutlookAttachmentEntity (Outlook)
            // We cannot use a foreign key constraint since it references different tables based on EmailType
            // This migration is safe to run even if the constraint was never created or already dropped
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 
                    FROM sys.foreign_keys 
                    WHERE name = 'FK_Invoices_Attachments_AttachmentId'
                    AND parent_object_id = OBJECT_ID('Invoices')
                )
                BEGIN
                    ALTER TABLE [Invoices] DROP CONSTRAINT [FK_Invoices_Attachments_AttachmentId];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Re-add the foreign key constraint if migration needs to be rolled back
            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Attachments_AttachmentId",
                table: "Invoices",
                column: "AttachmentId",
                principalTable: "Attachments",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
