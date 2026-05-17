import { api, ApiError } from "../services/api.js";
import { setAuth } from "../services/auth.js";
import { clearBusy, readString, setBusy, showError } from "../utils/dom.js";

export async function renderLogin(root: HTMLElement): Promise<void> {
  root.innerHTML = `
    <section class="card auth-card">
      <h2>Sign in</h2>
      <p class="muted">Enter your username or email and password to continue.</p>
      <form id="login-form" class="form-grid">
        <label class="full">
          Username or email
          <input name="usernameOrEmail" required autocomplete="username" />
        </label>
        <label class="full">
          Password
          <input name="password" type="password" required autocomplete="current-password" />
        </label>
        <div class="form-actions">
          <button type="submit">Sign in</button>
        </div>
      </form>
      <p class="muted auth-alt">
        Don't have an account? <a href="#/register">Create one</a>.
      </p>
    </section>
  `;

  const formEl = root.querySelector<HTMLFormElement>("#login-form")!;
  const submitBtn = formEl.querySelector<HTMLButtonElement>('button[type="submit"]')!;

  formEl.addEventListener("submit", async (event) => {
    event.preventDefault();
    const usernameOrEmail = readString(formEl, "usernameOrEmail");
    const password = readString(formEl, "password");
    if (!usernameOrEmail || !password) return;

    setBusy(submitBtn, "Signing in…");
    try {
      const result = await api.auth.login({ usernameOrEmail, password });
      setAuth(result);
      window.location.hash = "#/";
    } catch (error) {
      showError(root, friendlyAuthError(error, "Invalid credentials."));
    } finally {
      clearBusy(submitBtn);
    }
  });
}

function friendlyAuthError(error: unknown, fallback: string): string {
  if (error instanceof ApiError) {
    if (error.status === 401) return fallback;
    return error.message;
  }
  return error instanceof Error ? error.message : "Unknown error";
}
