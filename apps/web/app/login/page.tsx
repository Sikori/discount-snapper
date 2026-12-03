"use client";
import { useState } from "react";
import { callApi, LOGIN_ERRORS } from "@/lib/auth-client";

export default function Login() {
  const [error, setError] = useState("");
  const [unconfirmed, setUnconfirmed] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const f = new FormData(e.currentTarget);
    const email = String(f.get("email"));
    setBusy(true);
    const err = await callApi("/login?useCookies=true", { email, password: f.get("password") });
    setBusy(false);
    if (!err) return location.assign("/");
    setError(err);
    setUnconfirmed(err === LOGIN_ERRORS.NotAllowed ? email : "");
  }

  async function resend() {
    const err = await callApi("/resendConfirmationEmail", { email: unconfirmed });
    setError(err ?? "Wir haben dir die Bestätigungs-E-Mail erneut geschickt.");
    setUnconfirmed("");
  }

  return (
    <main className="top auth">
      <h1>Anmelden</h1>
      <form className="card" onSubmit={submit}>
        <div className="field">
          <label htmlFor="email">E-Mail-Adresse</label>
          <input id="email" name="email" type="email" autoComplete="email" required />
        </div>
        <div className="field">
          <label htmlFor="password">Passwort</label>
          <input id="password" name="password" type="password" autoComplete="current-password" required />
        </div>
        {error && <p className="notice" role="alert">{error}</p>}
        {unconfirmed && <button type="button" onClick={resend}>Bestätigungs-E-Mail erneut senden</button>}
        <button type="submit" className="primary" disabled={busy}>Anmelden</button>
      </form>
      <p className="links">
        <a href="/registrieren">Noch kein Konto? Registrieren</a>
        <a href="/passwort-vergessen">Passwort vergessen?</a>
      </p>
    </main>
  );
}
