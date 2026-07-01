import { useDroppable } from "@dnd-kit/core";
import { SortableContext, verticalListSortingStrategy } from "@dnd-kit/sortable";
import type { Ticket, TicketState } from "../../../shared/types";
import { TicketCard } from "./TicketCard";
import styles from "./KanbanColumn.module.css";

interface KanbanColumnProps {
  state: TicketState;
  label: string;
  tickets: Ticket[];
  epicNameById: Map<string, string>;
  onOpenTicket: (ticketId: string) => void;
}

export function columnDroppableId(state: TicketState): string {
  return `column:${state}`;
}

export function KanbanColumn({ state, label, tickets, epicNameById, onOpenTicket }: KanbanColumnProps) {
  const { setNodeRef, isOver } = useDroppable({ id: columnDroppableId(state) });
  const ids = tickets.map((ticket) => ticket.id);

  return (
    <section className={styles.column}>
      <header className={styles.header}>
        <span>{label}</span>
        <span className={styles.count}>{tickets.length}</span>
      </header>
      <div ref={setNodeRef} className={isOver ? `${styles.body} ${styles.bodyOver}` : styles.body}>
        <SortableContext items={ids} strategy={verticalListSortingStrategy}>
          {tickets.map((ticket) => (
            <TicketCard
              key={ticket.id}
              ticket={ticket}
              epicName={ticket.epicId ? epicNameById.get(ticket.epicId) ?? null : null}
              onOpen={onOpenTicket}
            />
          ))}
        </SortableContext>
        {tickets.length === 0 ? <p className={styles.empty}>No tickets</p> : null}
      </div>
    </section>
  );
}
