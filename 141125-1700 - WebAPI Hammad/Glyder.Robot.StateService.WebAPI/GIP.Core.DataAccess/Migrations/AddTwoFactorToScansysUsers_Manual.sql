-- Run this on your database if "dotnet ef database update" still does not apply the migration.
-- Adds 2FA columns to ScansysUsers for TOTP two-factor authentication.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('ScansysUsers') AND name = 'TwoFactorSecret')
BEGIN
    ALTER TABLE [ScansysUsers] ADD [TwoFactorSecret] nvarchar(max) NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('ScansysUsers') AND name = 'TwoFactorEnabled')
BEGIN
    ALTER TABLE [ScansysUsers] ADD [TwoFactorEnabled] bit NOT NULL DEFAULT 0;
END

-- Optional: record the migration in EF history so "dotnet ef database update" won't try to apply it again.
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260227120000_AddTwoFactorToScansysUsers')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260227120000_AddTwoFactorToScansysUsers', N'8.0.22');
END
