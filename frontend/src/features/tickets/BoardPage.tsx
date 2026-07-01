import { DndContext, PointerSensor, closestCorners, useSensor, useSensors } from "@dnd-kit/core";
import type { DragEndEvent } from "@dnd-kit/core";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useEffect, useMemo, useState } from "react";
import { useNavigate, useSearchParams } from "react-router";
import { Button } from "../../shared/components/Button";
import { EmptyState, ErrorState, LoadingState } from "../../shared/components/Feedback";
import type { Ticket, TicketState } from "../../shared/types";
import { TICKET_STATES } from "../../shared/types";
import { epicsQueryKey, listEpics } from "../epics/epicsApi";
import { listTeams, teamsQueryKey } from "../teams/teamsApi";
import { KanbanColumn } from "./components/KanbanColumn";
import { TicketFilters } from "./components/TicketFilters";
import { emptyTicketFilters, listTickets, ticketsQueryKey, updateTicketState } from "./ticketsApi";
import type { TicketFilters as Filters } from "./ticketsApi";
import styles from "./components/board.module.css";

export function BoardPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [searchParams, setSearchParams] = useSearchParams();
  const teamId = searchParams.get("teamId") ?? "";

  const [filters, setFilters] = useState<Filters>(emptyTicketFilters);
  const [dragError, setDragError] = useState<string | null>(null);

  const teamsQuery = useQuery({ queryKey: teamsQueryKey, queryFn: listTeams });

  useEffect(() => {
    if (teamId === "" && teamsQuery.data && teamsQuery.data.length > 0) {
      setSearchParams({ teamId: teamsQuery.data[0].id }, { replace: true });
    }
  }, [teamId, teamsQuery.data, setSearchParams]);

  const epicsQuery = useQuery({
    queryKey: epicsQueryKey(teamId),
    queryFn: () => listEpics(teamId),
    enabled: teamId !== ""
  });

  const queryKey = ticketsQueryKey(teamId, filters);
  const ticketsQuery = useQuery({
    queryKey,
    queryFn: () => listTickets(teamId, filters),
    enabled: teamId !== ""
  });

  const sensors = useSensors(useSensor(PointerSensor, { activationConstraint: { distance: 5 } }));

  const epicNameById = useMemo(() => {
    const map = new Map<string, string>();
    for (const epic of epicsQuery.data ?? []) {
      map.set(epic.id, epic.title);
    }

    return map;
  }, [epicsQuery.data]);

  const tickets = ticketsQuery.data ?? [];

  const patchMutation = useMutation({
    mutationFn: (input: { id: string; state: TicketState }) => updateTicketState(input.id, input.state),
    onMutate: async (input) => {
      await queryClient.cancelQueries({ queryKey });
      const previous = queryClient.getQueryData<Ticket[]>(queryKey);
      queryClient.setQueryData<Ticket[]>(queryKey, (old) =>
        old ? old.map((ticket) => (ticket.id === input.id ? { ...ticket, state: input.state } : ticket)) : old
      );
      return { previous };
    },
    onError: (_error, _input, context) => {
      if (context?.previous) {
        queryClient.setQueryData(queryKey, context.previous);
      }

      setDragError("Could not move the ticket. It has been returned to its previous column.");
    },
    onSuccess: () => setDragError(null),
    onSettled: () => queryClient.invalidateQueries({ queryKey })
  });

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;
    if (!over) {
      return;
    }

    const activeId = String(active.id);
    const ticket = tickets.find((item) => item.id === activeId);
    if (!ticket) {
      return;
    }

    const targetState = resolveTargetState(String(over.id), tickets);
    if (targetState === null || targetState === ticket.state) {
      return;
    }

    patchMutation.mutate({ id: activeId, state: targetState });
  };

  if (teamsQuery.isLoading) {
    return <LoadingState label="Loading board…" />;
  }

  if (teamsQuery.isSuccess && teamsQuery.data.length === 0) {
    return <EmptyState message="No teams yet — create a team before adding tickets." />;
  }

  return (
    <div className={styles.page}>
      <div className={styles.header}>
        <h1>Board</h1>
        <select
          className={styles.teamSelect}
          value={teamId}
          onChange={(event) => setSearchParams({ teamId: event.target.value })}
          aria-label="Team"
        >
          {teamsQuery.data?.map((team) => (
            <option key={team.id} value={team.id}>
              {team.name}
            </option>
          ))}
        </select>
        <div className={styles.spacer} />
        <Button onClick={() => navigate(`/tickets/new?teamId=${teamId}`)} disabled={teamId === ""}>
          New ticket
        </Button>
      </div>

      <TicketFilters
        filters={filters}
        epics={epicsQuery.data ?? []}
        count={tickets.length}
        onChange={setFilters}
        onClear={() => setFilters(emptyTicketFilters)}
      />

      {dragError ? <p className={styles.dragError}>{dragError}</p> : null}

      {ticketsQuery.isLoading ? <LoadingState label="Loading tickets…" /> : null}
      {ticketsQuery.isError ? (
        <ErrorState message="Could not load tickets." onRetry={() => ticketsQuery.refetch()} />
      ) : null}

      {ticketsQuery.isSuccess ? (
        <DndContext sensors={sensors} collisionDetection={closestCorners} onDragEnd={handleDragEnd}>
          <div className={styles.boardScroll}>
            <div className={styles.board}>
              {TICKET_STATES.map((option) => (
                <KanbanColumn
                  key={option.value}
                  state={option.value}
                  label={option.label}
                  tickets={tickets.filter((ticket) => ticket.state === option.value)}
                  epicNameById={epicNameById}
                  onOpenTicket={(ticketId) => navigate(`/tickets/${ticketId}`)}
                />
              ))}
            </div>
          </div>
        </DndContext>
      ) : null}
    </div>
  );
}

function resolveTargetState(overId: string, tickets: Ticket[]): TicketState | null {
  const columnPrefix = "column:";
  if (overId.startsWith(columnPrefix)) {
    return overId.slice(columnPrefix.length) as TicketState;
  }

  const overTicket = tickets.find((ticket) => ticket.id === overId);
  return overTicket ? overTicket.state : null;
}
