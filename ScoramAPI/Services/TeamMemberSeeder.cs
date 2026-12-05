using Microsoft.EntityFrameworkCore;
using ScoramAPI.Data;
using ScoramAPI.Models;

namespace ScoramAPI.Services
{
    // OUR TEAM -- the ONE-TIME initial records for the Our Team page. Called at start-up from Program.cs (the same pattern
    // as SuperAdminBootstrapService and the Business ID backfill) and safe to call on every restart:
    //
    //   * IDEMPOTENT: a marker row (LandingContentItems key "team-members:seed:v1", the same small key/value table the
    //     landing page uses) is written in the SAME save as the members. Once it exists this does nothing at all, so it
    //     can never create duplicates, never overwrites an admin's edit, and never brings back a member an admin deleted.
    //   * If the TeamMembers table already has rows (someone added members by hand first) nothing is inserted; the
    //     marker is just recorded.
    //   * Two instances starting at the same moment: the marker's primary key (and the unique SeedKey index) make the
    //     second save fail as a whole, so still no duplicates; any blob copied for it is removed again.
    //
    // The existing Founder and Co-Founder keep exactly what the original "The Vision" page showed (name, role, photo,
    // opening line and biography). Raja Babu and Vivek Shakya get ONLY the name and designation they were given: no
    // biography, photo, message or LinkedIn link is invented -- those are added from Admin > Team Management.
    //
    // Founder photos: the original photographs are bundled with the website ("/assets/team/..."). If an admin had
    // replaced one under Admin > Landing Page, that upload is COPIED into this feature's own folder (a copy, never a
    // shared reference, so deleting either later cannot break the other) and used instead.
    public static class TeamMemberSeeder
    {
        public const string MarkerKey = "team-members:seed:v1";

        internal sealed record SeedMember(
            string Key, string FullName, string Designation, int DisplayOrder,
            string? BundledPhoto, string? LandingMediaSlot, string? Message, string? Biography);

        internal static readonly IReadOnlyList<SeedMember> Members = new List<SeedMember>
        {
            new("founder", "Naman Priyadarshi", "Founder", 1,
                "/assets/team/sarvoch.jpg", "founder-sarvoch",
                "Every meaningful idea begins with a vision.",
                "Naman envisioned SCORAM as a platform that could make exam preparation more focused, structured, and meaningful for aspirants. His vision is to help students move beyond simply practising questions and towards understanding their progress, recognising their strengths, and identifying where they can improve."),
            new("co-founder", "Dishu Jay", "Co-founder", 2,
                "/assets/team/durgesh.jpg", "founder-durgesh",
                "Great ideas become meaningful when they are brought to life.",
                "As Co-founder of SCORAM, Dishu contributes to turning the platform's vision into a practical digital experience. With a focus on technology, usability, and continuous improvement, he aims to help build a platform that makes exam preparation simpler, more accessible, and more effective for students."),
            new("managing-director", "Raja Babu", "Managing Director", 3, null, null, null, null),
            new("chief-business-officer", "Vivek Shakya", "Chief Business Officer (CBO)", 4, null, null, null, null),
        };

        public static async Task RunAsync(IServiceProvider services, ILogger logger, CancellationToken cancellationToken = default)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ScoramDbContext>();

            if (await db.LandingContentItems.AnyAsync(i => i.Key == MarkerKey, cancellationToken))
                return;

            var now = DateTime.UtcNow;
            var marker = new LandingContentItem { Key = MarkerKey, TextJson = "{\"seeded\":true}", UpdatedAt = now };

            if (await db.TeamMembers.AnyAsync(cancellationToken))
            {
                db.LandingContentItems.Add(marker);
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation("Team members: the table already has records, so the initial seed was skipped.");
                return;
            }

            var landingRows = await db.LandingContentItems.AsNoTracking()
                .Where(i => i.Key.StartsWith("media:founder-"))
                .ToListAsync(cancellationToken);

            var copiedBlobs = new List<string>();
            var rows = new List<TeamMember>();
            // Resolved only when a custom founder photo actually has to be copied: with no blob storage configured (a
            // local machine) the storage service cannot even be constructed, and seeding must still work there.
            IFileStorageService? files = null;
            foreach (var seed in Members)
            {
                var photo = seed.BundledPhoto;

                if (seed.LandingMediaSlot != null)
                {
                    var landing = landingRows.FirstOrDefault(r => r.Key == LandingContentCatalog.MediaRowKey(seed.LandingMediaSlot));
                    if (landing != null && LandingContentCatalog.IsOwnMediaUrl(landing.MediaUrl))
                    {
                        try
                        {
                            files ??= scope.ServiceProvider.GetRequiredService<IFileStorageService>();
                            var copy = await files.CopyImageAsync(landing.MediaUrl, TeamMemberRules.PhotoFolder);
                            if (TeamMemberRules.IsOwnPhotoUrl(copy))
                            {
                                photo = copy;
                                copiedBlobs.Add(copy!);
                            }
                        }
                        catch (Exception ex)
                        {
                            // The bundled photo is still a valid, correct fallback.
                            logger.LogWarning(ex, "Team members: could not copy the custom founder photo for {Member}; using the bundled photo.", seed.FullName);
                        }
                    }
                }

                rows.Add(new TeamMember
                {
                    SeedKey = seed.Key,
                    FullName = seed.FullName,
                    Designation = seed.Designation,
                    PhotoUrl = photo,
                    Biography = seed.Biography,
                    Message = seed.Message,
                    DisplayOrder = seed.DisplayOrder,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }

            try
            {
                db.TeamMembers.AddRange(rows);
                db.LandingContentItems.Add(marker);
                await db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                if (files != null)
                    foreach (var url in copiedBlobs) await files.DeleteImageAsync(url);
                throw;
            }

            logger.LogInformation("Team members: seeded {Count} initial records.", rows.Count);
        }
    }
}
