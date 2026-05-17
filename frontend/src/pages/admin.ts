import { api, ApiError } from "../services/api.js";
import { getCurrentUser } from "../services/auth.js";
import type { UserResponse } from "../types/dtos.js";
import { ROLES } from "../types/lookups.js";
import {
  escapeHtml,
  formatDate,
  friendlyError,
  showError,
} from "../utils/dom.js";

export async function renderAdmin(root: HTMLElement): Promise<void> {
  root.innerHTML = `
    <nav class="breadcrumb"><a href="#/">← Dashboard</a></nav>
    <section>
      <div class="section-header">
        <h2>User management</h2>
      </div>
      <div id="users-table-wrap">
        <p class="muted">Loading users…</p>
      </div>
    </section>
  `;

  const wrap = root.querySelector<HTMLDivElement>("#users-table-wrap")!;
  await loadUsers(root, wrap);
}

async function loadUsers(root: HTMLElement, wrap: HTMLElement): Promise<void> {
  let users: UserResponse[];
  try {
    users = await api.users.list();
  } catch (error) {
    if (error instanceof ApiError && error.status === 403) {
      wrap.innerHTML = `<p class="error-banner">Admin access required.</p>`;
      return;
    }
    wrap.innerHTML = `<p class="error-banner">${escapeHtml(friendlyError(error))}</p>`;
    return;
  }

  renderTable(root, wrap, users);
}

function renderTable(
  root: HTMLElement,
  wrap: HTMLElement,
  users: UserResponse[],
): void {
  if (users.length === 0) {
    wrap.innerHTML = `<p class="muted">No users yet.</p>`;
    return;
  }

  const me = getCurrentUser();
  const myId = me?.id ?? null;

  wrap.innerHTML = `
    <table class="users-table">
      <thead>
        <tr>
          <th>ID</th>
          <th>Username</th>
          <th>Email</th>
          <th>Role</th>
          <th>Created</th>
          <th class="actions-col">Actions</th>
        </tr>
      </thead>
      <tbody>
        ${users.map((u) => renderRow(u, myId)).join("")}
      </tbody>
    </table>
  `;

  wireRowEvents(root, wrap, users);
}

function renderRow(user: UserResponse, myId: number | null): string {
  const isSelf = myId === user.id;
  const selfBadge = isSelf ? `<span class="role-badge">you</span>` : "";

  const options = ROLES.map(
    (r) =>
      `<option value="${r.id}" ${r.id === user.roleId ? "selected" : ""}>${r.name}</option>`,
  ).join("");

  return `
    <tr data-user-id="${user.id}">
      <td>${user.id}</td>
      <td>${escapeHtml(user.username)} ${selfBadge}</td>
      <td>${escapeHtml(user.email)}</td>
      <td>
        <select data-role-select ${isSelf ? "disabled" : ""}>
          ${options}
        </select>
      </td>
      <td>${formatDate(user.createdAt)}</td>
      ${
        !isSelf
          ? `<td class="actions-col">
        <button
          class="secondary"
          data-save-role
        >Save</button>
        <button
          class="secondary danger"
          data-delete
        >Delete</button>
      </td>`
          : `<td class="actions-col"></td>`
      }
    </tr>
  `;
}

function wireRowEvents(
  root: HTMLElement,
  wrap: HTMLElement,
  users: UserResponse[],
): void {
  const byId = new Map(users.map((u) => [u.id, u]));

  wrap
    .querySelectorAll<HTMLTableRowElement>("tr[data-user-id]")
    .forEach((row) => {
      const userId = Number.parseInt(row.dataset.userId ?? "", 10);
      const user = byId.get(userId);
      if (!user) return;

      const select = row.querySelector<HTMLSelectElement>("[data-role-select]");
      const saveBtn = row.querySelector<HTMLButtonElement>("[data-save-role]");
      const deleteBtn = row.querySelector<HTMLButtonElement>("[data-delete]");

      saveBtn?.addEventListener("click", async () => {
        if (!select) return;
        const roleId = Number.parseInt(select.value, 10);
        if (!Number.isFinite(roleId) || roleId === user.roleId) return;

        saveBtn.disabled = true;
        try {
          await api.users.updateRole(user.id, { roleId });
          await loadUsers(root, wrap);
        } catch (error) {
          showError(root, friendlyError(error));
          saveBtn.disabled = false;
        }
      });

      deleteBtn?.addEventListener("click", async () => {
        if (!confirm(`Delete user "${user.username}"? This cannot be undone.`))
          return;

        deleteBtn.disabled = true;
        try {
          await api.users.remove(user.id);
          await loadUsers(root, wrap);
        } catch (error) {
          showError(root, friendlyError(error));
          deleteBtn.disabled = false;
        }
      });
    });
}
