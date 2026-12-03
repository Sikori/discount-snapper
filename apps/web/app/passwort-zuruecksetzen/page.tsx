"use client";
import { useState } from "react";
import { callApi } from "@/lib/auth-client";

export default function ResetPassword() {
  const [error, setError] = useState("");
  const [done, setDone] = useState(false);
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const q = new URLSearchParams(location.search); // email and code come from the email link
    setBusy(true);
    const err = await callApi("/resetPassword", {
      email: q.get("email"),
      resetCode: q.get("code"),
      newPassword: new FormData(e.currentTarget).get("password"),
    });
    setBusy(false);
    if (err) setError(err);
    else setDone(true);
  }

  return (
    <main className="top auth">
      <h1>Neues Passwort</h1>
      {done ? (
        <p className="card settings">Dein Passwort wurde geändert. Du kannst dich jetzt anmelden.</p>
      ) : (
        <form className="card" onSubmit={submit}>
          <div className="field">
            <label htmlFor="password">Neues Passwort</label>
            <input id="password" name="password" type="password" autoComplete="new-password" minLength={6} required />
          </div>
          {error && <p className="notice" role="alert">{error}</p>}
          <button type="submit" className="primary" disabled={busy}>Passwort speichern</button>
        </form>
      )}
      <p className="links"><a href="/login">Zur Anmeldung</a></p>
    </main>
  );
}
