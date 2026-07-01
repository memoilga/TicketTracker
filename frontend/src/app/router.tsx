import type { ReactElement } from "react";
import { Navigate, Outlet, Route, Routes, useNavigate } from "react-router";
import { LoginPage } from "../features/auth/LoginPage";
import { SignUpPage } from "../features/auth/SignUpPage";
import { VerifyEmailPage } from "../features/auth/VerifyEmailPage";
import { logout } from "../features/auth/authApi";
import { useAuth } from "../features/auth/useAuth";
import { EpicsPage } from "../features/epics/EpicsPage";
import { TeamsPage } from "../features/teams/TeamsPage";
import { BoardPage } from "../features/tickets/BoardPage";
import { TicketDetailsPage } from "../features/tickets/TicketDetailsPage";
import { LoadingState } from "../shared/components/Feedback";
import { TopNav } from "../shared/components/TopNav";

function ProtectedLayout() {
  const { user, isLoading, setUser } = useAuth();
  const navigate = useNavigate();

  if (isLoading) {
    return <LoadingState label="Loading…" />;
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  const handleLogout = async () => {
    await logout();
    setUser(null);
    navigate("/login");
  };

  return (
    <>
      <TopNav userEmail={user.email} onLogout={handleLogout} />
      <main>
        <Outlet />
      </main>
    </>
  );
}

function PublicOnlyRoute({ children }: { children: ReactElement }) {
  const { user, isLoading } = useAuth();

  if (isLoading) {
    return <LoadingState label="Loading…" />;
  }

  if (user) {
    return <Navigate to="/board" replace />;
  }

  return children;
}

export function AppRoutes() {
  return (
    <Routes>
      <Route
        path="/login"
        element={
          <PublicOnlyRoute>
            <LoginPage />
          </PublicOnlyRoute>
        }
      />
      <Route
        path="/signup"
        element={
          <PublicOnlyRoute>
            <SignUpPage />
          </PublicOnlyRoute>
        }
      />
      <Route path="/verify-email" element={<VerifyEmailPage />} />
      <Route element={<ProtectedLayout />}>
        <Route path="/" element={<Navigate to="/board" replace />} />
        <Route path="/board" element={<BoardPage />} />
        <Route path="/teams" element={<TeamsPage />} />
        <Route path="/epics" element={<EpicsPage />} />
        <Route path="/tickets/new" element={<TicketDetailsPage />} />
        <Route path="/tickets/:ticketId" element={<TicketDetailsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/board" replace />} />
    </Routes>
  );
}
