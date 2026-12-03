// Calls the C# API (through the /api/auth rewrite) and turns its errors into one German sentence.
export const LOGIN_ERRORS: Record<string, string> = {
  Failed: "E-Mail-Adresse oder Passwort ist falsch.",
  NotAllowed: "Bitte bestätige zuerst deine E-Mail-Adresse.",
  LockedOut: "Zu viele Fehlversuche. Bitte warte 5 Minuten.",
};

export async function callApi(path: string, body?: unknown): Promise<string | null> {
  try {
    const res = await fetch("/api/auth" + path, body === undefined ? {} : {
      method: "POST",
      headers: { "content-type": "application/json" },
      body: JSON.stringify(body),
    });
    if (res.ok) return null;
    if (res.status === 429) return "Zu viele Versuche. Bitte versuche es später erneut.";
    const problem = await res.json().catch(() => ({}));
    // Identity can report one problem under two codes (DuplicateUserName + DuplicateEmail), so drop repeats.
    if (problem.errors) return [...new Set(Object.values(problem.errors as Record<string, string[]>).flat())].join(" ");
    return LOGIN_ERRORS[problem.detail] ?? "Etwas ist schiefgelaufen. Bitte versuche es erneut.";
  } catch {
    return "Keine Verbindung. Bitte versuche es erneut.";
  }
}
