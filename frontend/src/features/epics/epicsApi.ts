import { api } from "../../shared/apiClient";
import type { Epic } from "../../shared/types";

export function epicsQueryKey(teamId: string): (string | null)[] {
  return ["epics", teamId];
}

export interface EpicInput {
  title: string;
  description: string | null;
}

export function listEpics(teamId: string): Promise<Epic[]> {
  return api.get<Epic[]>(`/teams/${teamId}/epics`);
}

export function createEpic(teamId: string, input: EpicInput): Promise<Epic> {
  return api.post<Epic>(`/teams/${teamId}/epics`, input);
}

export function updateEpic(id: string, input: EpicInput): Promise<Epic> {
  return api.put<Epic>(`/epics/${id}`, input);
}

export function deleteEpic(id: string): Promise<void> {
  return api.delete(`/epics/${id}`);
}
