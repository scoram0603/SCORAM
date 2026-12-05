using System.Text.RegularExpressions;

namespace ScoramAPI.Services
{
    // OUR TEAM -- every validation / normalisation rule for a team member in ONE database-free, HTTP-free place, so it
    // is easy to unit test and the admin controller stays thin. The website repeats the cheap ones for instant
    // feedback, but THIS is the real gate: nothing a client sends is stored without passing through here.
    //
    // Text is stored as PLAIN TEXT. The website renders it through React (which escapes), and on top of that the
    // server refuses '<' and '>' so markup or script can never be stored in the first place.
    public sealed record TeamMemberInput(
        string FullName,
        string Designation,
        string? Biography,
        string? Message,
        string? LinkedInUrl,
        int DisplayOrder,
        bool IsActive);

    public static class TeamMemberRules
    {
        public const int MaxFullName = 120;
        public const int MaxDesignation = 120;
        public const int MaxBiography = 1000;
        public const int MaxMessage = 300;
        public const int MaxLinkedInUrl = 300;
        public const int MinDisplayOrder = 0;
        public const int MaxDisplayOrder = 9999;

        /// <summary>Dedicated storage prefix inside the existing "uploads" blob container.</summary>
        public const string PhotoFolder = "team-members";
        public const string PhotoUrlPrefix = "/uploads/team-members/";
        /// <summary>Folder of the photographs bundled with the website (the original founder photos).</summary>
        public const string BundledPhotoPrefix = "/assets/team/";

        public const long MaxPhotoBytes = 5 * 1024 * 1024; // 5 MB (also the existing FileStorageService image limit)

        public static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        public static readonly string[] AllowedPhotoContentTypes = { "image/jpeg", "image/png", "image/webp" };

        // "{guid}.{ext}" -- the only file name FileStorageService generates.
        private static readonly Regex OwnFileName = new(
            @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\.(jpg|jpeg|png|webp)\z",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        private static readonly Regex BundledFileName = new(
            @"^[A-Za-z0-9][A-Za-z0-9._-]{0,80}\.(jpg|jpeg|png|webp)\z",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        // ------------------------------------------------------------------------------------------------------
        // Text fields + order + status
        // ------------------------------------------------------------------------------------------------------

        /// <summary>Validates and cleans the text/number/flag fields of a create or edit request.
        /// Returns the cleaned values, or an error message that is safe to show to the admin.</summary>
        public static (TeamMemberInput? Input, string? Error) Validate(
            string? fullName, string? designation, string? biography, string? message,
            string? linkedInUrl, int? displayOrder, bool? isActive)
        {
            var (name, nameError) = CleanSingleLine(fullName, "Full name", MaxFullName, required: true);
            if (nameError != null) return (null, nameError);

            var (title, titleError) = CleanSingleLine(designation, "Designation", MaxDesignation, required: true);
            if (titleError != null) return (null, titleError);

            var (bio, bioError) = CleanMultiLine(biography, "Biography", MaxBiography);
            if (bioError != null) return (null, bioError);

            var (msg, msgError) = CleanMultiLine(message, "Message", MaxMessage);
            if (msgError != null) return (null, msgError);

            if (!TryNormalizeLinkedInUrl(linkedInUrl, out var linkedIn, out var linkedInError))
                return (null, linkedInError);

            if (displayOrder is null) return (null, "Display order is required.");
            if (displayOrder < MinDisplayOrder || displayOrder > MaxDisplayOrder)
                return (null, $"Display order must be a whole number from {MinDisplayOrder} to {MaxDisplayOrder}.");

            if (isActive is null) return (null, "Active status is required.");

            return (new TeamMemberInput(name!, title!, bio, msg, linkedIn, displayOrder.Value, isActive.Value), null);
        }

        private static (string? Value, string? Error) CleanSingleLine(string? raw, string label, int max, bool required)
        {
            var value = (raw ?? string.Empty).Trim();
            if (value.Length == 0)
                return required ? (null, $"{label} is required.") : (null, null);

            // Any run of whitespace (tabs, line breaks, double spaces) becomes one space.
            value = Regex.Replace(value, @"\s+", " ");

            if (value.Length > max) return (null, $"{label} can be at most {max} characters.");
            if (ContainsMarkupOrControl(value, allowLineBreaks: false))
                return (null, $"{label} can't contain the < or > characters or control characters.");
            return (value, null);
        }

        private static (string? Value, string? Error) CleanMultiLine(string? raw, string label, int max)
        {
            var value = (raw ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Trim();
            if (value.Length == 0) return (null, null); // optional: empty means "not set"

            // No more than one blank line in a row.
            value = Regex.Replace(value, @"\n{3,}", "\n\n");

            if (value.Length > max) return (null, $"{label} can be at most {max} characters.");
            if (ContainsMarkupOrControl(value, allowLineBreaks: true))
                return (null, $"{label} can't contain the < or > characters or control characters.");
            return (value, null);
        }

        private static bool ContainsMarkupOrControl(string value, bool allowLineBreaks)
        {
            foreach (var ch in value)
            {
                if (ch == '<' || ch == '>') return true;
                if (char.IsControl(ch) && !(allowLineBreaks && ch == '\n')) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------------------------------------------
        // LinkedIn
        // ------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Empty input is fine (the field is optional) and yields null. Otherwise the value must be a linkedin.com
        /// address (any sub-domain such as www. or in.) with a path -- "linkedin.com/in/someone" is accepted and
        /// stored as "https://linkedin.com/in/someone". Always stored as https, without query string or fragment
        /// (tracking parameters), and never with a user name / password or a custom port.
        /// </summary>
        public static bool TryNormalizeLinkedInUrl(string? raw, out string? normalized, out string? error)
        {
            normalized = null;
            error = null;

            var value = (raw ?? string.Empty).Trim();
            if (value.Length == 0) return true;

            const string message = "Enter a valid LinkedIn profile address, for example https://www.linkedin.com/in/your-name";

            if (value.Length > MaxLinkedInUrl) { error = $"The LinkedIn address can be at most {MaxLinkedInUrl} characters."; return false; }
            if (value.Any(c => char.IsControl(c) || char.IsWhiteSpace(c) || c == '<' || c == '>' || c == '"' || c == '\\'))
            { error = message; return false; }

            // Be lenient about a missing scheme ("www.linkedin.com/in/x", "linkedin.com/in/x"), but never accept
            // another scheme such as javascript: or data: -- those contain ':' before any '/'.
            if (!value.Contains("://"))
            {
                var firstColon = value.IndexOf(':');
                var firstSlash = value.IndexOf('/');
                if (firstColon >= 0 && (firstSlash < 0 || firstColon < firstSlash)) { error = message; return false; }
                value = "https://" + value;
            }

            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)) { error = message; return false; }

            var schemeOk = uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp;
            var host = uri.Host.ToLowerInvariant();
            var hostOk = host == "linkedin.com" || host.EndsWith(".linkedin.com", StringComparison.Ordinal);
            var pathOk = uri.AbsolutePath.Length > 1;

            if (!schemeOk || !hostOk || !pathOk || !string.IsNullOrEmpty(uri.UserInfo) || !uri.IsDefaultPort)
            { error = message; return false; }

            normalized = $"https://{host}{uri.AbsolutePath}";
            if (normalized.Length > MaxLinkedInUrl) { normalized = null; error = $"The LinkedIn address can be at most {MaxLinkedInUrl} characters."; return false; }
            return true;
        }

        // ------------------------------------------------------------------------------------------------------
        // Photo
        // ------------------------------------------------------------------------------------------------------

        /// <summary>Extension check on the uploaded file name (case-insensitive). The file CONTENT (magic bytes) is
        /// verified separately by FileStorageService; this is the early, cheap rejection.</summary>
        public static bool HasAllowedPhotoExtension(string? fileName)
        {
            var ext = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            return AllowedPhotoExtensions.Contains(ext);
        }

        /// <summary>MIME type declared by the browser. An empty one is tolerated (some clients omit it) because the
        /// extension and the real file content are checked as well; a declared type that is not an allowed image
        /// type is rejected.</summary>
        public static bool IsAllowedPhotoContentType(string? contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType)) return true;
            var mime = contentType.Split(';')[0].Trim().ToLowerInvariant();
            return AllowedPhotoContentTypes.Contains(mime);
        }

        /// <summary>True only for a photo THIS feature uploaded ("/uploads/team-members/{guid}.{ext}"). Only such a
        /// file may ever be deleted by this feature -- never a bundled website image, never a file owned by another
        /// feature, never anything that merely looks similar.</summary>
        public static bool IsOwnPhotoUrl(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith(PhotoUrlPrefix, StringComparison.Ordinal)) return false;
            return OwnFileName.IsMatch(url.Substring(PhotoUrlPrefix.Length));
        }

        /// <summary>True for a photograph bundled with the website ("/assets/team/{file}"). Only the one-time seed
        /// ever writes such a value; admins cannot set it through the API.</summary>
        public static bool IsBundledPhotoUrl(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith(BundledPhotoPrefix, StringComparison.Ordinal)) return false;
            return BundledFileName.IsMatch(url.Substring(BundledPhotoPrefix.Length));
        }

        /// <summary>The URL stored for a stored value that is safe to hand to the public website: an own upload or
        /// a bundled photo. Anything else (a stale or unexpected value) is returned as null, so the website shows the
        /// placeholder avatar instead of a broken or unsafe image URL.</summary>
        public static string? PublicPhotoUrl(string? stored) =>
            IsOwnPhotoUrl(stored) || IsBundledPhotoUrl(stored) ? stored : null;

        /// <summary>Human-readable "5 MB" for error messages.</summary>
        public static string DescribeMaxPhotoSize() => $"{MaxPhotoBytes / (1024 * 1024)} MB";

        /// <summary>The allowed photo types, worded for error messages.</summary>
        public const string AllowedPhotoTypesText = "JPG, JPEG, PNG or WebP";
    }
}
