import { apiFetch } from "./client";

// PUBLIC team members -- see ScoramAPI/Controllers/TeamMembersController.cs (PublicTeamMembersController).
// GET /api/team-members -> [{ id, fullName, designation, photoUrl, biography, message, linkedInUrl }]
// Anonymous, active members only, already in display order. Returns [] for anything that isn't an array so the
// page never has to guard against a malformed response.
export async function getTeamMembers({ signal } = {}) {
  const data = await apiFetch("/api/team-members", { signal });
  return Array.isArray(data) ? data.filter((m) => m && typeof m === "object" && m.id && m.fullName) : [];
}
