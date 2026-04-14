using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddHeaderInfoFieldsToInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<string>(
                name: "HeaderInfoJson",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankNumberIban",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ChamberOfCommerceNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "DeliveryDate",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "HeaderInfoJson",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "OrderConfirmationNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ProjectNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "TotalExcludingTax",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "TotalTaxAmount",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "VatAmountsJson",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "VatNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "VatPercentages",
                table: "Invoices");
        }
    }
}
