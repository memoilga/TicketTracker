import { api, ApiError } from "../../shared/apiClient";
import type { AuthUser } from "../../shared/types";

export const authQueryKey = ["auth", "me"] as const;

export interface Credentials {
  email: string;
  password: string;
}

export async function fetchCurrentUser(): Promise<AuthUser | null> {
  try {
    return await api.get<AuthUser>("/auth/me");
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      return null;
    }

    throw error;
  }
}

export function login(credentials: Credentials): Promise<AuthUser> {
  return api.post<AuthUser>("/auth/login", credentials);
}

export function signUp(credentials: Credentials): Promise<void> {
  return api.post<void>("/auth/signup", credentials);
}

export function logout(): Promise<void> {
  return api.post<void>("/auth/logout");
}

export function verifyEmail(token: string): Promise<void> {
  return api.post<void>("/auth/verify-email", { token });
}

export function resendVerification(email: string): Promise<void> {
  return api.post<void>("/auth/resend-verification", { email });
}
