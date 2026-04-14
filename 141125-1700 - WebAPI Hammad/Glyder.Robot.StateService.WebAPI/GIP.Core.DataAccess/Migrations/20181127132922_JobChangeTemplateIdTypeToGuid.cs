using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class JobChangeTemplateIdTypeToGuid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IPAddress",
                table: "Processors",
                newName: "ServerName");

            migrationBuilder.AddColumn<int>(
                name: "ServerPort",
                table: "Processors",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "Jobs");

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "Jobs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServerPort",
                table: "Processors");

            migrationBuilder.RenameColumn(
                name: "ServerName",
                table: "Processors",
                newName: "IPAddress");

            migrationBuilder.AlterColumn<int>(
                name: "TemplateId",
                table: "Jobs",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);
        }
    }
}
