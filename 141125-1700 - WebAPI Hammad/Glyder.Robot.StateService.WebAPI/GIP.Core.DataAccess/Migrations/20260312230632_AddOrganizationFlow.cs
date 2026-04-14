using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationalSettings_ScansysUsers_UserId",
                table: "OrganizationalSettings");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalSettings_UserId",
                table: "OrganizationalSettings");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "ScansysUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationRole",
                table: "ScansysUsers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Administrator");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "ScansysUsers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Administrator");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "OrganizationalSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Administrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administrations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationInvitations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InviteeEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InvitationToken = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    InvitedByUserId = table.Column<int>(type: "int", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationInvitations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.Id);
                });

            migrationBuilder.Sql(@"
UPDATE [ScansysUsers]
SET [OrganizationId] = NEWID()
WHERE [OrganizationId] IS NULL;

UPDATE [ScansysUsers]
SET [OrganizationRole] = 'Administrator'
WHERE [OrganizationRole] IS NULL OR LTRIM(RTRIM([OrganizationRole])) = '';

UPDATE [ScansysUsers]
SET [Role] = 'Administrator'
WHERE [Role] IS NULL OR LTRIM(RTRIM([Role])) = '';

INSERT INTO [Organizations] ([Id], [Name], [CreatedByUserId], [CreatedAt], [UpdatedAt], [DeletedAt], [Status])
SELECT
    u.[OrganizationId],
    CASE WHEN LTRIM(RTRIM(ISNULL(u.[CompanyName], ''))) = '' THEN u.[Email] ELSE u.[CompanyName] END,
    u.[Id],
    SYSUTCDATETIME(),
    SYSUTCDATETIME(),
    NULL,
    'active'
FROM [ScansysUsers] u
WHERE u.[OrganizationId] IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM [Organizations] o
      WHERE o.[Id] = u.[OrganizationId]
  );

UPDATE os
SET os.[OrganizationId] = u.[OrganizationId]
FROM [OrganizationalSettings] os
INNER JOIN [ScansysUsers] u ON u.[Id] = os.[UserId];

IF EXISTS (SELECT 1 FROM [OrganizationalSettings] WHERE [OrganizationId] IS NULL)
    THROW 50001, 'Could not map all OrganizationalSettings rows to OrganizationId.', 1;
");

            migrationBuilder.AlterColumn<Guid>(
                name: "OrganizationId",
                table: "OrganizationalSettings",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "OrganizationalSettings");

            migrationBuilder.CreateIndex(
                name: "IX_ScansysUsers_OrganizationId",
                table: "ScansysUsers",
                column: "OrganizationId");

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

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationInvitations_InvitationToken",
                table: "OrganizationInvitations",
                column: "InvitationToken",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationalSettings_Organizations_OrganizationId",
                table: "OrganizationalSettings",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationalSettings_Organizations_OrganizationId",
                table: "OrganizationalSettings");

            migrationBuilder.DropTable(
                name: "Administrations");

            migrationBuilder.DropTable(
                name: "OrganizationInvitations");

            migrationBuilder.DropTable(
                name: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_ScansysUsers_OrganizationId",
                table: "ScansysUsers");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalSettings_OrganizationId",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "OrganizationRole",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "OrganizationalSettings");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "OrganizationalSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalSettings_UserId",
                table: "OrganizationalSettings",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationalSettings_ScansysUsers_UserId",
                table: "OrganizationalSettings",
                column: "UserId",
                principalTable: "ScansysUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
