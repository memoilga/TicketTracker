import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { formatRelativeTime } from "../../../shared/format";
import type { Ticket, TicketType } from "../../../shared/types";
import { ticketTypeLabel } from "../../../shared/types";
import styles from "./TicketCard.module.css";

interface TicketCardProps {
  ticket: Ticket;
  epicName: string | null;
  onOpen: (ticketId: string) => void;
}

const typeClassName: Record<TicketType, string> = {
  bug: styles.typeBug,
  feature: styles.typeFeature,
  fix: styles.typeFix
};

export function TicketCard({ ticket, epicName, onOpen }: TicketCardProps) {
  const { attributes, listeners, setNodeRef, transform, transition, isDragging } = useSortable({ id: ticket.id });

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1
  };

  return (
    <div
      ref={setNodeRef}
      style={style}
      className={styles.card}
      onClick={() => onOpen(ticket.id)}
      {...attributes}
      {...listeners}
    >
      <div className={styles.cardHeader}>
        <span className={`${styles.badge} ${typeClassName[ticket.type]}`}>{ticketTypeLabel(ticket.type)}</span>
      </div>
      <div className={styles.title}>{ticket.title}</div>
      <div className={styles.footer}>
        <span className={styles.epic}>{epicName ? `Epic: ${epicName}` : ""}</span>
        <span className={styles.time}>{formatRelativeTime(ticket.modifiedAtUtc)}</span>
      </div>
    </div>
  );
}
