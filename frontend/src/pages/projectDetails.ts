import { api, ApiError } from "../services/api.js";
import type { ProjectDetailResponse, TaskResponse } from "../types/dtos.js";
import { PRIORITIES, STATUSES } from "../types/lookups.js";
import {
  clearBusy,
  escapeHtml,
  formatDate,
  formatDateOnly,
  friendlyError,
  openModal,
  readNumber,
  readOptionalString,
  readString,
  setBusy,
  showError,
  toIsoOrNull,
} from "../utils/dom.js";

export async function renderProjectDetails(
  root: HTMLElement,
  projectId: number,
): Promise<void> {
  root.innerHTML = `<p class="muted">Loading project…</p>`;

  let project: ProjectDetailResponse;
  try {
    project = await api.projects.get(projectId);
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) {
      root.innerHTML = `<p class="error-banner">Project not found.</p>
        <p><a href="#/">← Back to dashboard</a></p>`;
    } else {
      root.innerHTML = `<p class="error-banner">${escapeHtml(friendlyError(error))}</p>`;
    }
    return;
  }

  root.innerHTML = `
    <nav class="breadcrumb"><a href="#/">← Dashboard</a></nav>

    <section class="card">
      <h2>${escapeHtml(project.name)}</h2>
      <p class="muted">${escapeHtml(project.description ?? "No description.")}</p>
      <dl class="meta">
        <div><dt>Owner</dt><dd>${escapeHtml(project.ownerUsername ?? "Unknown")}</dd></div>
        <div><dt>Created</dt><dd>${formatDate(project.createdAt)}</dd></div>
        <div><dt>Deadline</dt><dd>${formatDateOnly(project.deadline)}</dd></div>
      </dl>
    </section>

    <section>
      <div class="section-header">
        <h3>Tasks</h3>
        <button type="button" class="add-card compact" id="open-create-task">
          <span class="add-icon" aria-hidden="true">+</span>
          <span>New task</span>
        </button>
      </div>
      <div id="tasks-board" class="board"></div>
    </section>
  `;

  const boardEl = root.querySelector<HTMLDivElement>("#tasks-board")!;
  const ownerLabel = project.ownerUsername ?? "Unknown";
  renderBoard(boardEl, project.tasks, ownerLabel);

  const addBtn = root.querySelector<HTMLButtonElement>("#open-create-task")!;
  addBtn.addEventListener("click", () =>
    openCreateTaskModal(boardEl, projectId),
  );
}

function openCreateTaskModal(boardEl: HTMLElement, projectId: number): void {
  const formEl = document.createElement("form");
  formEl.className = "form-grid";
  formEl.innerHTML = `
    <label>
      Title
      <input name="title" required minlength="3" maxlength="30" autocomplete="off" />
    </label>
    <label>
      Priority
      <select name="priorityId">
        ${PRIORITIES.map((p) => `<option value="${p.id}" ${p.id === 2 ? "selected" : ""}>${p.name}</option>`).join("")}
      </select>
    </label>
    <label class="full">
      Description
      <textarea name="description" rows="2" maxlength="4000"></textarea>
    </label>
    <label>
      Status
      <select name="statusId">
        ${STATUSES.map((s) => `<option value="${s.id}">${s.name}</option>`).join("")}
      </select>
    </label>
    <label>
      Due date
      <input name="dueDate" type="date" />
    </label>
    <div class="form-actions">
      <button type="submit">Create</button>
    </div>
  `;

  const modal = openModal("Create task", formEl);
  const submitBtn = formEl.querySelector<HTMLButtonElement>(
    "button[type=submit]",
  )!;

  formEl.addEventListener("submit", async (event) => {
    event.preventDefault();
    const title = readString(formEl, "title");
    if (!title) return;
    if (title.length < 3 || title.length > 30) {
      const errorHost = formEl.parentElement ?? formEl;
      showError(errorHost, "Title must be between 3 and 30 characters.");
      return;
    }
    const statusId = readNumber(formEl, "statusId") ?? 1;
    const priorityId = readNumber(formEl, "priorityId") ?? 2;

    setBusy(submitBtn, "Creating…");
    try {
      await api.tasks.create(projectId, {
        title,
        description: readOptionalString(formEl, "description"),
        projectId,
        statusId,
        priorityId,
        dueDate: toIsoOrNull(readString(formEl, "dueDate")),
      });
      modal.close();
      const refreshed = await api.projects.get(projectId);
      renderBoard(
        boardEl,
        refreshed.tasks,
        refreshed.ownerUsername ?? "Unknown",
      );
    } catch (error) {
      clearBusy(submitBtn);
      const errorHost = formEl.parentElement ?? formEl;
      showError(errorHost, friendlyError(error));
    }
  });
}

function renderBoard(
  boardEl: HTMLElement,
  tasks: readonly TaskResponse[],
  ownerLabel: string,
): void {
  const columns = STATUSES.map((status) => {
    const tasksInColumn = tasks.filter((t) => t.statusId === status.id);
    const cards = tasksInColumn
      .map(
        (t) => `
          <a class="card task-card priority-${t.priorityId}" href="#/tasks/${t.id}">
            <h4>${escapeHtml(t.title)}</h4>
            <p class="muted">${escapeHtml(truncate(t.description, 120))}</p>
            <dl class="meta">
              <div><dt>Owner</dt><dd>${escapeHtml(ownerLabel)}</dd></div>
              <div><dt>Priority</dt><dd>${escapeHtml(t.priorityName ?? `#${t.priorityId}`)}</dd></div>
              <div><dt>Due</dt><dd>${formatDateOnly(t.dueDate)}</dd></div>
            </dl>
          </a>`,
      )
      .join("");
    return `
      <div class="column">
        <h4 class="column-title">${status.name} <span class="muted">(${tasksInColumn.length})</span></h4>
        ${cards || `<p class="muted">No tasks.</p>`}
      </div>
    `;
  }).join("");
  boardEl.innerHTML = columns;
}

function truncate(value: string | null, max: number): string {
  if (!value) return "No description.";
  return value.length <= max ? value : `${value.slice(0, max - 1)}…`;
}
