// TEAM MANAGEMENT -- client-side validation for the add/edit form. It mirrors the rules in
// ScoramAPI/Services/TeamMemberRules.cs so the admin gets instant feedback; the SERVER is still the real gate and
// repeats every check (and also checks the real file content), so nothing here is a security boundary.

export const DEFAULT_LIMITS = {
  fullName: 120,
  designation: 120,
  biography: 1000,
  message: 300,
  linkedInUrl: 300,
  minDisplayOrder: 0,
  maxDisplayOrder: 9999,
  maxPhotoBytes: 5 * 1024 * 1024,
  allowedPhotoExtensions: [".jpg", ".jpeg", ".png", ".webp"],
};

export const PHOTO_ACCEPT = ".jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp";
const PHOTO_MIME = ["image/jpeg", "image/png", "image/webp"];

const MARKUP = /[<>]/;
// eslint-disable-next-line no-control-regex
const CONTROL = /[\u0000-\u0008\u000B-\u001F\u007F]/; // line feed (\n) is allowed in multi-line fields only

/** True for an address the server would accept: https (or scheme-less) linkedin.com / *.linkedin.com with a path. */
export function isValidLinkedInUrl(raw) {
  const value = (raw ?? "").trim();
  if (!value) return true; // optional
  if (value.length > 300 || /[\s<>"\\]/.test(value)) return false;
  let candidate = value;
  if (!candidate.includes("://")) {
    const colon = candidate.indexOf(":");
    const slash = candidate.indexOf("/");
    if (colon >= 0 && (slash < 0 || colon < slash)) return false; // javascript:, data: ...
    candidate = `https://${candidate}`;
  }
  let url;
  try {
    url = new URL(candidate);
  } catch {
    return false;
  }
  const host = url.hostname.toLowerCase();
  const hostOk = host === "linkedin.com" || host.endsWith(".linkedin.com");
  return (url.protocol === "https:" || url.protocol === "http:") && hostOk && url.pathname.length > 1 && !url.username && !url.password && !url.port;
}

function fileExtension(name) {
  const i = (name || "").lastIndexOf(".");
  return i < 0 ? "" : name.slice(i).toLowerCase();
}

/** Returns an error message for a chosen photo, or null when it is acceptable. */
export function validatePhotoFile(file, limits = DEFAULT_LIMITS) {
  if (!file) return null;
  if (!limits.allowedPhotoExtensions.includes(fileExtension(file.name))) return "Choose a JPG, JPEG, PNG or WebP image.";
  if (file.type && !PHOTO_MIME.includes(file.type.toLowerCase())) return "Choose a JPG, JPEG, PNG or WebP image.";
  if (file.size > limits.maxPhotoBytes) return `The image is too large. The maximum size is ${Math.round(limits.maxPhotoBytes / (1024 * 1024))} MB.`;
  if (file.size === 0) return "That image file is empty.";
  return null;
}

function checkText(value, label, max, { required, multiline }) {
  let text = (value ?? "").trim();
  if (!text) return required ? `${label} is required.` : null;
  // Same clean-up as the server: a single-line field collapses any whitespace run to one space.
  text = multiline ? text.replace(/\r\n?/g, "\n") : text.replace(/\s+/g, " ");
  if (text.length > max) return `${label} can be at most ${max} characters.`;
  const inspected = multiline ? text.replace(/\n/g, "") : text;
  if (MARKUP.test(inspected) || CONTROL.test(inspected)) {
    return `${label} can't contain the < or > characters or control characters.`;
  }
  return null;
}

/**
 * values: { fullName, designation, biography, message, linkedInUrl, displayOrder (string|number), isActive }
 * Returns { fieldName: "message" } -- empty object when valid.
 */
export function validateTeamMemberForm(values, photo, limits = DEFAULT_LIMITS) {
  const errors = {};
  const set = (key, msg) => { if (msg) errors[key] = msg; };

  set("fullName", checkText(values.fullName, "Full name", limits.fullName, { required: true }));
  set("designation", checkText(values.designation, "Designation", limits.designation, { required: true }));
  set("biography", checkText(values.biography, "Biography", limits.biography, { multiline: true }));
  set("message", checkText(values.message, "Message", limits.message, { multiline: true }));

  if (!isValidLinkedInUrl(values.linkedInUrl)) {
    errors.linkedInUrl = (values.linkedInUrl ?? "").trim().length > limits.linkedInUrl
      ? `The LinkedIn address can be at most ${limits.linkedInUrl} characters.`
      : "Enter a valid LinkedIn profile address, for example https://www.linkedin.com/in/your-name";
  }

  const raw = String(values.displayOrder ?? "").trim();
  if (raw === "") errors.displayOrder = "Display order is required.";
  else if (!/^\d+$/.test(raw) || Number(raw) < limits.minDisplayOrder || Number(raw) > limits.maxDisplayOrder) {
    errors.displayOrder = `Display order must be a whole number from ${limits.minDisplayOrder} to ${limits.maxDisplayOrder}.`;
  }

  if (typeof values.isActive !== "boolean") errors.isActive = "Active status is required.";

  set("photo", validatePhotoFile(photo, limits));
  return errors;
}

/** Next free display order for a new member: one after the highest in use (0 when the list is empty). */
export function nextDisplayOrder(items) {
  if (!items || items.length === 0) return 1;
  return Math.max(...items.map((m) => Number(m.displayOrder) || 0)) + 1;
}

/** Search (name or designation, case-insensitive), status filter and display-order sort, all client-side. */
export function filterTeamMembers(items, { search = "", status = "all", sort = "order-asc" } = {}) {
  const q = search.trim().toLowerCase();
  const rows = items.filter((m) => {
    if (status === "active" && !m.isActive) return false;
    if (status === "inactive" && m.isActive) return false;
    return !q || m.fullName.toLowerCase().includes(q) || m.designation.toLowerCase().includes(q);
  });
  const dir = sort === "order-desc" ? -1 : 1;
  return rows.sort((a, b) => dir * (a.displayOrder - b.displayOrder) || a.fullName.localeCompare(b.fullName));
}
