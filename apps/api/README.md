# SchnappRabatt API

ASP.NET Core 10 minimal API. Owns Users and sign-in (see [ADR 0001](../../docs/adr/0001-identity-api-for-auth.md)). Features live in `Features/<Name>/`, each mapped from `Program.cs` with one `Map<Name>Endpoints()` call.

## Endpoints

From `MapIdentityApi`: `POST /register`, `POST /login` (`?useCookies=true` for the web app), `POST /refresh`, `GET /confirmEmail`, `POST /resendConfirmationEmail`, `POST /forgotPassword`, `POST /resetPassword`, `GET|POST /manage/info`, `/manage/2fa`. Own: `POST /logout`, `GET /health`. OpenAPI docs at `/scalar` in Development.

## Sign-in rules

| Setting | Value |
|---|---|
| Password | Identity default: at least 6 characters, with an upper-case letter, a lower-case letter, a digit and a symbol |
| Email confirmation | Required before sign-in |
| Lockout | 5 wrong passwords lock the account for 5 minutes (Identity default) |
| Web session (cookie `schnapprabatt.session`) | 14 days, renewed while in use (Identity default); HttpOnly, SameSite=Lax, Secure outside Development |
| Mobile tokens (later) | Bearer token valid 1 hour, refresh token 14 days (Identity default) |
| Rate limit | `/register`, `/resendConfirmationEmail`, `/forgotPassword`: 5 requests per hour per IP |

Email links open the web app's pages (`/bestaetigen`, `/passwort-zuruecksetzen`), not the API.

## Configuration

| Key (env var form) | Example |
|---|---|
| `ConnectionStrings__Default` | `Host=…;Database=schnapprabatt;Username=…;Password=…` |
| `Smtp__Host`, `Smtp__Port`, `Smtp__User`, `Smtp__Password` | your SMTP provider (port 587 or 465) |
| `Smtp__From` | `noreply@schnapprabatt.de` |
| `Web__BaseUrl` | `https://schnapprabatt.de` |

Missing `Smtp` or `Web` settings stop the app at startup. Locally these come from `appsettings.Development.json` (Postgres and Mailpit from `docker-compose.yml`); put real secrets in `dotnet user-secrets`, never in the repo.

## Migrations

Create: `dotnet ef migrations add <Name> --project apps/api/SchnappRabatt.Api -o Data/Migrations`.
Apply locally: `dotnet ef database update --project apps/api/SchnappRabatt.Api`.

Production never migrates on startup (two instances would race, and a failed migration would crash-loop the app). The Docker image contains `efbundle`, and Coolify runs it before the new version takes traffic.

## Deploying on Coolify

1. **Postgres**: a separate Coolify PostgreSQL resource with scheduled backups (for example to Hetzner Object Storage). Not exposed publicly.
2. **API**: an application from this repo, build pack Dockerfile, base directory `apps/api`, port 8080. Set the env vars above. **Pre-deployment command:** `./efbundle --connection "$ConnectionStrings__Default"`. **No domain** for now: the web app reaches it on the internal network.
3. **Web**: base directory `apps/web`. Set `API_URL=http://<api service name>:8080` as both a **build** and a **runtime** variable (rewrites are fixed at build time, the session check reads it at runtime). Remove the old `BASIC_AUTH` variable.

When the mobile apps come: give the API the domain `api.schnapprabatt.de` and restrict the forwarded-headers trust in `Program.cs` (marked `shortcut:`).
