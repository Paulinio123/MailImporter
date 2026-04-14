using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class ExtendTasks5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'AITask')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [AITask] nvarchar(max) NULL;
                    END
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'AITask')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [AITask];
                    END
                END
            ");
        }
    }
}
