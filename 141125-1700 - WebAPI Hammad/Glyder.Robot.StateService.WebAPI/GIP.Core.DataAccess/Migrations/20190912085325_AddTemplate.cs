using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class AddTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the existing TemplateId column (int type)
            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "JobResults");
            
            // Add it back as Guid type
            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "JobResults",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Templates",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CustomerId = table.Column<Guid>(nullable: true),
                    Content = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Templates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Templates");

            // Drop the Guid TemplateId column
            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "JobResults");
            
            // Add it back as int type
            migrationBuilder.AddColumn<int>(
                name: "TemplateId",
                table: "JobResults",
                nullable: true);
        }
    }
}
