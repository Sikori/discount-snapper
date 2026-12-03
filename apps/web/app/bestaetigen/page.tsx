"use client";
import { useEffect, useState } from "react";
import { callApi } from "@/lib/auth-client";

export default function Confirm() {
  const [state, setState] = useState<"loading" | "ok" | string>("loading");

  // The email link carries userId and code; the API checks them.
  useEffect(() => {
    callApi("/confirmEmail" + location.search).then((err) => setState(err ? "Der Link ist ungültig oder abgelaufen." : "ok"));
  }, []);

  return (
    <main className="top auth">
      <h1>E-Mail bestätigen</h1>
      {state === "loading" && <p className="muted">Wird bestätigt …</p>}
      {state === "ok" && <p className="card settings">Deine E-Mail-Adresse ist bestätigt. Du kannst dich jetzt anmelden.</p>}
      {state !== "loading" && state !== "ok" && <p className="notice" role="alert">{state}</p>}
      <p className="links"><a href="/login">Zur Anmeldung</a></p>
    </main>
  );
}
