import { useQuery, useQueryClient } from "@tanstack/react-query";
import { createContext } from "react";
import type { ReactNode } from "react";
import { authQueryKey, fetchCurrentUser } from "../features/auth/authApi";
import type { AuthUser } from "../shared/types";

export interface AuthContextValue {
  user: AuthUser | null;
  isLoading: boolean;
  setUser: (user: AuthUser | null) => void;
  refresh: () => Promise<void>;
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined);

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const queryClient = useQueryClient();

  const { data, isLoading } = useQuery({
    queryKey: authQueryKey,
    queryFn: fetchCurrentUser,
    staleTime: Number.POSITIVE_INFINITY,
    retry: false
  });

  const value: AuthContextValue = {
    user: data ?? null,
    isLoading,
    setUser: (user) => {
      queryClient.setQueryData(authQueryKey, user);
    },
    refresh: async () => {
      await queryClient.invalidateQueries({ queryKey: authQueryKey });
    }
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
