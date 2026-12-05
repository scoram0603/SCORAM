using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ScoramAPI.Data;

#nullable disable

namespace ScoramAPI.Migrations
{
    // OUR TEAM -- purely ADDITIVE: ONE new table (TeamMembers) with two indexes. No existing table, column, index or
    // row is altered, moved or dropped, so it is safe on production data and with the previous API build still running.
    //   * IX_TeamMembers_IsActive_DisplayOrder -- the public list (active members in display order).
    //   * IX_TeamMembers_SeedKey (unique, filtered) -- a seeded member can exist only once.
    //
    // This migration creates the TABLE ONLY. The four initial records (the existing Founder and Co-Founder, plus Raja
    // Babu and Vivek Shakya) are inserted by TeamMemberSeeder at application start-up: it needs to carry over a founder
    // photo an admin may have uploaded under Admin > Landing Page, which is a blob copy and cannot be done in SQL. The
    // seeder runs once (a marker row records that it did), never overwrites an admin edit and never re-adds a member
    // an admin deleted.
    //
    // The new admin permission (ManageTeam) is stored by NAME in the existing AdminPermissionGrants.Permission column
    // (nvarchar(30)), so it needs no schema change.
    //
    // ROLLBACK: `dotnet ef database update 20261109000000_AddSingleDeviceLogin` runs Down(), which drops exactly this
    // table (and with it every team member). Roll the API build back first or the public endpoint will fail.
    //
    // NOTE: written out by hand (no .Designer.cs), same as AddStudentReviewsAndLandingContent / AddPyqBrowsingProgress;
    // the model snapshot was updated by hand to match, so the next `dotnet ef migrations add` should come out empty for
    // this table. Scripts/AddTeamMembers.sql is the equivalent for environments where migrations are applied by hand.
    [DbContext(typeof(ScoramDbContext))]
    [Migration("20261129000000_AddTeamMembers")]
    public partial class AddTeamMembers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SeedKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Biography = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMembers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_IsActive_DisplayOrder",
                table: "TeamMembers",
                columns: new[] { "IsActive", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TeamMembers_SeedKey",
                table: "TeamMembers",
                column: "SeedKey",
                unique: true,
                filter: "[SeedKey] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TeamMembers");
        }
    }
}
