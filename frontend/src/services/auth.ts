import type { LoginResponse, UserResponse } from "../types/dtos.js";

const TOKEN_KEY = "taskmanager.token";
const EXPIRES_KEY = "taskmanager.tokenExpiresAt";
const USER_KEY = "taskmanager.user";

export const AUTH_EVENT = "authchange";

export function getToken(): string | null {
  const token = localStorage.getItem(TOKEN_KEY);
  if (!token) return null;
  if (isExpired()) {
    clearAuth();
    return null;
  }
  return token;
}

export function getCurrentUser(): UserResponse | null {
  const raw = localStorage.getItem(USER_KEY);
  if (!raw) return null;
  try {
    return JSON.parse(raw) as UserResponse;
  } catch {
    return null;
  }
}

export function isAuthenticated(): boolean {
  return getToken() !== null;
}

export function isAdmin(): boolean {
  return getCurrentUser()?.roleName === "Admin";
}

export function setAuth(payload: LoginResponse): void {
  localStorage.setItem(TOKEN_KEY, payload.token);
  localStorage.setItem(EXPIRES_KEY, payload.expiresAt);
  localStorage.setItem(USER_KEY, JSON.stringify(payload.user));
  window.dispatchEvent(new CustomEvent(AUTH_EVENT));
}

export function clearAuth(): void {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(EXPIRES_KEY);
  localStorage.removeItem(USER_KEY);
  window.dispatchEvent(new CustomEvent(AUTH_EVENT));
}

export function logout(): void {
  clearAuth();
  redirectToLogin();
}

export function redirectToLogin(): void {
  if (window.location.hash !== "#/login" && window.location.hash !== "#/register") {
    window.location.hash = "#/login";
  }
}

function isExpired(): boolean {
  const expiresAt = localStorage.getItem(EXPIRES_KEY);
  if (!expiresAt) return false;
  const ms = Date.parse(expiresAt);
  if (!Number.isFinite(ms)) return false;
  return ms <= Date.now();
}
