using Microsoft.AspNetCore.Http;

namespace ScoramAPI.DTOs
{
    // OUR TEAM -- see Models/TeamMemberModels.cs and Controllers/TeamMembersController.cs.

    // What GET /api/team-members (anonymous) returns for each ACTIVE member. Public profile data only.
    public class TeamMemberPublicDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string? Biography { get; set; }
        public string? Message { get; set; }
        public string? LinkedInUrl { get; set; }
    }

    // Admin view: everything an admin sees in the management table and the edit form.
    public class TeamMemberAdminDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string? Biography { get; set; }
        public string? Message { get; set; }
        public string? LinkedInUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // POST / PUT body (multipart/form-data, so a photo can travel with the text fields in ONE request and a failed
    // save can never leave "details saved, photo not"). Every property is nullable on purpose: the rules class
    // validates them and answers with the API's usual { message } body instead of ASP.NET's automatic ProblemDetails.
    public class TeamMemberSaveDto
    {
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Biography { get; set; }
        public string? Message { get; set; }
        public string? LinkedInUrl { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsActive { get; set; }

        // New or replacement photo (JPG / JPEG / PNG / WebP, up to 5 MB). Omit to keep the current one.
        public IFormFile? Photo { get; set; }

        // Edit only: true clears the current photo (the placeholder avatar is shown again). Ignored when Photo is set.
        public bool? RemovePhoto { get; set; }
    }

    // PATCH /api/admin/team-members/{id}/status
    public class TeamMemberStatusDto
    {
        public bool? IsActive { get; set; }
    }
}
