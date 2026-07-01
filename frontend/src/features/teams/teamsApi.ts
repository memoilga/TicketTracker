import { api } from "../../shared/apiClient";
import type { Team } from "../../shared/types";

export const teamsQueryKey = ["teams"] as const;

export function listTeams(): Promise<Team[]> {
  return api.get<Team[]>("/teams");
}

export function createTeam(name: string): Promise<Team> {
  return api.post<Team>("/teams", { name });
}

export function renameTeam(id: string, name: string): Promise<Team> {
  return api.put<Team>(`/teams/${id}`, { name });
}

export function deleteTeam(id: string): Promise<void> {
  return api.delete(`/teams/${id}`);
}
