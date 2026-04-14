using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class DropResultingEntities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobResultFailures");

            migrationBuilder.DropTable(
                name: "JobResultSuccesses");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "JobResults",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "JobResults");

            migrationBuilder.CreateTable(
                name: "JobResultFailures",
                columns: table => new
                {
                    JobResultId = table.Column<int>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobResultFailures", x => x.JobResultId);
                    table.ForeignKey(
                        name: "FK_JobResultFailures_JobResults_JobResultId",
                        column: x => x.JobResultId,
                        principalTable: "JobResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobResultSuccesses",
                columns: table => new
                {
                    JobResultId = table.Column<int>(nullable: false),
                    TemplateId = table.Column<int>(nullable: false),
                    Xml = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobResultSuccesses", x => x.JobResultId);
                    table.ForeignKey(
                        name: "FK_JobResultSuccesses_JobResults_JobResultId",
                        column: x => x.JobResultId,
                        principalTable: "JobResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }
    }
}
