import { api, ApiError } from "../services/api.js";
import { setAuth } from "../services/auth.js";
import { clearBusy, readString, setBusy, showError } from "../utils/dom.js";

export async function renderRegister(root: HTMLElement): Promise<void> {
  root.innerHTML = `
    <section class="card auth-card">
      <h2>Create account</h2>
      <p class="muted">Pick a username, email, and password (minimum 8 characters).</p>
      <form id="register-form" class="form-grid">
        <label class="full">
          Username
          <input name="username" required maxlength="64" autocomplete="username" />
        </label>
        <label class="full">
          Email
          <input name="email" type="email" required maxlength="256" autocomplete="email" />
        </label>
        <label class="full">
          Password
          <input name="password" type="password" required minlength="8" autocomplete="new-password" />
        </label>
        <div class="form-actions">
          <button type="submit">Create account</button>
        </div>
      </form>
      <p class="muted auth-alt">
        Already have an account? <a href="#/login">Sign in</a>.
      </p>
    </section>
  `;

  const formEl = root.querySelector<HTMLFormElement>("#register-form")!;
  const submitBtn = formEl.querySelector<HTMLButtonElement>('button[type="submit"]')!;

  formEl.addEventListener("submit", async (event) => {
    event.preventDefault();
    const username = readString(formEl, "username");
    const email = readString(formEl, "email");
    const password = readString(formEl, "password");
    if (!username || !email || !password) return;
    if (password.length < 8) {
      showError(root, "Password must be at least 8 characters.");
      return;
    }

    setBusy(submitBtn, "Creating account…");
    try {
      await api.auth.register({ username, email, password });
      const login = await api.auth.login({ usernameOrEmail: username, password });
      setAuth(login);
      window.location.hash = "#/";
    } catch (error) {
      showError(root, friendlyRegisterError(error));
    } finally {
      clearBusy(submitBtn);
    }
  });
}

function friendlyRegisterError(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 409) return error.message || "Username or email already in use.";
    if (error.status === 400) return error.message || "Please check your inputs.";
    return error.message;
  }
  return error instanceof Error ? error.message : "Unknown error";
}
