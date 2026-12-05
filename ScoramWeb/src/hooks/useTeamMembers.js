import { getTeamMembers } from "../api/teamMembers";
import { useApiQuery } from "./useApiQuery";

// Loads the public team once per page view. `members` is [] until loaded; `error` is set when the request fails
// (the page then shows a retry message instead of the cards and keeps everything else usable).
export function useTeamMembers() {
  const q = useApiQuery((signal) => getTeamMembers({ signal }), []);
  return {
    members: q.data ?? [],
    loading: q.loading && q.data == null,
    error: q.error,
    reload: q.reload,
  };
}
