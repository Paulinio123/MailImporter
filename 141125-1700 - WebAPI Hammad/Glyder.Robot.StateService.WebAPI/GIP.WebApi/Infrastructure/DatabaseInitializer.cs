using GIP.Core.DataAccess;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace GIP.WebApi.Infrastructure;

public class DatabaseInitializer
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IConfiguration configuration, ILogger<DatabaseInitializer> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InitializeAsync(DataContext context)
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("Default") ?? "";
            EnsureDatabaseExists(connectionString);
            await context.Database.EnsureCreatedAsync();
            UpdateDatabase(connectionString);

            var addToOriginalsDatabaseValue = _configuration.GetSection("AddToOriginalsDatabase:Enable")?.Value;
            bool addToOriginalsDatabase = !string.Equals(addToOriginalsDatabaseValue ?? string.Empty, "false", StringComparison.InvariantCultureIgnoreCase);
            
            if (addToOriginalsDatabase)
            {
                CreateOriginalsDatabase(connectionString);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during database initialization.");
            throw;
        }
    }

    private void EnsureDatabaseExists(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;

        // Use master to check/create the target database
        var masterConnectionString = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        using var connection = new SqlConnection(masterConnectionString);
        connection.Open();

        const string query = @"
IF DB_ID(@dbName) IS NULL
BEGIN
    DECLARE @sql nvarchar(max) = 'CREATE DATABASE [' + @dbName + ']';
    EXEC (@sql);
END";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@dbName", databaseName);
        command.ExecuteNonQuery();

        _logger.LogInformation("Database {DatabaseName} exists or was created.", databaseName);
    }

    private static void CreateOriginalsDatabase(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        // Create database
        string query = @"use [master]
set noexec off
if(db_id(N'Glyder.Robot.StateService.Pdf') is null)
begin
  create database [Glyder.Robot.StateService.Pdf];
  alter database [Glyder.Robot.StateService.Pdf] set RECOVERY SIMPLE;
  alter database [Glyder.Robot.StateService.Pdf] set AUTO_CLOSE OFF WITH NO_WAIT;
end";

        using (var command = new SqlCommand(query, connection))
        {
            command.ExecuteNonQuery();
        }

        // Create Originals table
        query = @"
if(db_id(N'Glyder.Robot.StateService.Pdf') is not null)
begin
  use [Glyder.Robot.StateService.Pdf]
  if not exists (select * from sysobjects where name='Originals' and xtype='U')
  begin
    CREATE TABLE [dbo].[Originals](
	  [TaskID] [int] NOT NULL,
	  [Pdf] [varbinary](max) NOT NULL
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
  end
end";

        using (var command = new SqlCommand(query, connection))
        {
            command.ExecuteNonQuery();
        }
    }

    private static void UpdateDatabase(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        // Add fields to Tasks table (only if table exists)
        string query = @"use [Glyder.Robot.StateService]
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
BEGIN
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'EmailAddress'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add EmailAddress [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Administration'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add Administration [varchar](50) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsActive'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add [IsActive] [bit] null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsLive'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add [IsLive] [bit] null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'InternalXml'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add InternalXml [nvarchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'FileHash'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add FileHash [varchar](32) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CustomerSpecific'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add CustomerSpecific [nvarchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CreateCustomXml'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add [CreateCustomXml] [bit] null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CustomXml'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add CustomXml [nvarchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ExportInfo'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add ExportInfo [nvarchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'PORegex'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add PORegex [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ProjectNrRegex'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add ProjectNrRegex [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ContractNrRegex'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add ContractNrRegex [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CustomRegex1'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add CustomRegex1 [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CustomRegex2'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add CustomRegex2 [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CustomRegex3'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add CustomRegex3 [varchar](max) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AIKey'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add AIKey [varchar](50) null
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'SenderMailAddress'
          AND Object_ID = Object_ID(N'dbo.[Tasks]'))
BEGIN
alter table Tasks
add SenderMailAddress [varchar](50) null
END
END
";

        using (var command = new SqlCommand(query, connection))
        {
            command.ExecuteNonQuery();
        }

        // Create Checks table if not present
        query = @"
if(db_id(N'Glyder.Robot.StateService') is not null)
begin
  use [Glyder.Robot.StateService]
  if not exists (select * from sysobjects where name='Checks' and xtype='U')
  begin
    CREATE TABLE [dbo].[Checks](
	    [Id] [int] IDENTITY(1,1) NOT NULL,
	    [Name] [nvarchar](300) NOT NULL,
	    [IsAllowedToSubmitConfigRequests] [bit] NOT NULL,
     CONSTRAINT [PK_Checks] PRIMARY KEY CLUSTERED 
    (
	    [Id] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
  end
end";

        using (var command = new SqlCommand(query, connection))
        {
            command.ExecuteNonQuery();
        }
    }
}

