import { api } from "../services/api.js";
import type { ProjectResponse } from "../types/dtos.js";
import {
  clearBusy,
  escapeHtml,
  formatDateOnly,
  friendlyError,
  openModal,
  readOptionalString,
  readString,
  setBusy,
  showError,
  toIsoOrNull,
} from "../utils/dom.js";

export async function renderDashboard(root: HTMLElement): Promise<void> {
  root.innerHTML = `
    <section>
      <div class="section-header">
        <h2>Projects</h2>
      </div>
      <div id="projects-list" class="list-grid">
        <p class="muted">Loading…</p>
      </div>
    </section>
  `;

  const listEl = root.querySelector<HTMLDivElement>("#projects-list")!;
  await loadProjects(listEl);
}

async function loadProjects(listEl: HTMLElement): Promise<void> {
  try {
    const projects = await api.projects.list();
    renderList(listEl, projects);
  } catch (error) {
    listEl.innerHTML = `<p class="error-banner">${escapeHtml(friendlyError(error))}</p>`;
  }
}

function renderList(listEl: HTMLElement, projects: ProjectResponse[]): void {
  const cards = projects
    .map(
      (p) => `
      <a class="card project-card" href="#/projects/${p.id}">
        <h3>${escapeHtml(p.name)}</h3>
        <p class="muted">${escapeHtml(p.description ?? "No description.")}</p>
        <dl class="meta">
          <div><dt>Owner</dt><dd>${escapeHtml(p.ownerUsername ?? "Unknown")}</dd></div>
          <div><dt>Deadline</dt><dd>${formatDateOnly(p.deadline)}</dd></div>
        </dl>
      </a>
    `,
    )
    .join("");

  const addCard = `
    <button type="button" class="add-card" id="open-create-project">
      <span class="add-icon" aria-hidden="true">+</span>
      <span>New project</span>
    </button>
  `;

  listEl.innerHTML = cards + addCard;

  const addBtn = listEl.querySelector<HTMLButtonElement>(
    "#open-create-project",
  )!;
  addBtn.addEventListener("click", () => openCreateProjectModal(listEl));
}

function openCreateProjectModal(listEl: HTMLElement): void {
  const formEl = document.createElement("form");
  formEl.className = "form-grid";
  formEl.innerHTML = `
    <label>
      Name
      <input name="name" required minlength="3" maxlength="30" autocomplete="off" />
    </label>
    <label>
      Deadline
      <input name="deadline" type="date" />
    </label>
    <label class="full">
      Description
      <textarea name="description" rows="2" maxlength="500"></textarea>
    </label>
    <div class="form-actions">
      <button type="submit">Create</button>
    </div>
  `;

  const modal = openModal("Create project", formEl);
  const submitBtn = formEl.querySelector<HTMLButtonElement>(
    "button[type=submit]",
  )!;

  formEl.addEventListener("submit", async (event) => {
    event.preventDefault();
    const name = readString(formEl, "name");
    if (!name) return;
    if (name.length < 3 || name.length > 30) {
      const errorHost = formEl.parentElement ?? formEl;
      showError(errorHost, "Name must be between 3 and 30 characters.");
      return;
    }
    const description = readOptionalString(formEl, "description");
    if (description && description.length > 500) {
      const errorHost = formEl.parentElement ?? formEl;
      showError(errorHost, "Description must be at most 500 characters.");
      return;
    }

    setBusy(submitBtn, "Creating…");
    try {
      await api.projects.create({
        name,
        description,
        deadline: toIsoOrNull(readString(formEl, "deadline")),
      });
      modal.close();
      await loadProjects(listEl);
    } catch (error) {
      clearBusy(submitBtn);
      const errorHost = formEl.parentElement ?? formEl;
      showError(errorHost, friendlyError(error));
    }
  });
}
