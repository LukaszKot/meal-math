# ADR-0002: Identity: External ID app registrations in Terraform, sign-up disabled, JWT bearer API

**Date**: 2026-12-15
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-58

## Context

Meal Math signs people in through the shared Entra External ID tenant that platform creates (platform ADR-0002). Platform outputs only the tenant ID, name and authority. Each app registers itself in that tenant.

Meal Math needs three registrations:

- the API, which exposes a scope;
- the React SPA;
- the iPhone app, a public client.

It also needs a user flow, because External ID shows sign-in pages only for apps linked to one.

Meal Math has one user, the owner, and there's no public sign-up (design spec §2). So self-service sign-up must be off, and only the owner's existing account may sign in.

Before this ticket, nothing could manage the External ID tenant from CI. Meal Math's CI identity lives in the workforce tenant and has no rights in the External ID tenant.

TaskHive solved the same problem in its ADR-0006 (PA-107). This ADR follows it, apart from invitations, which Meal Math doesn't have.

## Decision

### Registrations are Terraform in `infra/main`

- `infra/main/identity.tf` holds the three applications, their service principals, the API scope and the user flow.
- A second identity, `meal-math-github-actions-identity`, lives inside the External ID tenant. It is created by hand once, following `infra/README.md`. It has:
  - federated credentials for this repo's `main` and pull requests;
  - Graph application permissions, with admin consent:
    - `Application.ReadWrite.OwnedBy` for the registrations;
    - `Application.Read.All` to look up Microsoft Graph's service principal;
    - `DelegatedPermissionGrant.ReadWrite.All` for the admin consent below;
    - `EventListener.ReadWrite.All` for the user flow.
- The `azuread` and `msgraph` providers sign in as that identity. `azurerm` keeps the workforce identity.

### The registrations

| App | Type | Redirect URIs | Notes |
|---|---|---|---|
| `meal-math-api` | Web API | none | Scope `access_as_user`, v2 access tokens, identifier URI `api://<client-id>`. |
| `meal-math-web` | SPA | `https://<Static Web App hostname>/`, `http://localhost:5173/` | Pre-authorised for the API scope. |
| `meal-math-ios` | Public client | `msauth.com.lukaszkot.mealmath://auth` | Pre-authorised for the API scope. |

The iOS bundle ID is therefore `com.lukaszkot.mealmath`, and PA-79 must use it.

**Terraform grants consent**, because External ID users can't consent to apps themselves:

- The web and iOS apps are pre-authorised for the API scope.
- An admin grant for all users covers Graph `openid` and `offline_access`. It's made through Graph directly (`msgraph_resource`), because azuread's grant resource needs `Directory.ReadWrite.All`.

**PR preview environments have no sign-in.** SPA redirect URIs can't use wildcards, and adding each preview URL would need write rights in the tenant from PR runs.

### Sign-up is disabled

- The user flow `meal-math` (email with password, linked to `meal-math-web` and `meal-math-ios`) has `isSignUpAllowed = false`. Only accounts that already exist in the tenant can sign in, which today means the owner's.
- The flow is Meal Math's own. Platform ADR-0002 shares the tenant, not the flow, so the other portfolio apps keep their own sign-up rules.
- Other tenant accounts (another app's users) could still sign in to Meal Math, because the flow can't restrict users. PA-59 decides what the API does for a user it hasn't seen before.

### The API validates JWTs itself

The API uses `Microsoft.AspNetCore.Authentication.JwtBearer`, not Microsoft.Identity.Web:

- `Authentication:Authority` is `https://<tenant name>.ciamlogin.com/<tenant id>/v2.0`, and the signing keys come from its OpenID metadata.
- `Authentication:Audience` is the API's client ID. Tokens for any other audience get 401.
- Every endpoint under `/api/v1` needs an authenticated user with the `access_as_user` scope, and returns 403 without it.
- The first endpoint is `GET /api/v1/me`. It returns the caller's `oid`, name and email from the token.

`MealMath.IntegrationTests` runs the API image, built from the Dockerfile, in a container with Testcontainers. The tests point it at a mock OpenID provider (`ghcr.io/navikt/mock-oauth2-server`) on the same Docker network, so they exercise real metadata discovery and key download without a tenant.

### Configuration

| Value | Where it comes from |
|---|---|
| Tenant ID, authority | Platform outputs, copied to the GitHub Secrets `EXTERNAL_ID_TENANT_ID` and `EXTERNAL_ID_AUTHORITY`. |
| CI identity's client ID | GitHub Secret `EXTERNAL_ID_CI_CLIENT_ID`, like the other CI identity IDs. |
| API authority and audience | Terraform sets them on the container app from the variables above and the resources it creates. |
| SPA client ID, API scope | Sensitive Terraform outputs, copied to the GitHub Secrets `AUTH_WEB_CLIENT_ID` and `AUTH_API_SCOPE` for the web build. |

All four are Secrets, following this repo's rule that identifiers are masked in its public Actions logs. They still ship in the web app's JavaScript and in the sign-in URL, so masking them hides them only from the logs.

## Alternatives Considered

### Alternative 1: Register the apps by hand
- **Pros**: no second CI identity and no Graph permissions to grant.
- **Cons**: changes aren't reviewed, and they drift from what the repo describes.
- **Why not**: the rest of the infrastructure is code, reviewed in PRs.

### Alternative 2: Platform's Terraform owns every app's registrations
- **Pros**: only one identity has rights in the tenant.
- **Cons**: app-specific content lives in platform, and every Meal Math auth change needs a platform PR.
- **Why not**: it contradicts platform ADR-0002.

### Alternative 3: Microsoft.Identity.Web
- **Pros**: less configuration for Entra tokens.
- **Cons**: an extra dependency for what JwtBearer already does with two settings, and it's harder to point at a mock provider in tests.
- **Why not**: Meal Math needs none of the features it adds yet.

### Alternative 4: Test with locally signed tokens instead of a mock provider
- **Pros**: no Docker in the API tests.
- **Cons**: the OpenID metadata download and key lookup are never exercised.
- **Why not**: those are exactly what breaks when the configuration is wrong.

## Consequences

### Positive
- All of Meal Math's identity setup is reviewed in PRs and planned in CI.
- The API trusts only tokens issued for it. The tests check that against a real token issuer.
- The tenant enforces "no sign-up", not only the app.

### Negative
- A one-time manual step in the External ID tenant (the CI identity and its admin consent), documented in `infra/README.md`.
- PR previews can't be signed into. Sign-in is tested on localhost and in production.
- After the first apply, the owner reads two values from the External ID tenant and sets them as GitHub Secrets before the web build can sign in.
