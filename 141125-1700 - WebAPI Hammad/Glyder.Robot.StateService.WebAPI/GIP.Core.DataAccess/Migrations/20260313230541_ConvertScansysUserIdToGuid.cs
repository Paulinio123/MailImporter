using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ConvertScansysUserIdToGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MailBox_ScansysUsers_UserId",
                table: "MailBox");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScansysUsers",
                table: "ScansysUsers");

            migrationBuilder.DropIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "InvitedByUserId",
                table: "OrganizationInvitations");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ImapEmails");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "ScansysUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "ScansysUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Organizations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<Guid>(
                name: "InvitedByUserId",
                table: "OrganizationInvitations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "OrganizationalSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "MailBox",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "ImapEmails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScansysUsers",
                table: "ScansysUsers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MailBox_ScansysUsers_UserId",
                table: "MailBox",
                column: "UserId",
                principalTable: "ScansysUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MailBox_ScansysUsers_UserId",
                table: "MailBox");

            migrationBuilder.DropIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScansysUsers",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ScansysUsers");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "InvitedByUserId",
                table: "OrganizationInvitations");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OrganizationalSettings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MailBox");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ImapEmails");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ScansysUsers",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "ScansysUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "Organizations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InvitedByUserId",
                table: "OrganizationInvitations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "OrganizationalSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "MailBox",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ImapEmails",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScansysUsers",
                table: "ScansysUsers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MailBox_UserId",
                table: "MailBox",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MailBox_ScansysUsers_UserId",
                table: "MailBox",
                column: "UserId",
                principalTable: "ScansysUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
