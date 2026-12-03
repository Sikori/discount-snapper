# SchnappRabatt

Finds current supermarket offers near you. Monorepo:

| Path | What |
|---|---|
| `apps/web` | Next.js web app (offer search, German auth pages) |
| `apps/api` | ASP.NET Core minimal API (accounts and sign-in), see [its README](apps/api/README.md) |
| `docs/adr` | Architecture decisions |
| `GLOSSARY.md` | Domain terms |

## Local development

Needs Docker, Node 22 and the .NET 10 SDK.

```sh
docker compose up -d                  # Postgres on :5433, Mailpit inbox on http://localhost:8025
dotnet tool restore
dotnet ef database update --project apps/api/SchnappRabatt.Api
dotnet run --project apps/api/SchnappRabatt.Api   # http://localhost:5259 (API docs: /scalar)
cd apps/web && npm install && npm run dev        # http://localhost:3000
```

Tests: `dotnet test` (needs Docker, starts its own Postgres) and `npm test` in `apps/web`.
