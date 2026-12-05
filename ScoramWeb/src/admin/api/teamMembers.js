import { apiFetch, apiFetchForm } from "../../api/client";

// TEAM MANAGEMENT (admin > Team Management) -- api/admin/team-members*. Every call is checked server-side for the
// ManageTeam permission; the sidebar/route guards are only convenience.

// -> { items:[{id,fullName,designation,photoUrl,biography,message,linkedInUrl,displayOrder,isActive,createdAt,updatedAt}],
//      total, activeCount, inactiveCount, limits:{fullName,designation,biography,message,linkedInUrl,minDisplayOrder,
//      maxDisplayOrder,maxPhotoBytes,allowedPhotoExtensions} }
export function listTeamMembers(token, { signal } = {}) {
  return apiFetch("/api/admin/team-members", { token, signal });
}

export function getTeamMember(token, id, { signal } = {}) {
  return apiFetch(`/api/admin/team-members/${id}`, { token, signal });
}

// Text fields + optional photo travel in ONE multipart request, so a failed save can never leave "details saved,
// photo not". `values` = { fullName, designation, biography, message, linkedInUrl, displayOrder, isActive };
// `photo` = File | null; `removePhoto` = true clears the current photo (edit only, ignored when a photo is sent).
export function buildTeamMemberForm(values, { photo, removePhoto } = {}) {
  const form = new FormData();
  form.append("FullName", values.fullName ?? "");
  form.append("Designation", values.designation ?? "");
  form.append("Biography", values.biography ?? "");
  form.append("Message", values.message ?? "");
  form.append("LinkedInUrl", values.linkedInUrl ?? "");
  form.append("DisplayOrder", String(values.displayOrder ?? ""));
  form.append("IsActive", values.isActive ? "true" : "false");
  if (photo) form.append("Photo", photo);
  else if (removePhoto) form.append("RemovePhoto", "true");
  return form;
}

export function createTeamMember(token, values, { photo } = {}) {
  return apiFetchForm("/api/admin/team-members", { method: "POST", token, formData: buildTeamMemberForm(values, { photo }) });
}

export function updateTeamMember(token, id, values, { photo, removePhoto } = {}) {
  return apiFetchForm(`/api/admin/team-members/${id}`, {
    method: "PUT",
    token,
    formData: buildTeamMemberForm(values, { photo, removePhoto }),
  });
}

export function setTeamMemberStatus(token, id, isActive) {
  return apiFetch(`/api/admin/team-members/${id}/status`, { method: "PATCH", token, body: { isActive } });
}

// Removes the member (and their uploaded photo, if nothing else references it). 204 No Content.
export function deleteTeamMember(token, id) {
  return apiFetch(`/api/admin/team-members/${id}`, { method: "DELETE", token });
}
