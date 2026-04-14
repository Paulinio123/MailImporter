using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class JobAddJobFileId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobFiles_Jobs_JobId",
                table: "JobFiles");

            migrationBuilder.DropIndex(
                name: "IX_JobFiles_JobId",
                table: "JobFiles");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "JobFiles");

            migrationBuilder.AddColumn<int>(
                name: "JobFileId",
                table: "Jobs",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_JobFileId",
                table: "Jobs",
                column: "JobFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_JobFiles_JobFileId",
                table: "Jobs",
                column: "JobFileId",
                principalTable: "JobFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_JobFiles_JobFileId",
                table: "Jobs");

            migrationBuilder.DropIndex(
                name: "IX_Jobs_JobFileId",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "JobFileId",
                table: "Jobs");

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "JobFiles",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_JobFiles_JobId",
                table: "JobFiles",
                column: "JobId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_JobFiles_Jobs_JobId",
                table: "JobFiles",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
