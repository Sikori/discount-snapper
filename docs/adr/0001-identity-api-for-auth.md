# Sign-in is owned by the C# API, using ASP.NET Core Identity's built-in endpoints

The web app and the future iOS and Android apps sign in against one C# API, using ASP.NET Core Identity with `MapIdentityApi` instead of hand-written JWT endpoints or an external provider (Auth0, Keycloak). It gives register, login, refresh, email confirmation and password reset with Microsoft-maintained password hashing and lockout, and keeps users in our own Postgres, so switching to custom tokens later needs no user migration.

## Consequences

- The web app uses Identity's **cookie** mode and never talks to the API directly: Next rewrites `/api/auth/*` to the API on the server side, so the cookie belongs to `schnapprabatt.de` and the API has no public address yet. Native apps will use the **bearer/refresh-token** mode of the same endpoints once `api.schnapprabatt.de` is switched on.
- Next does not validate sessions itself; it asks the API (`/manage/info`) on each page load and search.
- Sign in with Apple/Google is not covered by `MapIdentityApi`; it will be a custom endpoint that verifies the provider's ID token and stores the link in Identity's external-logins table.
