import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router";
import { beforeEach, describe, expect, it, vi } from "vitest";
import type { Epic, Team } from "../../shared/types";
import { listTeams } from "../teams/teamsApi";
import { listEpics } from "../epics/epicsApi";
import { TicketDetailsPage } from "./TicketDetailsPage";

vi.mock("../teams/teamsApi", async (importActual) => {
  const actual = await importActual<typeof import("../teams/teamsApi")>();
  return { ...actual, listTeams: vi.fn() };
});

vi.mock("../epics/epicsApi", async (importActual) => {
  const actual = await importActual<typeof import("../epics/epicsApi")>();
  return { ...actual, listEpics: vi.fn() };
});

const teams: Team[] = [
  { id: "team-1", name: "Platform", ticketCount: 0, epicCount: 1, createdAtUtc: "2026-06-30T10:00:00Z", modifiedAtUtc: "2026-06-30T10:00:00Z" },
  { id: "team-2", name: "Mobile", ticketCount: 0, epicCount: 1, createdAtUtc: "2026-06-30T10:00:00Z", modifiedAtUtc: "2026-06-30T10:00:00Z" }
];

function epic(id: string, teamId: string, title: string): Epic {
  return { id, teamId, title, description: null, ticketCount: 0, createdAtUtc: "2026-06-30T10:00:00Z", modifiedAtUtc: "2026-06-30T10:00:00Z" };
}

function renderCreatePage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/tickets/new?teamId=team-1"]}>
        <Routes>
          <Route path="/tickets/new" element={<TicketDetailsPage />} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>
  );
}

describe("TicketDetailsPage epic clearing", () => {
  beforeEach(() => {
    vi.mocked(listTeams).mockResolvedValue(teams);
    vi.mocked(listEpics).mockImplementation((teamId: string) => {
      if (teamId === "team-1") {
        return Promise.resolve([epic("epic-a", "team-1", "Epic A")]);
      }

      return Promise.resolve([epic("epic-b", "team-2", "Epic B")]);
    });
  });

  it("clears the selected epic when the team changes", async () => {
    renderCreatePage();

    expect(await screen.findByText("Epic A")).toBeInTheDocument();

    const epicSelect = screen.getByLabelText("Epic") as HTMLSelectElement;
    await userEvent.selectOptions(epicSelect, "epic-a");
    expect(epicSelect.value).toBe("epic-a");

    const teamSelect = screen.getByLabelText("Team") as HTMLSelectElement;
    await userEvent.selectOptions(teamSelect, "team-2");

    await waitFor(() => {
      expect(epicSelect.value).toBe("");
    });
  });
});
