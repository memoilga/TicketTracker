import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router";
import { beforeEach, describe, expect, it, vi } from "vitest";
import type { Team } from "../../shared/types";
import type { Ticket } from "../../shared/types";
import { listTeams } from "../teams/teamsApi";
import { listEpics } from "../epics/epicsApi";
import { BoardPage } from "./BoardPage";
import { listTickets } from "./ticketsApi";
import type { TicketFilters } from "./ticketsApi";

vi.mock("../teams/teamsApi", async (importActual) => {
  const actual = await importActual<typeof import("../teams/teamsApi")>();
  return { ...actual, listTeams: vi.fn() };
});

vi.mock("../epics/epicsApi", async (importActual) => {
  const actual = await importActual<typeof import("../epics/epicsApi")>();
  return { ...actual, listEpics: vi.fn() };
});

vi.mock("./ticketsApi", async (importActual) => {
  const actual = await importActual<typeof import("./ticketsApi")>();
  return { ...actual, listTickets: vi.fn() };
});

const team: Team = {
  id: "team-1",
  name: "Platform",
  ticketCount: 2,
  epicCount: 0,
  createdAtUtc: "2026-06-30T10:00:00Z",
  modifiedAtUtc: "2026-06-30T10:00:00Z"
};

function ticket(id: string, title: string): Ticket {
  return {
    id,
    teamId: "team-1",
    epicId: null,
    type: "bug",
    state: "new",
    title,
    body: "Body",
    createdAtUtc: "2026-06-30T10:00:00Z",
    modifiedAtUtc: "2026-06-30T10:00:00Z",
    createdBy: { id: "user-1", email: "user@example.com" }
  };
}

const allTickets = [ticket("ticket-1", "Alpha bug"), ticket("ticket-2", "Beta issue")];

function renderBoard() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/board?teamId=team-1"]}>
        <BoardPage />
      </MemoryRouter>
    </QueryClientProvider>
  );
}

describe("BoardPage filtering", () => {
  beforeEach(() => {
    vi.mocked(listTeams).mockResolvedValue([team]);
    vi.mocked(listEpics).mockResolvedValue([]);
    vi.mocked(listTickets).mockImplementation((_teamId: string, filters: TicketFilters) => {
      const search = filters.search.trim().toLowerCase();
      const filtered = search.length === 0 ? allTickets : allTickets.filter((item) => item.title.toLowerCase().includes(search));
      return Promise.resolve(filtered);
    });
  });

  it("shows all tickets initially and narrows them by the search box", async () => {
    renderBoard();

    expect(await screen.findByText("Alpha bug")).toBeInTheDocument();
    expect(await screen.findByText("Beta issue")).toBeInTheDocument();

    await userEvent.type(screen.getByLabelText("Search tickets"), "Alpha");

    await waitFor(() => {
      expect(screen.queryByText("Beta issue")).not.toBeInTheDocument();
    });
    expect(screen.getByText("Alpha bug")).toBeInTheDocument();
  });
});
