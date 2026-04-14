using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class AddJobResultDateAndTemplateRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TemplateId",
                table: "JobResults",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "JobResults",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<int>(
                name: "JobTemplateRequestId",
                table: "JobResults",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobResults_JobTemplateRequestId",
                table: "JobResults",
                column: "JobTemplateRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobResults_JobTemplateRequests_JobTemplateRequestId",
                table: "JobResults",
                column: "JobTemplateRequestId",
                principalTable: "JobTemplateRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobResults_JobTemplateRequests_JobTemplateRequestId",
                table: "JobResults");

            migrationBuilder.DropIndex(
                name: "IX_JobResults_JobTemplateRequestId",
                table: "JobResults");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "JobResults");

            migrationBuilder.DropColumn(
                name: "JobTemplateRequestId",
                table: "JobResults");

            migrationBuilder.AlterColumn<int>(
                name: "TemplateId",
                table: "JobResults",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
