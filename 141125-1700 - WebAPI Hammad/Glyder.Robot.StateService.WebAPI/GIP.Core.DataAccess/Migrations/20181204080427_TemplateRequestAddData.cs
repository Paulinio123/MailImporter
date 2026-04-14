using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class TemplateRequestAddData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Data",
                table: "JobTemplateRequests",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Data",
                table: "JobTemplateRequests");
        }
    }
}
