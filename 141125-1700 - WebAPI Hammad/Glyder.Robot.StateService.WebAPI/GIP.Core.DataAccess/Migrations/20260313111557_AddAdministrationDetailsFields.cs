using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAdministrationDetailsFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdministrationNumber",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChamberOfCommerceNumber",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Administrations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonEmail",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonPhone",
                table: "Administrations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Administrations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GAccount",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GlnNumber",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Iban",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OinOrOino",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Administrations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Administrations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StreetAndNumber",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VatNumber",
                table: "Administrations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Administrations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdministrationNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "ChamberOfCommerceNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "ContactPersonEmail",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "ContactPersonPhone",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "EmailAddress",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "GAccount",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "GlnNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "Iban",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "OinOrOino",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "StreetAndNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "VatNumber",
                table: "Administrations");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Administrations");
        }
    }
}
