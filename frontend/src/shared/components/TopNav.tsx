import { NavLink } from "react-router";
import { Button } from "./Button";
import styles from "./TopNav.module.css";

interface TopNavProps {
  userEmail: string;
  onLogout: () => void;
}

function linkClassName({ isActive }: { isActive: boolean }): string {
  return isActive ? `${styles.link} ${styles.activeLink}` : styles.link;
}

export function TopNav({ userEmail, onLogout }: TopNavProps) {
  return (
    <header className={styles.nav}>
      <div className={styles.brand}>Ticket Tracker</div>
      <nav className={styles.links}>
        <NavLink to="/board" className={linkClassName}>
          Board
        </NavLink>
        <NavLink to="/teams" className={linkClassName}>
          Teams
        </NavLink>
        <NavLink to="/epics" className={linkClassName}>
          Epics
        </NavLink>
      </nav>
      <div className={styles.account}>
        <span className={styles.email}>{userEmail}</span>
        <Button variant="secondary" onClick={onLogout}>
          Log out
        </Button>
      </div>
    </header>
  );
}
