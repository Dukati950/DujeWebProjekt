export function escapeHtml(value: string | null | undefined): string {
  if (value === null || value === undefined) return "";
  return String(value)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#39;");
}

export function formatDate(iso: string | null | undefined): string {
  if (!iso) return "—";
  const date = new Date(iso);
  return Number.isNaN(date.getTime()) ? iso : date.toLocaleString();
}

export function formatDateOnly(iso: string | null | undefined): string {
  if (!iso) return "—";
  const date = new Date(iso);
  return Number.isNaN(date.getTime()) ? iso : date.toLocaleDateString();
}

export function toIsoOrNull(value: string): string | null {
  if (!value) return null;
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? null : date.toISOString();
}

export function readNumber(form: HTMLFormElement, name: string): number | null {
  const el = form.elements.namedItem(name) as HTMLInputElement | null;
  if (!el) return null;
  const parsed = Number.parseInt(el.value, 10);
  return Number.isFinite(parsed) ? parsed : null;
}

export function readString(form: HTMLFormElement, name: string): string {
  const el = form.elements.namedItem(name) as HTMLInputElement | null;
  return el ? el.value.trim() : "";
}

export function readOptionalString(form: HTMLFormElement, name: string): string | null {
  const value = readString(form, name);
  return value.length > 0 ? value : null;
}

export function showError(root: HTMLElement, message: string): void {
  const node = document.createElement("div");
  node.className = "error-banner";
  node.textContent = message;
  root.prepend(node);
  setTimeout(() => node.remove(), 4000);
}

export function friendlyError(error: unknown): string {
  return error instanceof Error ? error.message : "Unknown error";
}

export function setBusy(button: HTMLButtonElement, busyLabel: string): void {
  if (button.dataset.originalLabel === undefined) {
    button.dataset.originalLabel = button.innerHTML;
  }
  button.disabled = true;
  button.innerHTML = `<span class="btn-spinner" aria-hidden="true"></span><span>${escapeHtml(busyLabel)}</span>`;
  button.setAttribute("aria-busy", "true");

  const form = button.form;
  if (form && !form.dataset.busy) {
    form.dataset.busy = "true";
    form.querySelectorAll<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>(
      "input, select, textarea",
    ).forEach((el) => {
      if (el.disabled) {
        el.dataset.wasDisabled = "true";
      } else {
        el.disabled = true;
      }
    });
  }
}

export function openModal(title: string, contentEl: HTMLElement): { close: () => void } {
  const previouslyFocused = document.activeElement as HTMLElement | null;

  const dialog = document.createElement("dialog");
  dialog.className = "modal";

  const header = document.createElement("div");
  header.className = "modal-header";

  const heading = document.createElement("h3");
  heading.textContent = title;

  const closeBtn = document.createElement("button");
  closeBtn.type = "button";
  closeBtn.className = "modal-close";
  closeBtn.setAttribute("aria-label", "Close");
  closeBtn.innerHTML = "&times;";

  header.append(heading, closeBtn);

  const body = document.createElement("div");
  body.className = "modal-body";
  body.appendChild(contentEl);

  dialog.append(header, body);
  document.body.appendChild(dialog);

  const close = (): void => {
    if (dialog.open) dialog.close();
  };

  closeBtn.addEventListener("click", close);

  dialog.addEventListener("click", (event) => {
    if (event.target === dialog) close();
  });

  dialog.addEventListener("close", () => {
    dialog.remove();
    previouslyFocused?.focus?.();
  });

  dialog.showModal();

  const firstField = contentEl.querySelector<HTMLElement>(
    "input:not([type=hidden]), select, textarea, button",
  );
  firstField?.focus();

  return { close };
}

export function clearBusy(button: HTMLButtonElement): void {
  const original = button.dataset.originalLabel;
  if (original !== undefined) {
    button.innerHTML = original;
    delete button.dataset.originalLabel;
  }
  button.disabled = false;
  button.removeAttribute("aria-busy");

  const form = button.form;
  if (form && form.dataset.busy) {
    delete form.dataset.busy;
    form.querySelectorAll<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>(
      "input, select, textarea",
    ).forEach((el) => {
      if (el.dataset.wasDisabled) {
        delete el.dataset.wasDisabled;
      } else {
        el.disabled = false;
      }
    });
  }
}
