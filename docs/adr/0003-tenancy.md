# ADR-0003: Tenancy: provisioning on first request, query filters, hard delete

**Date**: 2026-12-18
**Status**: accepted (amendment of 2026-12-19 proposed: provisioning runs through Mediator, and a lost first-request race returns 409, see ADR-0004)
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-59

## Context

Meal Math is a multi-tenant SaaS from day one (design spec §1, §5.1). Every row belongs to a tenant, and the tenant must come from the access token only, never from the request.

ADR-0002 left one question open. The user flow disables sign-up, but any account that already exists in the shared External ID tenant can get a Meal Math token, including users of other portfolio apps. Something has to decide what the API does with a user it hasn't seen before.

Spec §6.5 also asks for per-tenant hard delete, because body weight is health data under GDPR Art. 9.

## Decision

### Any signed-in user gets a tenant

The first request from an `oid` the API doesn't know creates:

- a `Tenant` (name from the token's `name` claim, time zone `Europe/Warsaw`);
- a `UserProfile` whose ID is the `oid`;
- a `TenantMembership` with role `Owner`;
- `TenantSettings` with the spec's defaults: look-ahead 3 days, expiry warning 2 days, leftover shelf life 3 days, reminder at 12:00;
- five `MealSlot` rows: Breakfast, Second breakfast, Lunch, Afternoon snack, Dinner.

There's no allowlist. A user from another portfolio app who signs in gets their own empty, isolated tenant.

The `User` policy now also requires an `oid` claim that is a GUID. An MVC resource filter runs after authorization on every controller action. It sends `EnsureTenantCommand` (ADR-0004), whose handler looks up the caller's `UserProfile`, provisions a tenant if there's none, and sets the request's `TenantContext`.

Two parallel first requests both try to insert the same `UserProfile` primary key. The loser's save fails with a duplicate-key error and rolls back, so a user never ends up with two tenants. *(Amended 2026-12-19.)* The losing request gets **409 Conflict** from `UniqueConstraintConflictHandler`, and the client retries it. Originally the loser re-read the winner's tenant and succeeded, but handlers no longer save themselves (ADR-0004).

### Isolation is enforced in the DbContext

- Every entity except `Tenant` implements `ITenantOwned` (`TenantId`).
- `MealMathDbContext` applies a named query filter (`Tenant`) to each of them, `TenantId == current tenant`. It applies `Id == current tenant` to `Tenant`. With no current tenant, every query returns nothing.
- `SaveChanges` refuses to add, change or delete a row whose `TenantId` (current or original) isn't the current tenant. This also covers moving a row to another tenant.
- The only code that ignores the filter is the `UserProfile` lookup during provisioning, which has to run before the tenant is known.
- A model test fails if an entity skips `ITenantOwned`, the filter, or the cascading foreign key below. New entities in later stories are therefore checked automatically.

### Hard delete is a cascade from `Tenant`

- Every tenant-owned table has a foreign key to `Tenant` with `ON DELETE CASCADE`. `TenantMembership → UserProfile` is `NO ACTION`, so SQL Server sees only one cascade path.
- `DELETE /api/v1/me` deletes the caller's `Tenant` row, which removes all of its data, and returns 204.
- After the delete, the user's account still exists in External ID. The next request provisions a new, empty tenant.

## Alternatives Considered

### Alternative 1: Allowlist of `oid`s in configuration
- **Pros**: only the owner ever gets a tenant.
- **Cons**: one more secret to manage. Onboarding a second user needs a config change and a deploy.
- **Why not**: the data is isolated anyway, and an empty tenant costs nothing.

### Alternative 2: Require an app role assignment in Entra
- **Pros**: Entra refuses to issue tokens to unassigned users.
- **Cons**: a Terraform change in the External ID tenant, plus a manual assignment per user.
- **Why not**: not needed while auto-provisioning is safe. It can be added later without changing the API.

### Alternative 3: Provision from middleware
- **Pros**: independent of MVC.
- **Cons**: middleware also runs for anonymous endpoints like `/health`, where a stray token would still provision a tenant.
- **Why not**: a resource filter runs only for controller actions that passed authorization.

### Alternative 4: Delete tenant data table by table in code
- **Pros**: no cascade rules in the schema.
- **Cons**: every new table must be added to the delete code, and a missed one leaves data behind.
- **Why not**: the cascade, plus the model test, covers new tables without extra code.

## Consequences

### Positive
- Feature code never handles `TenantId` in queries. The filter and the `SaveChanges` guard do it.
- Hard delete covers every tenant-owned table by construction.
- The first sign-in needs no setup step.

### Negative
- Any External ID account can create an (empty) tenant.
- The first request of each user does a few extra inserts, and every request does one `UserProfile` lookup.
- Background jobs (PA-72) that work across tenants must set the `TenantContext` per tenant, or ignore the filter on purpose.
