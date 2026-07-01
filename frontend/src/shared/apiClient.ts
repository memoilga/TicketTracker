const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? "/api";

const csrfCookieName = "csrf-token";
const csrfHeaderName = "X-CSRF-Token";

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  code?: string;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  readonly status: number;
  readonly detail: string;
  readonly code: string | undefined;
  readonly fieldErrors: Record<string, string[]> | undefined;

  constructor(status: number, problem: ProblemDetails | undefined) {
    const message = problem?.detail ?? problem?.title ?? `Request failed with status ${status}.`;
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.detail = message;
    this.code = problem?.code;
    this.fieldErrors = problem?.errors;
  }
}

type HttpMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

function readCsrfToken(): string | null {
  const entries = document.cookie ? document.cookie.split("; ") : [];
  const prefix = `${csrfCookieName}=`;
  for (const entry of entries) {
    if (entry.startsWith(prefix)) {
      return decodeURIComponent(entry.slice(prefix.length));
    }
  }

  return null;
}

async function request<T>(method: HttpMethod, path: string, body?: unknown): Promise<T> {
  const headers: Record<string, string> = {};

  if (body !== undefined) {
    headers["Content-Type"] = "application/json";
  }

  if (method !== "GET") {
    const token = readCsrfToken();
    if (token !== null) {
      headers[csrfHeaderName] = token;
    }
  }

  const response = await fetch(`${apiBaseUrl}${path}`, {
    method,
    credentials: "include",
    headers,
    body: body === undefined ? undefined : JSON.stringify(body)
  });

  if (response.status === 204) {
    return undefined as T;
  }

  const text = await response.text();
  const payload = text.length > 0 ? JSON.parse(text) : undefined;

  if (!response.ok) {
    throw new ApiError(response.status, payload as ProblemDetails | undefined);
  }

  return payload as T;
}

export const api = {
  get: <T>(path: string): Promise<T> => request<T>("GET", path),
  post: <T>(path: string, body?: unknown): Promise<T> => request<T>("POST", path, body),
  put: <T>(path: string, body?: unknown): Promise<T> => request<T>("PUT", path, body),
  patch: <T>(path: string, body?: unknown): Promise<T> => request<T>("PATCH", path, body),
  delete: (path: string): Promise<void> => request<void>("DELETE", path)
};
