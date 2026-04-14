using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyInvoiceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop columns that exist in the database (from AddInvoiceTable migration)
            // Only drop columns that were actually created, not ones from unapplied migrations
            
            // Check and drop columns using SQL to avoid errors if they don't exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'SenderName')
                    ALTER TABLE [Invoices] DROP COLUMN [SenderName];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'SenderEmail')
                    ALTER TABLE [Invoices] DROP COLUMN [SenderEmail];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'SenderAddress')
                    ALTER TABLE [Invoices] DROP COLUMN [SenderAddress];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'SenderPhone')
                    ALTER TABLE [Invoices] DROP COLUMN [SenderPhone];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'SenderTaxId')
                    ALTER TABLE [Invoices] DROP COLUMN [SenderTaxId];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ReceiverName')
                    ALTER TABLE [Invoices] DROP COLUMN [ReceiverName];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ReceiverEmail')
                    ALTER TABLE [Invoices] DROP COLUMN [ReceiverEmail];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ReceiverAddress')
                    ALTER TABLE [Invoices] DROP COLUMN [ReceiverAddress];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ReceiverPhone')
                    ALTER TABLE [Invoices] DROP COLUMN [ReceiverPhone];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ReceiverTaxId')
                    ALTER TABLE [Invoices] DROP COLUMN [ReceiverTaxId];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'InvoiceNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [InvoiceNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'InvoiceDate')
                    ALTER TABLE [Invoices] DROP COLUMN [InvoiceDate];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'DueDate')
                    ALTER TABLE [Invoices] DROP COLUMN [DueDate];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'TotalAmount')
                    ALTER TABLE [Invoices] DROP COLUMN [TotalAmount];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'Currency')
                    ALTER TABLE [Invoices] DROP COLUMN [Currency];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'Status')
                    ALTER TABLE [Invoices] DROP COLUMN [Status];
            ");
            
            // Drop columns from AddHeaderInfoFieldsToInvoice migration (if they exist)
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'BankNumberIban')
                    ALTER TABLE [Invoices] DROP COLUMN [BankNumberIban];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ChamberOfCommerceNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [ChamberOfCommerceNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'DeliveryDate')
                    ALTER TABLE [Invoices] DROP COLUMN [DeliveryDate];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'DocumentNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [DocumentNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'OrderConfirmationNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [OrderConfirmationNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'ProjectNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [ProjectNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'PurchaseOrderNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [PurchaseOrderNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'TotalExcludingTax')
                    ALTER TABLE [Invoices] DROP COLUMN [TotalExcludingTax];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'TotalTaxAmount')
                    ALTER TABLE [Invoices] DROP COLUMN [TotalTaxAmount];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'VatAmountsJson')
                    ALTER TABLE [Invoices] DROP COLUMN [VatAmountsJson];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'VatNumber')
                    ALTER TABLE [Invoices] DROP COLUMN [VatNumber];
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'VatPercentages')
                    ALTER TABLE [Invoices] DROP COLUMN [VatPercentages];
            ");
            
            // Add HeaderInfoJson column if it doesn't exist
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Invoices') AND name = 'HeaderInfoJson')
                    ALTER TABLE [Invoices] ADD [HeaderInfoJson] nvarchar(max) NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Re-add columns if migration needs to be rolled back
            migrationBuilder.AddColumn<string>(
                name: "BankNumberIban",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChamberOfCommerceNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDate",
                table: "Invoices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Invoices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvoiceDate",
                table: "Invoices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderConfirmationNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseOrderNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverAddress",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverEmail",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverName",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverPhone",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverTaxId",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenderAddress",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenderEmail",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenderName",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenderPhone",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenderTaxId",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "pending");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalExcludingTax",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalTaxAmount",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VatAmountsJson",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VatNumber",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VatPercentages",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
