-- ============================================================================
-- Our Team -- creates the TeamMembers table (Admin > Team Management + public /our-team page)
-- ============================================================================
-- Equivalent of the EF migration 20261129000000_AddTeamMembers, for environments where migrations
-- are applied by hand. Safe to run more than once. Written by hand to mirror the migration; review
-- it before running it against production.
--
-- WHAT IT DOES: creates ONE NEW table (+ two indexes). No existing table or column is altered and no
-- existing row is read, moved or rewritten. It creates the table only -- the four initial records
-- (Founder, Co-Founder, Raja Babu, Vivek Shakya) are inserted by the API itself the first time the new
-- build starts after this script has run (TeamMemberSeeder), exactly once.
--
-- ORDER OF DEPLOYMENT: run this BEFORE the new API build goes live (the new public endpoint
-- GET /api/team-members queries this table).
--
-- ROLLBACK (only together with rolling back the API build; this DELETES every team member):
--   DROP TABLE dbo.TeamMembers;
--   DELETE FROM dbo.LandingContentItems WHERE [Key] = N'team-members:seed:v1';  -- lets the seed run again
--   DELETE FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261129000000_AddTeamMembers';
-- ============================================================================

BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.TeamMembers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TeamMembers (
        Id           uniqueidentifier NOT NULL CONSTRAINT PK_TeamMembers PRIMARY KEY,
        SeedKey      nvarchar(50)     NULL,
        FullName     nvarchar(120)    NOT NULL,
        Designation  nvarchar(120)    NOT NULL,
        PhotoUrl     nvarchar(500)    NULL,
        Biography    nvarchar(1000)   NULL,
        Message      nvarchar(300)    NULL,
        LinkedInUrl  nvarchar(300)    NULL,
        DisplayOrder int              NOT NULL,
        IsActive     bit              NOT NULL,
        CreatedAt    datetime2        NOT NULL,
        UpdatedAt    datetime2        NOT NULL
    );
    CREATE INDEX IX_TeamMembers_IsActive_DisplayOrder ON dbo.TeamMembers (IsActive, DisplayOrder);
    CREATE UNIQUE INDEX IX_TeamMembers_SeedKey ON dbo.TeamMembers (SeedKey) WHERE [SeedKey] IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261129000000_AddTeamMembers')
BEGIN
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'20261129000000_AddTeamMembers', N'8.0.8');
END

COMMIT TRANSACTION;

-- Verify:
-- SELECT COUNT(*) FROM dbo.TeamMembers;   -- 0 until the new API build has started once, then 4
