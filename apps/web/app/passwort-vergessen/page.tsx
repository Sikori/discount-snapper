"use client";
import { useState } from "react";
import { callApi } from "@/lib/auth-client";

export default function ForgotPassword() {
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setBusy(true);
    const err = await callApi("/forgotPassword", { email: new FormData(e.currentTarget).get("email") });
    setBusy(false);
    // Same answer whether the address exists or not, so nobody can probe for accounts.
    setMessage(err ?? "Falls ein Konto mit dieser Adresse existiert, haben wir dir eine E-Mail geschickt.");
  }

  return (
    <main className="top auth">
      <h1>Passwort vergessen</h1>
      <form className="card" onSubmit={submit}>
        <div className="field">
          <label htmlFor="email">E-Mail-Adresse</label>
          <input id="email" name="email" type="email" autoComplete="email" required />
        </div>
        {message && <p className="notice" role="status">{message}</p>}
        <button type="submit" className="primary" disabled={busy}>Link senden</button>
      </form>
      <p className="links"><a href="/login">Zur Anmeldung</a></p>
    </main>
  );
}
