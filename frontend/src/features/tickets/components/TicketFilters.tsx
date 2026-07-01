import { Button } from "../../../shared/components/Button";
import type { Epic, TicketType } from "../../../shared/types";
import { TICKET_TYPES } from "../../../shared/types";
import type { TicketFilters as Filters } from "../ticketsApi";
import styles from "./TicketFilters.module.css";

interface TicketFiltersProps {
  filters: Filters;
  epics: Epic[];
  count: number;
  onChange: (filters: Filters) => void;
  onClear: () => void;
}

export function TicketFilters({ filters, epics, count, onChange, onClear }: TicketFiltersProps) {
  return (
    <div className={styles.filters}>
      <input
        className={styles.search}
        type="search"
        placeholder="Search by title"
        value={filters.search}
        onChange={(event) => onChange({ ...filters, search: event.target.value })}
        aria-label="Search tickets"
      />
      <select
        className={styles.select}
        value={filters.type}
        onChange={(event) => onChange({ ...filters, type: event.target.value as TicketType | "" })}
        aria-label="Filter by type"
      >
        <option value="">All types</option>
        {TICKET_TYPES.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
      <select
        className={styles.select}
        value={filters.epicId}
        onChange={(event) => onChange({ ...filters, epicId: event.target.value })}
        aria-label="Filter by epic"
      >
        <option value="">All epics</option>
        {epics.map((epic) => (
          <option key={epic.id} value={epic.id}>
            {epic.title}
          </option>
        ))}
      </select>
      <Button variant="secondary" onClick={onClear}>
        Clear
      </Button>
      <span className={styles.count}>
        {count} {count === 1 ? "ticket" : "tickets"}
      </span>
    </div>
  );
}
