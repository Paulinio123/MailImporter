using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ConsolidateAdministrationsIntoOrganizationalSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OrganizationalSettings_OrganizationId",
                table: "OrganizationalSettings");

            migrationBuilder.AddColumn<int>(
                name: "ActiveAdministrationId",
                table: "ScansysUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "OrganizationalSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "OrganizationalSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "OrganizationalSettings",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "Company Administrator");

            migrationBuilder.CreateIndex(
                name: "IX_ScansysUsers_ActiveAdministrationId",
                table: "ScansysUsers",
                column: "ActiveAdministrationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalSettings_OrganizationId_IsPrimary",
                table: "OrganizationalSettings",
                columns: new[] { "OrganizationId", "IsPrimary" },
                unique: true,
                filter: "[IsPrimary] = 1 AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalSettings_OrganizationId_Name",
                table: "OrganizationalSettings",
                columns: new[] { "OrganizationId", "Name" });

            migrationBuilder.Sql(@"
UPDATE [OrganizationalSettings]
SET
    [Name] = CASE
        WHEN LTRIM(RTRIM(ISNULL([AdministrationNumber], ''))) = '' THEN
            CASE WHEN LTRIM(RTRIM(ISNULL([CompanyName], ''))) = '' THEN 'Company Administrator' ELSE [CompanyName] END
        ELSE [AdministrationNumber]
    END,
    [IsPrimary] = 1
WHERE [DeletedAt] IS NULL;

IF OBJECT_ID(N'[dbo].[Administrations]', N'U') IS NOT NULL
BEGIN
    INSERT INTO [OrganizationalSettings]
    (
        [OrganizationId], [Name], [IsPrimary], [CreatedByUserId],
        [CompanyName], [AdministrationNumber], [PhoneNumber], [EmailAddress], [Website],
        [ContactPersonName], [ContactPersonEmail], [ContactPersonPhone],
        [StreetAndNumber], [PostalCode], [City], [Country],
        [ChamberOfCommerceNumber], [VatNumber], [Iban], [GAccount], [GlnNumber], [OinOrOino],
        [CreatedAt], [UpdatedAt], [DeletedAt], [Status]
    )
    SELECT
        a.[OrganizationId],
        a.[Name],
        0,
        a.[CreatedByUserId],
        a.[CompanyName], a.[AdministrationNumber], a.[PhoneNumber], a.[EmailAddress], a.[Website],
        a.[ContactPersonName], a.[ContactPersonEmail], a.[ContactPersonPhone],
        a.[StreetAndNumber], a.[PostalCode], a.[City], a.[Country],
        a.[ChamberOfCommerceNumber], a.[VatNumber], a.[Iban], a.[GAccount], a.[GlnNumber], a.[OinOrOino],
        a.[CreatedAt], a.[UpdatedAt], a.[DeletedAt], a.[Status]
    FROM [Administrations] a
    WHERE NOT EXISTS (
        SELECT 1
        FROM [OrganizationalSettings] os
        WHERE os.[OrganizationId] = a.[OrganizationId]
          AND os.[Name] = a.[Name]
          AND os.[DeletedAt] IS NULL
    );
END

UPDATE u
SET [ActiveAdministrationId] = selected.[Id]
FROM [ScansysUsers] u
OUTER APPLY (
    SELECT TOP 1 os.[Id]
    FROM [OrganizationalSettings] os
    WHERE os.[OrganizationId] = u.[OrganizationId]
      AND os.[DeletedAt] IS NULL
    ORDER BY os.[IsPrimary] DESC, os.[Id]
) selected
WHERE u.[OrganizationId] IS NOT NULL;

IF OBJECT_ID(N'[dbo].[Administrations]', N'U') IS NOT NULL
BEGIN
    DROP TABLE [Administrations];
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ScansysUsers_ActiveAdministrationId",
                table: "ScansysUsers");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalSettings_OrganizationId_IsPrimary",
                table: "OrganizationalSettings");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalSettings_OrganizationId_Name",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "ActiveAdministrationId",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "OrganizationalSettings");

            migrationBuilder.CreateTable(
                name: "Administrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdministrationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChamberOfCommerceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContactPersonEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ContactPersonName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ContactPersonPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    GAccount = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GlnNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Iban = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    OinOrOino = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StreetAndNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VatNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administrations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalSettings_OrganizationId",
                table: "OrganizationalSettings",
                column: "OrganizationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Administrations_OrganizationId_Name",
                table: "Administrations",
                columns: new[] { "OrganizationId", "Name" },
                unique: true);
        }
    }
}
