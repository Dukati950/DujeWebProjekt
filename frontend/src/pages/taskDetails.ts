import { api, ApiError } from "../services/api.js";
import type { TaskDetailResponse, UserResponse } from "../types/dtos.js";
import { STATUSES } from "../types/lookups.js";
import {
  escapeHtml,
  formatDate,
  formatDateOnly,
  friendlyError,
  readNumber,
  readString,
  showError,
} from "../utils/dom.js";

export async function renderTaskDetails(root: HTMLElement, taskId: number): Promise<void> {
  root.innerHTML = `<p class="muted">Loading task…</p>`;

  let task: TaskDetailResponse;
  let assignable: UserResponse[];
  try {
    [task, assignable] = await Promise.all([
      api.tasks.get(taskId),
      api.users.listAssignable(),
    ]);
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) {
      root.innerHTML = `<p class="error-banner">Task not found.</p>
        <p><a href="#/">← Back to dashboard</a></p>`;
    } else {
      root.innerHTML = `<p class="error-banner">${escapeHtml(friendlyError(error))}</p>`;
    }
    return;
  }

  renderTask(root, task, assignable);
}

function renderTask(root: HTMLElement, task: TaskDetailResponse, assignable: UserResponse[]): void {
  const assignedIds = new Set(task.assignments.map((a) => a.userId));
  const candidates = assignable.filter((u) => !assignedIds.has(u.id));
  root.innerHTML = `
    <nav class="breadcrumb">
      <a href="#/">Dashboard</a> ›
      <a href="#/projects/${task.projectId}">${escapeHtml(task.projectName ?? `Project #${task.projectId}`)}</a> ›
      <span>${escapeHtml(task.title)}</span>
    </nav>

    <section class="card">
      <h2>${escapeHtml(task.title)}</h2>
      <p>${escapeHtml(task.description ?? "No description.")}</p>
      <dl class="meta">
        <div><dt>Status</dt><dd>${escapeHtml(task.statusName ?? `#${task.statusId}`)}</dd></div>
        <div><dt>Priority</dt><dd>${escapeHtml(task.priorityName ?? `#${task.priorityId}`)}</dd></div>
        <div><dt>Due</dt><dd>${formatDateOnly(task.dueDate)}</dd></div>
        <div><dt>Created</dt><dd>${formatDate(task.createdAt)}</dd></div>
      </dl>

      <form id="change-status-form" class="inline-form">
        <label>
          Change status
          <select name="statusId">
            ${STATUSES.map((s) => `<option value="${s.id}" ${s.id === task.statusId ? "selected" : ""}>${s.name}</option>`).join("")}
          </select>
        </label>
        <button type="submit" class="secondary">Update status</button>
      </form>
    </section>

    <section class="card">
      <h3>Assignees</h3>
      <ul id="assignees-list" class="plain-list">
        ${task.assignments.length === 0
          ? `<li class="muted">No one assigned yet.</li>`
          : task.assignments
              .map(
                (a) => `
                  <li>
                    <span>${escapeHtml(a.username ?? `#${a.userId}`)}</span>
                    <span class="muted">since ${formatDate(a.assignedAt)}</span>
                    <button class="secondary danger" data-unassign="${a.userId}">Remove</button>
                  </li>`,
              )
              .join("")}
      </ul>
      ${candidates.length === 0
        ? `<p class="muted">All users assigned.</p>`
        : `<form id="assign-form" class="inline-form">
            <label>
              Assign user
              <select name="userId" required>
                ${candidates
                  .map((u) => `<option value="${u.id}">${escapeHtml(u.username)}</option>`)
                  .join("")}
              </select>
            </label>
            <button type="submit" class="secondary">Assign</button>
          </form>`}
    </section>

    <section class="card">
      <h3>Comments</h3>
      <ul id="comments-list" class="plain-list comments">
        ${task.comments.length === 0
          ? `<li class="muted">No comments yet.</li>`
          : task.comments
              .map(
                (c) => `
                  <li>
                    <div class="comment-head">
                      <strong>${escapeHtml(c.username ?? `#${c.userId}`)}</strong>
                      <span class="muted">${formatDate(c.createdAt)}</span>
                      <button class="secondary danger" data-delete-comment="${c.id}">Delete</button>
                    </div>
                    <p>${escapeHtml(c.content)}</p>
                  </li>`,
              )
              .join("")}
      </ul>
      <form id="comment-form" class="inline-form">
        <label class="full">
          Add comment
          <textarea name="content" rows="2" required maxlength="2000"></textarea>
        </label>
        <button type="submit">Post</button>
      </form>
    </section>
  `;

  wireEvents(root, task);
}

function wireEvents(root: HTMLElement, task: TaskDetailResponse): void {
  const refresh = async () => {
    const [fresh, freshAssignable] = await Promise.all([
      api.tasks.get(task.id),
      api.users.listAssignable(),
    ]);
    renderTask(root, fresh, freshAssignable);
  };

  root
    .querySelector<HTMLFormElement>("#change-status-form")
    ?.addEventListener("submit", async (event) => {
      event.preventDefault();
      const form = event.currentTarget as HTMLFormElement;
      const statusId = readNumber(form, "statusId") ?? task.statusId;
      try {
        await api.tasks.changeStatus(task.id, { statusId });
        await refresh();
      } catch (error) {
        showError(root, friendlyError(error));
      }
    });

  root
    .querySelector<HTMLFormElement>("#assign-form")
    ?.addEventListener("submit", async (event) => {
      event.preventDefault();
      const form = event.currentTarget as HTMLFormElement;
      const userId = readNumber(form, "userId");
      if (userId === null) return;
      try {
        await api.tasks.assign(task.id, { userId });
        form.reset();
        await refresh();
      } catch (error) {
        showError(root, friendlyError(error));
      }
    });

  root.querySelectorAll<HTMLButtonElement>("[data-unassign]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const userId = Number.parseInt(btn.dataset.unassign ?? "", 10);
      if (!Number.isFinite(userId)) return;
      try {
        await api.tasks.unassign(task.id, userId);
        await refresh();
      } catch (error) {
        showError(root, friendlyError(error));
      }
    });
  });

  root
    .querySelector<HTMLFormElement>("#comment-form")
    ?.addEventListener("submit", async (event) => {
      event.preventDefault();
      const form = event.currentTarget as HTMLFormElement;
      const content = readString(form, "content");
      if (!content) return;
      try {
        await api.comments.create(task.id, { content, taskItemId: task.id });
        form.reset();
        await refresh();
      } catch (error) {
        showError(root, friendlyError(error));
      }
    });

  root.querySelectorAll<HTMLButtonElement>("[data-delete-comment]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const id = Number.parseInt(btn.dataset.deleteComment ?? "", 10);
      if (!Number.isFinite(id)) return;
      try {
        await api.comments.remove(id);
        await refresh();
      } catch (error) {
        showError(root, friendlyError(error));
      }
    });
  });
}