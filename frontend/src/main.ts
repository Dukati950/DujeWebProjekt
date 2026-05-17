import { renderAdmin } from "./pages/admin.js";
import { renderDashboard } from "./pages/dashboard.js";
import { renderLogin } from "./pages/login.js";
import { renderProjectDetails } from "./pages/projectDetails.js";
import { renderRegister } from "./pages/register.js";
import { renderTaskDetails } from "./pages/taskDetails.js";
import { api } from "./services/api.js";
import {
  AUTH_EVENT,
  getCurrentUser,
  isAdmin,
  isAuthenticated,
  logout,
} from "./services/auth.js";
import { escapeHtml } from "./utils/dom.js";

type Route =
  | { kind: "dashboard" }
  | { kind: "project"; id: number }
  | { kind: "task"; id: number }
  | { kind: "admin" }
  | { kind: "login" }
  | { kind: "register" }
  | { kind: "notFound" };

const PUBLIC_ROUTES: ReadonlySet<Route["kind"]> = new Set([
  "login",
  "register",
]);
const ADMIN_ROUTES: ReadonlySet<Route["kind"]> = new Set(["admin"]);

const app = document.getElementById("app");
const nav = document.getElementById("app-nav");
if (!app || !nav) {
  throw new Error("App root elements not found.");
}

renderHeader(nav);
window.addEventListener("hashchange", route);
window.addEventListener(AUTH_EVENT, () => {
  renderHeader(nav);
  route();
});
route();

(window as unknown as { api: typeof api }).api = api;

function parseRoute(hash: string): Route {
  const clean = hash.replace(/^#\/?/, "");
  if (clean === "" || clean === "/") return { kind: "dashboard" };
  if (clean === "login") return { kind: "login" };
  if (clean === "register") return { kind: "register" };
  if (clean === "admin") return { kind: "admin" };

  const projectMatch = /^projects\/(\d+)$/.exec(clean);
  if (projectMatch) {
    return { kind: "project", id: Number.parseInt(projectMatch[1]!, 10) };
  }

  const taskMatch = /^tasks\/(\d+)$/.exec(clean);
  if (taskMatch) {
    return { kind: "task", id: Number.parseInt(taskMatch[1]!, 10) };
  }

  return { kind: "notFound" };
}

async function route(): Promise<void> {
  if (!app) return;
  const current = parseRoute(window.location.hash);

  if (!PUBLIC_ROUTES.has(current.kind) && !isAuthenticated()) {
    if (window.location.hash !== "#/login") {
      window.location.hash = "#/login";
      return;
    }
  }

  if (PUBLIC_ROUTES.has(current.kind) && isAuthenticated()) {
    window.location.hash = "#/";
    return;
  }

  if (ADMIN_ROUTES.has(current.kind) && !isAdmin()) {
    app.innerHTML = `
      <p class="error-banner">Admin access required.</p>
      <p><a href="#/">← Back to dashboard</a></p>
    `;
    return;
  }

  switch (current.kind) {
    case "dashboard":
      await renderDashboard(app);
      return;
    case "project":
      await renderProjectDetails(app, current.id);
      return;
    case "task":
      await renderTaskDetails(app, current.id);
      return;
    case "admin":
      await renderAdmin(app);
      return;
    case "login":
      await renderLogin(app);
      return;
    case "register":
      await renderRegister(app);
      return;
    case "notFound":
      app.innerHTML = `
        <p class="error-banner">Page not found.</p>
        <p><a href="#/">← Back to dashboard</a></p>
      `;
  }
}

function renderHeader(nav: HTMLElement): void {
  const user = getCurrentUser();
  if (user) {
    const adminLink = isAdmin()
      ? `<a class="header-link" href="#/admin">User Management</a>`
      : "";
    nav.innerHTML = `
      ${adminLink}
      <span class="auth-user">
        <span class="muted">Signed in as</span>
        <strong>${escapeHtml(user.username)}</strong>
        <span class="role-badge ${user.roleName?.toLowerCase() === "admin" ? "admin" : ""}">${escapeHtml(user.roleName ?? "User")}</span>
      </span>
      <button id="logout-btn" class="secondary">Sign out</button>
    `;
    nav
      .querySelector<HTMLButtonElement>("#logout-btn")
      ?.addEventListener("click", () => {
        logout();
      });
  } else {
    nav.innerHTML = `
      <a class="header-link" href="#/login">Sign in</a>
      <a class="header-link" href="#/register">Register</a>
    `;
  }
}
