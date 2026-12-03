// The C# API owns sessions; Next only asks it whether the browser's cookie is still valid.
export const API_URL = process.env.API_URL ?? "http://localhost:5259";

export async function signedIn(cookie: string | null) {
  if (!cookie) return false;
  const res = await fetch(`${API_URL}/manage/info`, { headers: { cookie }, cache: "no-store" });
  return res.ok;
}
