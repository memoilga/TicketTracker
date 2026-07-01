import { BrowserRouter } from "react-router";
import { AuthProvider } from "./AuthProvider";
import { QueryProvider } from "./QueryProvider";
import { AppRoutes } from "./router";

export function App() {
  return (
    <QueryProvider>
      <BrowserRouter>
        <AuthProvider>
          <AppRoutes />
        </AuthProvider>
      </BrowserRouter>
    </QueryProvider>
  );
}
