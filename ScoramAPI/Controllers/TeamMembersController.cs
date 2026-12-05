using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ScoramAPI.Data;
using ScoramAPI.DTOs;
using ScoramAPI.Enums;
using ScoramAPI.Extensions;
using ScoramAPI.Models;
using ScoramAPI.Services;

namespace ScoramAPI.Controllers
{
    // OUR TEAM -- PUBLIC read. What the website's /our-team page asks for on load: every ACTIVE leadership member,
    // in display order. Anonymous, rate limited, cached for 60 s and invalidated whenever an admin changes a member.
    // Returns public profile fields only (no timestamps, no active flag, no internal keys); a stored photo value
    // that is neither one of our uploads nor a bundled website image is returned as null, so a stale reference can
    // never reach the page as a broken or unexpected URL.
    [ApiController]
    [Route("api/team-members")]
    [AllowAnonymous]
    public class PublicTeamMembersController : ControllerBase
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        private readonly ScoramDbContext _db;
        private readonly IMemoryCache _cache;

        public PublicTeamMembersController(ScoramDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        // GET /api/team-members -> [ { id, fullName, designation, photoUrl, biography, message, linkedInUrl } ]
        [HttpGet]
        [EnableRateLimiting("public-read")]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var cacheKey = $"public-team-members:v{PublicContentCache.TeamVersion}";
            if (!_cache.TryGetValue(cacheKey, out List<TeamMemberPublicDto>? payload) || payload == null)
            {
                var rows = await _db.TeamMembers
                    .AsNoTracking()
                    .Where(m => m.IsActive)
                    .OrderBy(m => m.DisplayOrder).ThenBy(m => m.CreatedAt).ThenBy(m => m.Id)
                    .ToListAsync(cancellationToken);

                payload = rows.Select(m => new TeamMemberPublicDto
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    Designation = m.Designation,
                    PhotoUrl = TeamMemberRules.PublicPhotoUrl(m.PhotoUrl),
                    Biography = m.Biography,
                    Message = m.Message,
                    LinkedInUrl = m.LinkedInUrl
                }).ToList();

                _cache.Set(cacheKey, payload, CacheTtl);
            }

            Response.Headers.CacheControl = "public, max-age=60";
            return Ok(payload);
        }
    }

    // OUR TEAM -- ADMIN management (Admin > Team Management). Needs the ManageTeam permission (SuperAdmin implicit);
    // every change is audited and invalidates the public cache so it shows on the website without a redeploy.
    //
    // Photo handling reuses the EXISTING pipeline (IFileStorageService -> the private Azure Blob "uploads" container,
    // served by UploadedFilesController from the public "team-members" folder) -- no new storage, no credentials in
    // the browser. Replacement order, so a failure can never leave a broken or empty reference:
    //   1. validate the text fields and the photo (size, extension, MIME type); FileStorageService then verifies the
    //      real file content (magic bytes);
    //   2. the NEW blob is stored;
    //   3. only then is the database row saved with the new reference;
    //   4. only after that commit is the OLD blob deleted -- and only if it is one of this feature's own uploads and
    //      no other row still points at it.
    // If 2 or 3 fails, the previous photo and details are untouched (and a just-stored new blob is cleaned up).
    [ApiController]
    [Route("api/admin/team-members")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminTeamMembersController : ControllerBase
    {
        // Photo + a little headroom for the text fields of the multipart body.
        private const long MaxRequestBytes = TeamMemberRules.MaxPhotoBytes + 256 * 1024;

        private readonly ScoramDbContext _db;
        private readonly IFileStorageService _files;
        private readonly IAdminPermissionService _permissions;
        private readonly IAuditLogService _audit;
        private readonly ILogger<AdminTeamMembersController> _logger;

        public AdminTeamMembersController(ScoramDbContext db, IFileStorageService files,
            IAdminPermissionService permissions, IAuditLogService audit, ILogger<AdminTeamMembersController> logger)
        {
            _db = db;
            _files = files;
            _permissions = permissions;
            _audit = audit;
            _logger = logger;
        }

        private Task<bool> CanAsync() => _permissions.HasPermissionAsync(User, AdminPermission.ManageTeam);

        private static TeamMemberAdminDto ToDto(TeamMember m) => new()
        {
            Id = m.Id,
            FullName = m.FullName,
            Designation = m.Designation,
            PhotoUrl = TeamMemberRules.PublicPhotoUrl(m.PhotoUrl),
            Biography = m.Biography,
            Message = m.Message,
            LinkedInUrl = m.LinkedInUrl,
            DisplayOrder = m.DisplayOrder,
            IsActive = m.IsActive,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt
        };

        private static object Limits() => new
        {
            fullName = TeamMemberRules.MaxFullName,
            designation = TeamMemberRules.MaxDesignation,
            biography = TeamMemberRules.MaxBiography,
            message = TeamMemberRules.MaxMessage,
            linkedInUrl = TeamMemberRules.MaxLinkedInUrl,
            minDisplayOrder = TeamMemberRules.MinDisplayOrder,
            maxDisplayOrder = TeamMemberRules.MaxDisplayOrder,
            maxPhotoBytes = TeamMemberRules.MaxPhotoBytes,
            allowedPhotoExtensions = TeamMemberRules.AllowedPhotoExtensions
        };

        // GET /api/admin/team-members -> { items (every member, active or not, in display order), counts, limits }
        [HttpGet]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            if (!await CanAsync()) return Forbid();

            var rows = await _db.TeamMembers
                .AsNoTracking()
                .OrderBy(m => m.DisplayOrder).ThenBy(m => m.CreatedAt).ThenBy(m => m.Id)
                .ToListAsync(cancellationToken);

            var items = rows.Select(ToDto).ToList();
            return Ok(new
            {
                items,
                total = items.Count,
                activeCount = items.Count(i => i.IsActive),
                inactiveCount = items.Count(i => !i.IsActive),
                limits = Limits()
            });
        }

        // GET /api/admin/team-members/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        {
            if (!await CanAsync()) return Forbid();

            var member = await _db.TeamMembers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
            if (member == null) return NotFound(new { message = "Team member not found." });
            return Ok(ToDto(member));
        }

        // POST /api/admin/team-members   (multipart/form-data; fields: fullName, designation, biography, message,
        //                                 linkedInUrl, displayOrder, isActive, photo)
        [HttpPost]
        [RequestSizeLimit(MaxRequestBytes)]
        public async Task<IActionResult> Create([FromForm] TeamMemberSaveDto dto)
        {
            if (!await CanAsync()) return Forbid();

            var (input, error) = TeamMemberRules.Validate(dto.FullName, dto.Designation, dto.Biography, dto.Message,
                dto.LinkedInUrl, dto.DisplayOrder, dto.IsActive);
            if (error != null) return BadRequest(new { message = error });

            var photoError = ValidatePhoto(dto.Photo);
            if (photoError != null) return BadRequest(new { message = photoError });

            if (await DuplicateExistsAsync(input!.FullName, input.Designation, exceptId: null))
                return Conflict(new { message = $"{input.FullName} is already listed as {input.Designation}. Edit that entry instead of adding a duplicate." });

            // Step 2: store the photo (if any).
            string? newPhotoUrl = null;
            if (dto.Photo != null)
            {
                var (url, failure) = await StorePhotoAsync(dto.Photo);
                if (failure != null) return failure;
                newPhotoUrl = url;
            }

            // Step 3: save the row.
            var now = DateTime.UtcNow;
            var member = new TeamMember
            {
                FullName = input.FullName,
                Designation = input.Designation,
                PhotoUrl = newPhotoUrl,
                Biography = input.Biography,
                Message = input.Message,
                LinkedInUrl = input.LinkedInUrl,
                DisplayOrder = input.DisplayOrder,
                IsActive = input.IsActive,
                CreatedAt = now,
                UpdatedAt = now
            };

            try
            {
                _db.TeamMembers.Add(member);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Saving a new team member failed");
                if (newPhotoUrl != null) await _files.DeleteImageAsync(newPhotoUrl); // don't orphan the new blob
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "The team member could not be saved. Nothing was changed. Please try again." });
            }

            PublicContentCache.BumpTeam();
            await _audit.LogAsync(User.GetAdminId(), "TeamMember.Created", "TeamMember", member.Id,
                $"{member.FullName} ({member.Designation})");
            return Created($"/api/admin/team-members/{member.Id}", ToDto(member));
        }

        // PUT /api/admin/team-members/{id}   (multipart/form-data; same fields as create, plus removePhoto)
        [HttpPut("{id:guid}")]
        [RequestSizeLimit(MaxRequestBytes)]
        public async Task<IActionResult> Update(Guid id, [FromForm] TeamMemberSaveDto dto)
        {
            if (!await CanAsync()) return Forbid();

            var member = await _db.TeamMembers.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound(new { message = "Team member not found." });

            var (input, error) = TeamMemberRules.Validate(dto.FullName, dto.Designation, dto.Biography, dto.Message,
                dto.LinkedInUrl, dto.DisplayOrder, dto.IsActive);
            if (error != null) return BadRequest(new { message = error });

            var photoError = ValidatePhoto(dto.Photo);
            if (photoError != null) return BadRequest(new { message = photoError });

            if (await DuplicateExistsAsync(input!.FullName, input.Designation, exceptId: id))
                return Conflict(new { message = $"{input.FullName} is already listed as {input.Designation}." });

            // Step 2: store the replacement photo first; the current one is untouched until the save succeeds.
            string? newPhotoUrl = null;
            if (dto.Photo != null)
            {
                var (url, failure) = await StorePhotoAsync(dto.Photo);
                if (failure != null) return failure;
                newPhotoUrl = url;
            }

            var oldPhotoUrl = member.PhotoUrl;
            member.FullName = input.FullName;
            member.Designation = input.Designation;
            member.Biography = input.Biography;
            member.Message = input.Message;
            member.LinkedInUrl = input.LinkedInUrl;
            member.DisplayOrder = input.DisplayOrder;
            member.IsActive = input.IsActive;
            member.UpdatedAt = DateTime.UtcNow;
            if (newPhotoUrl != null) member.PhotoUrl = newPhotoUrl;
            else if (dto.RemovePhoto == true) member.PhotoUrl = null;

            // Step 3: save.
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Updating team member {Id} failed", id);
                if (newPhotoUrl != null) await _files.DeleteImageAsync(newPhotoUrl); // previous photo + details are unchanged
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "The changes could not be saved, so the previous details and photo were kept. Please try again." });
            }

            // Step 4: the new state is committed -- the previous upload can go.
            if (oldPhotoUrl != member.PhotoUrl) await DeletePhotoIfUnreferencedAsync(oldPhotoUrl);

            PublicContentCache.BumpTeam();
            await _audit.LogAsync(User.GetAdminId(), "TeamMember.Updated", "TeamMember", member.Id,
                $"{member.FullName} ({member.Designation})");
            return Ok(ToDto(member));
        }

        // PATCH /api/admin/team-members/{id}/status   body { isActive }
        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> SetStatus(Guid id, [FromBody] TeamMemberStatusDto dto)
        {
            if (!await CanAsync()) return Forbid();
            if (dto.IsActive is null) return BadRequest(new { message = "Active status is required." });

            var member = await _db.TeamMembers.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound(new { message = "Team member not found." });

            if (member.IsActive != dto.IsActive.Value)
            {
                member.IsActive = dto.IsActive.Value;
                member.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                PublicContentCache.BumpTeam();
                await _audit.LogAsync(User.GetAdminId(), member.IsActive ? "TeamMember.Activated" : "TeamMember.Deactivated",
                    "TeamMember", member.Id, member.FullName);
            }

            return Ok(ToDto(member));
        }

        // DELETE /api/admin/team-members/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!await CanAsync()) return Forbid();

            var member = await _db.TeamMembers.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound(new { message = "Team member not found." });

            var photoUrl = member.PhotoUrl;
            var label = $"{member.FullName} ({member.Designation})";

            _db.TeamMembers.Remove(member);
            await _db.SaveChangesAsync();

            // The row is gone -- now the photo can be, if it was one of our uploads and nothing else uses it.
            await DeletePhotoIfUnreferencedAsync(photoUrl);

            PublicContentCache.BumpTeam();
            await _audit.LogAsync(User.GetAdminId(), "TeamMember.Deleted", "TeamMember", id, label);
            return NoContent();
        }

        // ---------------------------------------------------------------------------------------------------------
        // helpers
        // ---------------------------------------------------------------------------------------------------------

        private static string? ValidatePhoto(IFormFile? photo)
        {
            if (photo == null) return null;
            if (photo.Length == 0) return "The photo file is empty.";
            if (photo.Length > TeamMemberRules.MaxPhotoBytes)
                return $"The photo is too large. The maximum is {TeamMemberRules.DescribeMaxPhotoSize()}.";
            if (!TeamMemberRules.HasAllowedPhotoExtension(photo.FileName))
                return $"Only {TeamMemberRules.AllowedPhotoTypesText} photos are allowed.";
            if (!TeamMemberRules.IsAllowedPhotoContentType(photo.ContentType))
                return $"Only {TeamMemberRules.AllowedPhotoTypesText} photos are allowed.";
            return null;
        }

        // Stores the photo in the team-members folder. FileStorageService re-checks size and extension and verifies the
        // real content (magic bytes), throwing ArgumentException with a user-facing message when it doesn't match.
        private async Task<(string? Url, IActionResult? Failure)> StorePhotoAsync(IFormFile photo)
        {
            string? url;
            try
            {
                url = await _files.SaveImageAsync(photo, TeamMemberRules.PhotoFolder);
            }
            catch (ArgumentException ex)
            {
                return (null, BadRequest(new { message = ex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Team member photo upload failed");
                return (null, StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "The photo upload failed, so nothing was changed. Please try again." }));
            }

            if (!TeamMemberRules.IsOwnPhotoUrl(url))
            {
                await _files.DeleteImageAsync(url);
                return (null, StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "The photo could not be stored, so nothing was changed." }));
            }

            return (url, null);
        }

        // Deletes a blob only when it is one of THIS feature's uploads and no remaining row references it. Never a
        // bundled website image, never another feature's file. Best effort: an orphaned blob is harmless.
        private async Task DeletePhotoIfUnreferencedAsync(string? url)
        {
            if (!TeamMemberRules.IsOwnPhotoUrl(url)) return;
            if (await _db.TeamMembers.AnyAsync(m => m.PhotoUrl == url)) return;
            await _files.DeleteImageAsync(url);
        }

        private Task<bool> DuplicateExistsAsync(string fullName, string designation, Guid? exceptId)
        {
            var name = fullName.ToLower();
            var title = designation.ToLower();
            return _db.TeamMembers.AnyAsync(m =>
                m.FullName.ToLower() == name && m.Designation.ToLower() == title && (exceptId == null || m.Id != exceptId));
        }
    }
}
