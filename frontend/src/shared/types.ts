export type TicketType = "bug" | "feature" | "fix";

export type TicketState =
  | "new"
  | "ready_for_implementation"
  | "in_progress"
  | "ready_for_acceptance"
  | "done";

export interface AuthUser {
  id: string;
  email: string;
  isEmailVerified: boolean;
}

export interface Team {
  id: string;
  name: string;
  ticketCount: number;
  epicCount: number;
  createdAtUtc: string;
  modifiedAtUtc: string;
}

export interface Epic {
  id: string;
  teamId: string;
  title: string;
  description: string | null;
  ticketCount: number;
  createdAtUtc: string;
  modifiedAtUtc: string;
}

export interface TicketCreator {
  id: string;
  email: string;
}

export interface Ticket {
  id: string;
  teamId: string;
  epicId: string | null;
  type: TicketType;
  state: TicketState;
  title: string;
  body: string;
  createdAtUtc: string;
  modifiedAtUtc: string;
  createdBy: TicketCreator;
}

export interface CommentAuthor {
  id: string;
  email: string;
}

export interface Comment {
  id: string;
  body: string;
  createdAtUtc: string;
  author: CommentAuthor;
}

export interface TicketStateOption {
  value: TicketState;
  label: string;
}

export interface TicketTypeOption {
  value: TicketType;
  label: string;
}

export const TICKET_STATES: TicketStateOption[] = [
  { value: "new", label: "New" },
  { value: "ready_for_implementation", label: "Ready for implementation" },
  { value: "in_progress", label: "In progress" },
  { value: "ready_for_acceptance", label: "Ready for acceptance" },
  { value: "done", label: "Done" }
];

export const TICKET_TYPES: TicketTypeOption[] = [
  { value: "bug", label: "Bug" },
  { value: "feature", label: "Feature" },
  { value: "fix", label: "Fix" }
];

export function ticketStateLabel(state: TicketState): string {
  const match = TICKET_STATES.find((option) => option.value === state);
  return match ? match.label : state;
}

export function ticketTypeLabel(type: TicketType): string {
  const match = TICKET_TYPES.find((option) => option.value === type);
  return match ? match.label : type;
}
