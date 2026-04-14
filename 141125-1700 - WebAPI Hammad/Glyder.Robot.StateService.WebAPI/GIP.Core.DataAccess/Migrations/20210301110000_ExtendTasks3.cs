using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class ExtendTasks3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'FileHash')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [FileHash] nvarchar(max) NULL;
                    END
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomerSpecific')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [CustomerSpecific] nvarchar(max) NULL;
                    END
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'FileHash')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [FileHash];
                    END
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomerSpecific')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [CustomerSpecific];
                    END
                END
            ");
        }
    }
}
