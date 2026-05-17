import type {
  AssignUserRequest,
  ChangeTaskStatusRequest,
  CommentResponse,
  CreateCommentRequest,
  CreateProjectRequest,
  CreateTaskRequest,
  LoginRequest,
  LoginResponse,
  ProjectDetailResponse,
  ProjectResponse,
  RegisterRequest,
  TaskAssignmentResponse,
  TaskDetailResponse,
  TaskResponse,
  UpdateProjectRequest,
  UpdateTaskRequest,
  UpdateUserRoleRequest,
  UserResponse,
} from "../types/dtos.js";
import { clearAuth, getToken, redirectToLogin } from "./auth.js";

const BASE_URL = "http://localhost:5079";

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly body: unknown,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

type HttpMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

interface RequestOptions {
  method?: HttpMethod;
  body?: unknown;
  signal?: AbortSignal;
  anonymous?: boolean;
}

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { method = "GET", body, signal, anonymous = false } = options;

  const headers: Record<string, string> = { Accept: "application/json" };
  if (body !== undefined) {
    headers["Content-Type"] = "application/json";
  }
  if (!anonymous) {
    const token = getToken();
    if (token) {
      headers["Authorization"] = `Bearer ${token}`;
    }
  }

  const response = await fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: body === undefined ? null : JSON.stringify(body),
    signal,
  });

  if (response.status === 401 && !anonymous) {
    clearAuth();
    redirectToLogin();
  }

  if (!response.ok) {
    const errorBody = await safeReadJson(response);
    throw new ApiError(
      extractMessage(errorBody) ?? `${method} ${path} failed with ${response.status}`,
      response.status,
      errorBody,
    );
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

async function safeReadJson(response: Response): Promise<unknown> {
  try {
    return await response.json();
  } catch {
    return null;
  }
}

function extractMessage(body: unknown): string | null {
  if (body && typeof body === "object" && "message" in body) {
    const message = (body as { message: unknown }).message;
    if (typeof message === "string" && message.length > 0) return message;
  }
  return null;
}

export const api = {
  auth: {
    register: (payload: RegisterRequest) =>
      request<UserResponse>("/api/auth/register", {
        method: "POST",
        body: payload,
        anonymous: true,
      }),
    login: (payload: LoginRequest) =>
      request<LoginResponse>("/api/auth/login", {
        method: "POST",
        body: payload,
        anonymous: true,
      }),
  },
  users: {
    list: (signal?: AbortSignal) =>
      request<UserResponse[]>("/api/users", { signal }),
    listAssignable: (signal?: AbortSignal) =>
      request<UserResponse[]>("/api/users/assignable", { signal }),
    updateRole: (id: number, payload: UpdateUserRoleRequest) =>
      request<UserResponse>(`/api/users/${id}/role`, {
        method: "PUT",
        body: payload,
      }),
    remove: (id: number) =>
      request<void>(`/api/users/${id}`, { method: "DELETE" }),
  },
  projects: {
    list: (signal?: AbortSignal) =>
      request<ProjectResponse[]>("/api/projects", { signal }),
    get: (id: number, signal?: AbortSignal) =>
      request<ProjectDetailResponse>(`/api/projects/${id}`, { signal }),
    create: (payload: CreateProjectRequest) =>
      request<ProjectResponse>("/api/projects", { method: "POST", body: payload }),
    update: (id: number, payload: UpdateProjectRequest) =>
      request<ProjectResponse>(`/api/projects/${id}`, { method: "PUT", body: payload }),
    remove: (id: number) =>
      request<void>(`/api/projects/${id}`, { method: "DELETE" }),
  },
  tasks: {
    get: (id: number, signal?: AbortSignal) =>
      request<TaskDetailResponse>(`/api/tasks/${id}`, { signal }),
    create: (projectId: number, payload: CreateTaskRequest) =>
      request<TaskResponse>(`/api/projects/${projectId}/tasks`, {
        method: "POST",
        body: payload,
      }),
    update: (id: number, payload: UpdateTaskRequest) =>
      request<TaskResponse>(`/api/tasks/${id}`, { method: "PUT", body: payload }),
    changeStatus: (id: number, payload: ChangeTaskStatusRequest) =>
      request<TaskResponse>(`/api/tasks/${id}/status`, { method: "PATCH", body: payload }),
    remove: (id: number) =>
      request<void>(`/api/tasks/${id}`, { method: "DELETE" }),
    assign: (id: number, payload: AssignUserRequest) =>
      request<TaskAssignmentResponse>(`/api/tasks/${id}/assign`, {
        method: "POST",
        body: payload,
      }),
    unassign: (id: number, userId: number) =>
      request<void>(`/api/tasks/${id}/assign/${userId}`, { method: "DELETE" }),
  },
  comments: {
    create: (taskId: number, payload: CreateCommentRequest) =>
      request<CommentResponse>(`/api/tasks/${taskId}/comments`, {
        method: "POST",
        body: payload,
      }),
    remove: (id: number) =>
      request<void>(`/api/comments/${id}`, { method: "DELETE" }),
  },
};
