import { API_BASE_URL } from "../api/client";

// OUR TEAM -- turns the PhotoUrl the API stores for a team member into something an <img> can load.
// The API only ever returns one of:
//   "/uploads/team-members/{file}"  -> uploaded from Admin > Team Management; served by the API, so it needs the
//                                      API origin in front of it;
//   "/assets/team/{file}"           -> a photograph bundled with the website itself (the original founder photos);
//                                      same origin as the page, used as-is;
//   null                            -> no photo: the placeholder avatar is shown.
// Anything else (an external address, a path with "..", another folder) is refused here as well, so the page can
// never be made to load an arbitrary image even if a bad value ever reached the database.
const UPLOADED_PREFIX = "/uploads/team-members/";
const BUNDLED_PREFIX = "/assets/team/";
const FILE_NAME = /^[A-Za-z0-9][A-Za-z0-9._-]*\.(jpg|jpeg|png|webp)$/i;

function isSafeFile(url, prefix) {
  if (!url.startsWith(prefix)) return false;
  return FILE_NAME.test(url.slice(prefix.length));
}

/** Absolute/same-origin image URL for a stored team photo, or null when there is none or it isn't acceptable. */
export function resolveTeamPhotoUrl(photoUrl, apiBase = API_BASE_URL) {
  if (typeof photoUrl !== "string") return null;
  const url = photoUrl.trim();
  if (isSafeFile(url, UPLOADED_PREFIX)) return `${apiBase}${url}`;
  if (isSafeFile(url, BUNDLED_PREFIX)) return url;
  return null;
}

/** A LinkedIn profile address that is safe to put in an <a href>: https and a linkedin.com host only, else null.
 * (The API enforces the same rule when saving; this is the second line of defence on the page.) */
export function safeLinkedInUrl(value) {
  if (typeof value !== "string") return null;
  try {
    const u = new URL(value);
    const host = u.hostname.toLowerCase();
    if (u.protocol !== "https:" || !(host === "linkedin.com" || host.endsWith(".linkedin.com"))) return null;
    return u.href;
  } catch {
    return null;
  }
}
