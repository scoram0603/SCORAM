using System.ComponentModel.DataAnnotations;

namespace ScoramAPI.Models
{
    // OUR TEAM -- a leadership member shown on the public "Our Team" page (website /our-team) and managed from
    // Admin > Team Management. Replaces the founder details that used to be hard-coded in the website.
    //
    // Only public profile information lives here (no e-mail, phone or any internal field), because the public
    // endpoint (GET /api/team-members) returns it as-is for every active row.
    //
    // PhotoUrl is one of:
    //   * null                                   -> the website shows a neutral placeholder avatar;
    //   * "/uploads/team-members/{guid}.{ext}"   -> a photo uploaded from Admin > Team Management. Only these are
    //                                                ever deleted by this feature (see TeamMemberRules.IsOwnPhotoUrl);
    //   * "/assets/team/{file}"                  -> a photograph bundled with the website (the original founder
    //                                                photos). Never stored in blob storage, never deleted here.
    public class TeamMember
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Stable key of a record created by the one-time seed ("founder", "co-founder", "managing-director",
        // "chief-business-officer"); null for everything an admin adds. Unique when set, so two app instances
        // starting at the same moment can never seed the same person twice. Never shown or editable.
        [MaxLength(50)]
        public string? SeedKey { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string Designation { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? PhotoUrl { get; set; }

        // Optional short biography (plain text).
        [MaxLength(1000)]
        public string? Biography { get; set; }

        // Optional short personal message / quote, shown in the "Our Vision" section of the Our Team page
        // (the founders' opening lines that were on the original page).
        [MaxLength(300)]
        public string? Message { get; set; }

        // Optional. Validated: https and a linkedin.com host only (TeamMemberRules.TryNormalizeLinkedInUrl).
        [MaxLength(300)]
        public string? LinkedInUrl { get; set; }

        // Ascending. Ties are broken by CreatedAt, then Id, so the order is always stable.
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // UTC (the DbContext stamps Kind = Utc on read, so the API serialises them with a trailing "Z").
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
