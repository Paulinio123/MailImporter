using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GIP.Core.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migrateOldMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Conditionally migrate Task table only if it exists (for existing databases)
            // For fresh databases, skip Task/Tasks operations
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Task' AND type = 'U')
                BEGIN
                    -- Drop primary key if it exists
                    IF EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'PK_Task' AND parent_object_id = OBJECT_ID('Task'))
                    BEGIN
                        ALTER TABLE [Task] DROP CONSTRAINT [PK_Task];
                    END

                    -- Rename table if Tasks doesn't already exist
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                    BEGIN
                        EXEC sp_rename 'Task', 'Tasks';
                    END

                    -- Rename columns if they exist and haven't been renamed
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'XML')
                    BEGIN
                        EXEC sp_rename 'Tasks.XML', 'Xml', 'COLUMN';
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'InternalXML')
                    BEGIN
                        EXEC sp_rename 'Tasks.InternalXML', 'InternalXml', 'COLUMN';
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'ID')
                    BEGIN
                        EXEC sp_rename 'Tasks.ID', 'Id', 'COLUMN';
                    END

                    -- Alter columns
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'StartDateTime')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [StartDateTime] datetime2 NULL;
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'EndDateTime')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [EndDateTime] datetime2 NULL;
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomerID')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [CustomerID] uniqueidentifier NOT NULL;
                        IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomerID' AND is_nullable = 0)
                        BEGIN
                            UPDATE [Tasks] SET [CustomerID] = '00000000-0000-0000-0000-000000000000' WHERE [CustomerID] IS NULL;
                            ALTER TABLE [Tasks] ALTER COLUMN [CustomerID] uniqueidentifier NOT NULL;
                        END
                    END

                    -- Add new columns if they don't exist
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'IBAN')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [IBAN] nvarchar(max) NULL;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Name')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [Name] nvarchar(max) NULL;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'RemoveTask')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [RemoveTask] bit NOT NULL DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'RequiresConfig')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [RequiresConfig] bit NOT NULL DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Retrieved')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [Retrieved] bit NOT NULL DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'VAT')
                    BEGIN
                        ALTER TABLE [Tasks] ADD [VAT] nvarchar(max) NULL;
                    END

                    -- Add primary key if it doesn't exist
                    IF NOT EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'PK_Tasks' AND parent_object_id = OBJECT_ID('Tasks'))
                    BEGIN
                        IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Id')
                        BEGIN
                            ALTER TABLE [Tasks] ADD CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id]);
                        END
                    END
                END
            ");

            // Conditionally migrate Users table only if it exists
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Users' AND type = 'U')
                BEGIN
                    -- Rename column if it exists and hasn't been renamed
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'IsAdmin')
                        AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Disabled')
                    BEGIN
                        EXEC sp_rename 'Users.IsAdmin', 'Disabled', 'COLUMN';
                    END

                    -- Add UserType column if it doesn't exist
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'UserType')
                    BEGIN
                        ALTER TABLE [Users] ADD [UserType] int NOT NULL DEFAULT 0;
                    END
                END
            ");

            // Conditionally create new tables only if they don't exist
            migrationBuilder.Sql(@"
                -- Create Emails table
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Emails' AND type = 'U')
                BEGIN
                    CREATE TABLE [Emails] (
                        [Id] int NOT NULL IDENTITY,
                        [GmailMessageId] nvarchar(450) NULL,
                        [UserEmail] nvarchar(max) NULL,
                        [From] nvarchar(max) NULL,
                        [Subject] nvarchar(max) NULL,
                        [Message] nvarchar(max) NULL,
                        [FetchedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_Emails] PRIMARY KEY ([Id])
                    );
                END

                -- Create OutlookEmails table
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OutlookEmails' AND type = 'U')
                BEGIN
                    CREATE TABLE [OutlookEmails] (
                        [Id] int NOT NULL IDENTITY,
                        [Subject] nvarchar(max) NULL,
                        [From] nvarchar(max) NULL,
                        [Body] nvarchar(max) NULL,
                        [ReceivedDateTime] datetime2 NOT NULL,
                        [UserEmail] nvarchar(max) NULL,
                        [MessageId] nvarchar(max) NULL,
                        CONSTRAINT [PK_OutlookEmails] PRIMARY KEY ([Id])
                    );
                END

                -- Create ProcessConfigurations table
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProcessConfigurations' AND type = 'U')
                BEGIN
                    CREATE TABLE [ProcessConfigurations] (
                        [Id] int NOT NULL IDENTITY,
                        [ProcessID] int NOT NULL,
                        [First] bit NOT NULL,
                        [StateID] int NOT NULL,
                        [StateTrue] int NULL,
                        [StateFalse] int NULL,
                        [Enabled] bit NOT NULL,
                        [Info] nvarchar(max) NULL,
                        CONSTRAINT [PK_ProcessConfigurations] PRIMARY KEY ([Id])
                    );
                END

                -- Create ScansysUsers table
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ScansysUsers' AND type = 'U')
                BEGIN
                    CREATE TABLE [ScansysUsers] (
                        [Id] int NOT NULL IDENTITY,
                        [Email] nvarchar(max) NOT NULL,
                        [CompanyName] nvarchar(max) NOT NULL,
                        [PasswordHashed] nvarchar(max) NOT NULL,
                        [ResetToken] nvarchar(max) NULL,
                        [ResetTokenExpiry] datetime2 NULL,
                        CONSTRAINT [PK_ScansysUsers] PRIMARY KEY ([Id])
                    );
                END

                -- Create TaskTrails table
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TaskTrails' AND type = 'U')
                BEGIN
                    CREATE TABLE [TaskTrails] (
                        [Id] int NOT NULL IDENTITY,
                        [TaskID] int NOT NULL,
                        [StateID] int NOT NULL,
                        [StartDateTime] datetime2 NULL,
                        [EndDateTime] datetime2 NULL,
                        [Done] bit NOT NULL,
                        [Success] bit NOT NULL,
                        [Retries] int NOT NULL,
                        [Disabled] bit NOT NULL,
                        [DisableDateTime] datetime2 NULL,
                        [Info] nvarchar(max) NULL,
                        [Imported] bit NOT NULL,
                        [UserId] int NOT NULL,
                        CONSTRAINT [PK_TaskTrails] PRIMARY KEY ([Id])
                    );
                END

                -- Create Attachments table (depends on Emails)
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Attachments' AND type = 'U')
                BEGIN
                    CREATE TABLE [Attachments] (
                        [Id] int NOT NULL IDENTITY,
                        [EmailId] int NOT NULL,
                        [Name] nvarchar(max) NOT NULL,
                        [Url] nvarchar(max) NOT NULL,
                        [Size] int NOT NULL,
                        CONSTRAINT [PK_Attachments] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_Attachments_Emails_EmailId] FOREIGN KEY ([EmailId]) REFERENCES [Emails] ([Id]) ON DELETE CASCADE
                    );
                END

                -- Create OutlookAttachments table (depends on OutlookEmails)
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OutlookAttachments' AND type = 'U')
                BEGIN
                    CREATE TABLE [OutlookAttachments] (
                        [Id] int NOT NULL IDENTITY,
                        [Name] nvarchar(max) NULL,
                        [ContentType] nvarchar(max) NULL,
                        [Base64Content] nvarchar(max) NULL,
                        [FileUrl] nvarchar(max) NULL,
                        [Size] int NOT NULL,
                        [OutlookEmailEntityId] int NOT NULL,
                        CONSTRAINT [PK_OutlookAttachments] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_OutlookAttachments_OutlookEmails_OutlookEmailEntityId] FOREIGN KEY ([OutlookEmailEntityId]) REFERENCES [OutlookEmails] ([Id]) ON DELETE CASCADE
                    );
                END

                -- Create MailBox table (depends on ScansysUsers)
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MailBox' AND type = 'U')
                BEGIN
                    CREATE TABLE [MailBox] (
                        [Id] int NOT NULL IDENTITY,
                        [Type] nvarchar(20) NOT NULL,
                        [ClientId] nvarchar(max) NOT NULL,
                        [ClientSecret] nvarchar(max) NOT NULL,
                        [TenantId] nvarchar(max) NULL,
                        [Email] nvarchar(max) NOT NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NOT NULL,
                        [Status] nvarchar(20) NOT NULL,
                        [UserId] int NOT NULL,
                        [Folders] nvarchar(max) NULL,
                        [GmailAccessToken] nvarchar(max) NULL,
                        [GmailRefreshToken] nvarchar(max) NULL,
                        [GmailTokenExpiry] datetime2 NULL,
                        CONSTRAINT [PK_MailBox] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_MailBox_ScansysUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [ScansysUsers] ([Id]) ON DELETE CASCADE
                    );
                END

                -- Create Invoices table (depends on Attachments)
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Invoices' AND type = 'U')
                BEGIN
                    CREATE TABLE [Invoices] (
                        [Id] int NOT NULL IDENTITY,
                        [EmailId] int NOT NULL,
                        [EmailType] nvarchar(max) NOT NULL,
                        [AttachmentId] int NOT NULL,
                        [InvoiceItemsJson] nvarchar(max) NULL,
                        [HeaderInfoJson] nvarchar(max) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NOT NULL,
                        [IsEdited] bit NOT NULL,
                        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_Invoices_Attachments_AttachmentId] FOREIGN KEY ([AttachmentId]) REFERENCES [Attachments] ([Id]) ON DELETE CASCADE
                    );
                END
            ");

            // Conditionally create indexes only if they don't exist
            migrationBuilder.Sql(@"
                -- Create index on Attachments.EmailId
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Attachments' AND type = 'U')
                    AND NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attachments_EmailId' AND object_id = OBJECT_ID('Attachments'))
                BEGIN
                    CREATE INDEX [IX_Attachments_EmailId] ON [Attachments] ([EmailId]);
                END

                -- Create unique index on Emails.GmailMessageId
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Emails' AND type = 'U')
                    AND NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Emails_GmailMessageId' AND object_id = OBJECT_ID('Emails'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Emails_GmailMessageId] ON [Emails] ([GmailMessageId]) WHERE [GmailMessageId] IS NOT NULL;
                END

                -- Create index on Invoices.AttachmentId
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Invoices' AND type = 'U')
                    AND NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_AttachmentId' AND object_id = OBJECT_ID('Invoices'))
                BEGIN
                    CREATE INDEX [IX_Invoices_AttachmentId] ON [Invoices] ([AttachmentId]);
                END

                -- Create index on MailBox.UserId
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'MailBox' AND type = 'U')
                    AND NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MailBox_UserId' AND object_id = OBJECT_ID('MailBox'))
                BEGIN
                    CREATE INDEX [IX_MailBox_UserId] ON [MailBox] ([UserId]);
                END

                -- Create index on OutlookAttachments.OutlookEmailEntityId
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'OutlookAttachments' AND type = 'U')
                    AND NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OutlookAttachments_OutlookEmailEntityId' AND object_id = OBJECT_ID('OutlookAttachments'))
                BEGIN
                    CREATE INDEX [IX_OutlookAttachments_OutlookEmailEntityId] ON [OutlookAttachments] ([OutlookEmailEntityId]);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Conditionally drop new tables only if they exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Invoices' AND type = 'U')
                BEGIN
                    DROP TABLE [Invoices];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'MailBox' AND type = 'U')
                BEGIN
                    DROP TABLE [MailBox];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'OutlookAttachments' AND type = 'U')
                BEGIN
                    DROP TABLE [OutlookAttachments];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'ProcessConfigurations' AND type = 'U')
                BEGIN
                    DROP TABLE [ProcessConfigurations];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TaskTrails' AND type = 'U')
                BEGIN
                    DROP TABLE [TaskTrails];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Attachments' AND type = 'U')
                BEGIN
                    DROP TABLE [Attachments];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'ScansysUsers' AND type = 'U')
                BEGIN
                    DROP TABLE [ScansysUsers];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'OutlookEmails' AND type = 'U')
                BEGIN
                    DROP TABLE [OutlookEmails];
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Emails' AND type = 'U')
                BEGIN
                    DROP TABLE [Emails];
                END
            ");

            // Conditionally reverse Task/Users migrations only if tables exist
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks' AND type = 'U')
                BEGIN
                    -- Drop primary key if it exists
                    IF EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'PK_Tasks' AND parent_object_id = OBJECT_ID('Tasks'))
                    BEGIN
                        ALTER TABLE [Tasks] DROP CONSTRAINT [PK_Tasks];
                    END

                    -- Drop columns if they exist
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'IBAN')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [IBAN];
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Name')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [Name];
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'RemoveTask')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [RemoveTask];
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'RequiresConfig')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [RequiresConfig];
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Retrieved')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [Retrieved];
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'VAT')
                    BEGIN
                        ALTER TABLE [Tasks] DROP COLUMN [VAT];
                    END

                    -- Reverse column alterations
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'StartDateTime')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [StartDateTime] datetime2 NOT NULL;
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'EndDateTime')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [EndDateTime] datetime2 NOT NULL;
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CustomerID')
                    BEGIN
                        ALTER TABLE [Tasks] ALTER COLUMN [CustomerID] uniqueidentifier NULL;
                    END

                    -- Rename columns back
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Xml')
                    BEGIN
                        EXEC sp_rename 'Tasks.Xml', 'XML', 'COLUMN';
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'InternalXml')
                    BEGIN
                        EXEC sp_rename 'Tasks.InternalXml', 'InternalXML', 'COLUMN';
                    END

                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Id')
                    BEGIN
                        EXEC sp_rename 'Tasks.Id', 'ID', 'COLUMN';
                    END

                    -- Rename table back if Task doesn't exist
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Task' AND type = 'U')
                    BEGIN
                        EXEC sp_rename 'Tasks', 'Task';
                    END

                    -- Add primary key back
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Task') AND name = 'ID')
                        AND NOT EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'PK_Task' AND parent_object_id = OBJECT_ID('Task'))
                    BEGIN
                        ALTER TABLE [Task] ADD CONSTRAINT [PK_Task] PRIMARY KEY ([ID]);
                    END
                END

                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Users' AND type = 'U')
                BEGIN
                    -- Drop UserType column if it exists
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'UserType')
                    BEGIN
                        ALTER TABLE [Users] DROP COLUMN [UserType];
                    END

                    -- Rename column back
                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Disabled')
                        AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'IsAdmin')
                    BEGIN
                        EXEC sp_rename 'Users.Disabled', 'IsAdmin', 'COLUMN';
                    END
                END
            ");
        }
    }
}
