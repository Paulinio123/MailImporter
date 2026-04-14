using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ResolveAttachmentIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the foreign key constraint if it exists (safe check)
            // This migration may run after RemoveInvoiceAttachmentForeignKey, so the constraint might already be gone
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

            // Note: We're NOT re-adding the foreign key constraint because:
            // 1. AttachmentId can reference either AttachmentEntity (Gmail) or OutlookAttachmentEntity (Outlook)
            // 2. We cannot use a foreign key constraint since it references different tables based on EmailType
            // The original intent of this migration was to change the delete action, but we're removing the FK entirely instead
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback: Re-add the foreign key constraint if needed
            // Note: This may not be necessary since we're removing the FK entirely
            // Only add it back if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1 
                    FROM sys.foreign_keys 
                    WHERE name = 'FK_Invoices_Attachments_AttachmentId'
                    AND parent_object_id = OBJECT_ID('Invoices')
                )
                BEGIN
                    ALTER TABLE [Invoices] 
                    ADD CONSTRAINT [FK_Invoices_Attachments_AttachmentId]
                    FOREIGN KEY ([AttachmentId]) 
                    REFERENCES [Attachments] ([Id]);
                END
            ");
        }
    }
}
