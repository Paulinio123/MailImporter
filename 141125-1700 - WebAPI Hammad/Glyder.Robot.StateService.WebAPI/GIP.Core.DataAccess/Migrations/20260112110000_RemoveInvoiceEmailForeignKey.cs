using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveInvoiceEmailForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the foreign key constraint if it exists
            // EmailId can reference either EmailEntity (Gmail) or OutlookEmailEntity (Outlook)
            // We cannot use a foreign key constraint since it references different tables based on EmailType
            // This migration is safe to run even if the constraint was never created or already dropped
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 
                    FROM sys.foreign_keys 
                    WHERE name = 'FK_Invoices_Emails_EmailId'
                    AND parent_object_id = OBJECT_ID('Invoices')
                )
                BEGIN
                    ALTER TABLE [Invoices] DROP CONSTRAINT [FK_Invoices_Emails_EmailId];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Re-add the foreign key constraint if migration needs to be rolled back
            // Note: This may not be necessary since we're removing the FK entirely
            // Only add it back if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1 
                    FROM sys.foreign_keys 
                    WHERE name = 'FK_Invoices_Emails_EmailId'
                    AND parent_object_id = OBJECT_ID('Invoices')
                )
                BEGIN
                    ALTER TABLE [Invoices] 
                    ADD CONSTRAINT [FK_Invoices_Emails_EmailId]
                    FOREIGN KEY ([EmailId]) 
                    REFERENCES [Emails] ([Id]);
                END
            ");
        }
    }
}
