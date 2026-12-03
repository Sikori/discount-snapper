import { headers } from "next/headers";
import { redirect } from "next/navigation";
import { signedIn } from "@/lib/session";
import Search from "./Search";

export default async function Page() {
  if (!(await signedIn((await headers()).get("cookie")))) redirect("/login");
  return <Search />;
}
