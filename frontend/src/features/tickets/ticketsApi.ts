import { api } from "../../shared/apiClient";
import type { Comment, Ticket, TicketState, TicketType } from "../../shared/types";

export interface TicketFilters {
  type: TicketType | "";
  epicId: string;
  search: string;
}

export const emptyTicketFilters: TicketFilters = {
  type: "",
  epicId: "",
  search: ""
};

export function ticketsQueryKey(teamId: string, filters: TicketFilters): unknown[] {
  return ["tickets", teamId, filters];
}

export function ticketQueryKey(ticketId: string): unknown[] {
  return ["ticket", ticketId];
}

export function commentsQueryKey(ticketId: string): unknown[] {
  return ["comments", ticketId];
}

export function listTickets(teamId: string, filters: TicketFilters): Promise<Ticket[]> {
  const params = new URLSearchParams();
  if (filters.type !== "") {
    params.set("type", filters.type);
  }

  if (filters.epicId !== "") {
    params.set("epicId", filters.epicId);
  }

  const trimmedSearch = filters.search.trim();
  if (trimmedSearch.length > 0) {
    params.set("search", trimmedSearch);
  }

  const queryString = params.toString();
  const suffix = queryString.length > 0 ? `?${queryString}` : "";
  return api.get<Ticket[]>(`/teams/${teamId}/tickets${suffix}`);
}

export function getTicket(ticketId: string): Promise<Ticket> {
  return api.get<Ticket>(`/tickets/${ticketId}`);
}

export interface CreateTicketInput {
  type: TicketType;
  epicId: string | null;
  title: string;
  body: string;
}

export function createTicket(teamId: string, input: CreateTicketInput): Promise<Ticket> {
  return api.post<Ticket>(`/teams/${teamId}/tickets`, input);
}

export interface UpdateTicketInput {
  teamId: string;
  epicId: string | null;
  type: TicketType;
  state: TicketState;
  title: string;
  body: string;
}

export function updateTicket(ticketId: string, input: UpdateTicketInput): Promise<Ticket> {
  return api.put<Ticket>(`/tickets/${ticketId}`, input);
}

export function updateTicketState(ticketId: string, state: TicketState): Promise<Ticket> {
  return api.patch<Ticket>(`/tickets/${ticketId}/state`, { state });
}

export function deleteTicket(ticketId: string): Promise<void> {
  return api.delete(`/tickets/${ticketId}`);
}

export function listComments(ticketId: string): Promise<Comment[]> {
  return api.get<Comment[]>(`/tickets/${ticketId}/comments`);
}

export function addComment(ticketId: string, body: string): Promise<Comment> {
  return api.post<Comment>(`/tickets/${ticketId}/comments`, { body });
}
