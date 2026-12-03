"use client";
import { useState } from "react";
import { callApi } from "@/lib/auth-client";

export default function Register() {
  const [error, setError] = useState("");
  const [sentTo, setSentTo] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const f = new FormData(e.currentTarget);
    const email = String(f.get("email"));
    setBusy(true);
    const err = await callApi("/register", { email, password: f.get("password") });
    setBusy(false);
    if (err) setError(err);
    else setSentTo(email);
  }

  if (sentTo)
    return (
      <main className="top auth">
        <h1>Fast geschafft</h1>
        <p className="card settings">
          Wir haben eine E-Mail an {sentTo} geschickt. Bitte klicke auf den Link darin, um dein Konto zu bestätigen.
        </p>
      </main>
    );

  return (
    <main className="top auth">
      <h1>Registrieren</h1>
      <form className="card" onSubmit={submit}>
        <div className="field">
          <label htmlFor="email">E-Mail-Adresse</label>
          <input id="email" name="email" type="email" autoComplete="email" required />
        </div>
        <div className="field">
          <label htmlFor="password">Passwort</label>
          <input id="password" name="password" type="password" autoComplete="new-password" minLength={6} required />
        </div>
        {error && <p className="notice" role="alert">{error}</p>}
        <button type="submit" className="primary" disabled={busy}>Konto erstellen</button>
      </form>
      <p className="links"><a href="/login">Schon registriert? Anmelden</a></p>
    </main>
  );
}
