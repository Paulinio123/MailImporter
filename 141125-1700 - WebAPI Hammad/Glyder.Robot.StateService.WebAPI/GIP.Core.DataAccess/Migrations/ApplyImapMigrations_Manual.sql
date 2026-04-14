-- Run this in SSMS (or sqlcmd) if "dotnet ef database update" fails (e.g. due to MOTW block).
-- Applies: AddImapEmailTables + AddImapUserIdAndMailBoxImapColumns

-- 1) ImapEmails + ImapAttachments (if not exist)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ImapEmails')
BEGIN
    CREATE TABLE [ImapEmails] (
        [Id] int NOT NULL IDENTITY(1,1),
        [MessageId] nvarchar(450) NOT NULL,
        [Subject] nvarchar(max) NOT NULL,
        [From] nvarchar(max) NOT NULL,
        [Body] nvarchar(max) NOT NULL,
        [ReceivedDate] datetime2 NOT NULL,
        [FolderType] nvarchar(450) NOT NULL,
        [MailboxEmail] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ImapEmails] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [IX_ImapEmails_MessageId_FolderType] ON [ImapEmails] ([MessageId], [FolderType]);
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ImapAttachments')
BEGIN
    CREATE TABLE [ImapAttachments] (
        [Id] int NOT NULL IDENTITY(1,1),
        [Name] nvarchar(max) NOT NULL,
        [ContentType] nvarchar(max) NOT NULL,
        [Size] int NOT NULL,
        [FilePath] nvarchar(max) NOT NULL,
        [ImapEmailEntityId] int NOT NULL,
        CONSTRAINT [PK_ImapAttachments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ImapAttachments_ImapEmails_ImapEmailEntityId] FOREIGN KEY ([ImapEmailEntityId]) REFERENCES [ImapEmails] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_ImapAttachments_ImapEmailEntityId] ON [ImapAttachments] ([ImapEmailEntityId]);
END

-- 2) Add UserId to ImapEmails (if column missing)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ImapEmails') AND name = 'UserId')
    ALTER TABLE [ImapEmails] ADD [UserId] int NULL;

-- 3) Add IMAP columns to MailBox (if columns missing)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('MailBox') AND name = 'ImapHost')
    ALTER TABLE [MailBox] ADD [ImapHost] nvarchar(max) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('MailBox') AND name = 'ImapPort')
    ALTER TABLE [MailBox] ADD [ImapPort] int NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('MailBox') AND name = 'ImapUsername')
    ALTER TABLE [MailBox] ADD [ImapUsername] nvarchar(max) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('MailBox') AND name = 'ImapPassword')
    ALTER TABLE [MailBox] ADD [ImapPassword] nvarchar(max) NULL;
