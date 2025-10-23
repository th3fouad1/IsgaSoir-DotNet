using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace isgasoir.Migrations
{
    public partial class RequireModuleOnChapitre : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Safely drop FKs if they exist
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_chapitres_modules_ModuleId')
    ALTER TABLE [chapitres] DROP CONSTRAINT [FK_chapitres_modules_ModuleId];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_modules_semestrees_SemId')
    ALTER TABLE [modules] DROP CONSTRAINT [FK_modules_semestrees_SemId];
");

            // Make modules.SemId nullable (idempotent)
            migrationBuilder.Sql(@"ALTER TABLE [modules] ALTER COLUMN [SemId] bigint NULL;");

            // Drop any indexes that reference chapitres.ModuleId to allow ALTER COLUMN
            migrationBuilder.Sql(@"
DECLARE @idx sysname;
DECLARE cur CURSOR FOR
SELECT i.name
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns c ON c.object_id = i.object_id AND c.column_id = ic.column_id
WHERE i.object_id = OBJECT_ID(N'[chapitres]') AND c.name = N'ModuleId';
OPEN cur; FETCH NEXT FROM cur INTO @idx;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC(N'DROP INDEX [' + @idx + '] ON [chapitres];');
    FETCH NEXT FROM cur INTO @idx;
END
CLOSE cur; DEALLOCATE cur;
");

            // Ensure chapitres.ModuleId is not null (set nulls to 0 first to allow alter)
            migrationBuilder.Sql(@"
UPDATE [chapitres] SET [ModuleId] = 0 WHERE [ModuleId] IS NULL;
ALTER TABLE [chapitres] ALTER COLUMN [ModuleId] bigint NOT NULL;
");

            // Fix data: ensure a valid module exists and remap orphan chapters (ModuleId=0)
            migrationBuilder.Sql(@"
DECLARE @modId BIGINT;
SELECT TOP 1 @modId = [Id] FROM [modules] ORDER BY [Id];
IF @modId IS NULL
BEGIN
    INSERT INTO [modules] ([Name],[Coiff]) VALUES (N'Module par défaut', 1);
    SELECT @modId = SCOPE_IDENTITY();
END
UPDATE [chapitres] SET [ModuleId] = @modId WHERE [ModuleId] = 0;
");

            // Recreate FK with CASCADE if missing
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_chapitres_modules_ModuleId')
    ALTER TABLE [chapitres] ADD CONSTRAINT [FK_chapitres_modules_ModuleId]
    FOREIGN KEY ([ModuleId]) REFERENCES [modules] ([Id]) ON DELETE CASCADE;
");

            // Recreate canonical index for performance
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_chapitres_ModuleId' AND object_id = OBJECT_ID(N'[chapitres]'))
    CREATE INDEX [IX_chapitres_ModuleId] ON [chapitres] ([ModuleId]);
");

            // Recreate modules -> semestrees FK (optional, no cascade)
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_modules_semestrees_SemId')
    ALTER TABLE [modules] ADD CONSTRAINT [FK_modules_semestrees_SemId]
    FOREIGN KEY ([SemId]) REFERENCES [semestrees] ([Id]);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep default Down (may not be perfectly idempotent)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_chapitres_modules_ModuleId')
    ALTER TABLE [chapitres] DROP CONSTRAINT [FK_chapitres_modules_ModuleId];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_chapitres_ModuleId' AND object_id = OBJECT_ID(N'[chapitres]'))
    DROP INDEX [IX_chapitres_ModuleId] ON [chapitres];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_modules_semestrees_SemId')
    ALTER TABLE [modules] DROP CONSTRAINT [FK_modules_semestrees_SemId];
ALTER TABLE [modules] ALTER COLUMN [SemId] bigint NOT NULL;
ALTER TABLE [chapitres] ALTER COLUMN [ModuleId] bigint NULL;
");
        }
    }
}
