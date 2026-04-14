using Microsoft.EntityFrameworkCore.Migrations;

namespace GIP.Core.DataAccess.Migrations
{
    public partial class ExtendTasks4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CreateCustomXml')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [CreateCustomXml] bit NULL;
                    END
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomXml')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [CustomXml] nvarchar(max) NULL;
                    END
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'ExportInfo')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [ExportInfo] nvarchar(max) NULL;
                    END
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CreateCustomXml')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [CreateCustomXml];
                    END
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomXml')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [CustomXml];
                    END
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'ExportInfo')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [ExportInfo];
                    END
                END
            ");
        }
    }
}
