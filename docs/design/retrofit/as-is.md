# Meal Math: As-is model

**Date**: 2026-12-25
**Status**: approved by the owner (2026-12-25)
**Pipeline stage**: retrofit step 1 (`agentic-development/docs/design-pipeline.md` §5)
**Input**: [Meal Math design spec, 2026-11-24](../../reference/meal-math-design-spec-2026-11-24.md); ADR-0001 to ADR-0005; `platform/workspace.dsl`; the code on `main` at `2a461f4`
**Jira**: PA-529 (epic PA-527)

This is what Meal Math is today, before it becomes CrossPeak. The gap analysis (retrofit step 3, PA-534) compares the to-be design with it. **It doesn't constrain the to-be design.**

In this file, "the spec" means the Meal Math spec of 2026-11-24, not the CrossPeak spec. Names stay `MealMath`; the rename is in [ADR-0006](../../adr/0006-merge-into-crosspeak-and-rename.md).

## How to read this

Every item has a status:

| Status | Meaning |
|---|---|
| `built` | In the code on `main` and reachable through an endpoint, a filter or a job |
| `partial` | Some code or infrastructure exists, but not the whole use case |
| `spec` | Only described in the spec or an ADR |

IDs are provisional and prefixed `ASIS-`. Stages 2–5 assign their own IDs and don't reuse these.

**The code raises no domain events.** Every event below is inferred: from a command handler if it's `built`, from the spec if it's `spec`.

## Summary

- **Built**: sign-in, tenancy (provisioning, isolation, hard delete) and the ingredient catalog (F1), with a web page for it.
- **Partial**: nutrition math for recipes (F2), and the tenant settings and meal slots that F4, F11, F14 and F15 will need.
- **Spec only**: everything else in F2–F16.

| | Built or partial | Spec only |
|---|---|---|
| Modules | 2 (Tenancy, Catalog) | 5 |
| Persisted entities | 6 | 12 aggregates |
| API endpoints | 7, plus `/health` | the rest of spec §6.3 |
| Clients | web | iOS |

## Modules

### Business modules

The seven modules planned in ADR-0005. Each one is meant to have `Domain`, `Contracts`, `Application`, `Infrastructure` and `UnitTests` projects, its own DbContext and its own database schema.

| Module | Status | Covers (ADR-0005) | Schema |
|---|---|---|---|
| `MealMath.Tenancy` | `built` | Tenant, user profile, membership, settings, meal slots | `tenancy` |
| `MealMath.Catalog` | `partial` | Ingredients (`built`), recipes (`spec`) | `catalog` |
| `MealMath.Planning` | `spec` | Scheduled meals, cooked batches, nutrition targets, daily summaries | — |
| `MealMath.Kitchen` | `spec` | Inventory, shopping lists | — |
| `MealMath.Catering` | `spec` | Providers, orders | — |
| `MealMath.Body` | `spec` | Weight entries, the Garmin connection | — |
| `MealMath.Notifications` | `spec` | Device registrations, notification log, reminders | — |

### Shared code and hosts

| Project | Status | Role |
|---|---|---|
| `MealMath.SharedKernel` | `built` | `TenantId`, `MealSlotId`, `Nutrition`, `Result` and `Error`, `TenantContext`, `ITenantOwned`, `IUnitOfWork`, `ITenantDataEraser` |
| `MealMath.Persistence` | `built` | `TenantScopedDbContext`: the tenant query filter and the write guard. Converters for the shared IDs. |
| `MealMath.Api` | `built` | Controllers, `TenantResolutionFilter`, `UnitOfWorkBehavior`, `UniqueConstraintConflictHandler`, authentication, data protection |
| `MealMath.Jobs` | `partial` | The `migrate` entrypoint works. The scheduled entrypoint exits without doing anything (`ASIS-D-04`). |

Tests: `MealMath.Architecture.Tests` enforces the module boundaries. `MealMath.IntegrationTests` runs the API image against SQL Server and a mock OpenID provider. There are also unit tests per module and for SharedKernel.

## Contexts

Nobody has drawn bounded contexts for Meal Math. The ADR-0005 modules are the closest thing, so each module is taken as one provisional context.

| ID | Context | Module | Status |
|---|---|---|---|
| `ASIS-BC-TEN` | Tenancy | `MealMath.Tenancy` | `built` |
| `ASIS-BC-CAT` | Catalog | `MealMath.Catalog` | `partial` |
| `ASIS-BC-PLN` | Planning | `MealMath.Planning` | `spec` |
| `ASIS-BC-KIT` | Kitchen | `MealMath.Kitchen` | `spec` |
| `ASIS-BC-CTR` | Catering | `MealMath.Catering` | `spec` |
| `ASIS-BC-BOD` | Body | `MealMath.Body` | `spec` |
| `ASIS-BC-NOT` | Notifications | `MealMath.Notifications` | `spec` |

### Relationships

| From → to | What crosses | Status |
|---|---|---|
| All contexts ↔ SharedKernel | Shared kernel: `TenantId`, `MealSlotId`, `Nutrition`, `Result` | `built` |
| Tenancy → every other context | `TenantContext`, set for each request by `EnsureTenantCommand` | `built` |
| Tenancy → every other context | Hard delete: Tenancy calls each module's `ITenantDataEraser` in-process | `built` (Catalog) |
| Tenancy → Planning, Catering | Meal slots, by `MealSlotId` | `spec` |
| Tenancy → Planning, Notifications | Settings: leftover shelf life, look-ahead, expiry warning, reminder time | `spec` |
| Catalog → Planning, Kitchen | Ingredients, recipes and their nutrition | `spec` |
| Planning ↔ Kitchen | Cooking deducts inventory. Planned meals drive the shopping list and the projection. | `spec` |
| Catering → Planning | Provider and order behind a catering meal | `spec` |
| Planning, Kitchen, Catering, Body → Notifications | What to remind about | `spec` |

A module may reach another only through its `Contracts` project. There are no foreign keys between schemas, and no messaging: everything is one process and one database.

## Aggregates and entities

### Built

| ID | Name | Context | Kind in code | Table |
|---|---|---|---|---|
| `ASIS-AGG-Tenant` | Tenant | `ASIS-BC-TEN` | Aggregate | `tenancy.Tenants` |
| `ASIS-AGG-UserProfile` | UserProfile | `ASIS-BC-TEN` | Aggregate | `tenancy.UserProfiles` |
| `ASIS-AGG-TenantSettings` | TenantSettings | `ASIS-BC-TEN` | Aggregate | `tenancy.TenantSettings` |
| `ASIS-ENT-TenantMembership` | TenantMembership | `ASIS-BC-TEN` | Entity | `tenancy.TenantMemberships` |
| `ASIS-ENT-MealSlot` | MealSlot | `ASIS-BC-TEN` | Entity | `tenancy.MealSlots` |
| `ASIS-AGG-Ingredient` | Ingredient | `ASIS-BC-CAT` | Aggregate | `catalog.Ingredients` |

TenantMembership and MealSlot are entities by folder only. No aggregate root holds them: each has its own `DbSet`, and `ProvisionedTenant` creates all five Tenancy objects together.

```mermaid
classDiagram
  direction LR
  namespace Tenancy {
    class Tenant {
      TenantId Id
      string Name
      string TimeZone
      DateTimeOffset CreatedAt
    }
    class UserProfile {
      UserProfileId Id
      TenantId TenantId
      string DisplayName
    }
    class TenantMembership {
      TenantId TenantId
      UserProfileId UserId
      TenantRole Role
    }
    class TenantSettings {
      TenantId TenantId
      LookAheadDays LookAheadDays
      ExpiryWarningDays ExpiryWarningDays
      LeftoverDefaultDays LeftoverDefaultDays
      TimeOnly ReminderTimeOfDay
    }
    class MealSlot {
      MealSlotId Id
      TenantId TenantId
      string Name
      int SortOrder
    }
  }
  namespace Catalog {
    class Ingredient {
      IngredientId Id
      TenantId TenantId
      string Name
      BaseUnit BaseUnit
      Nutrition Per100
      UnitsPerPiece UnitsPerPiece
      DateTimeOffset ArchivedAt
      Create()
      Update()
      Archive()
    }
  }
  Tenant "1" <-- "*" UserProfile
  Tenant "1" <-- "*" TenantMembership
  UserProfile "1" <-- "*" TenantMembership
  Tenant "1" <-- "1" TenantSettings
  Tenant "1" <-- "*" MealSlot
  Tenant "1" <.. "*" Ingredient : TenantId, no foreign key
```

### Rules the code enforces

| Rule | Where |
|---|---|
| A query returns only the current tenant's rows, or nothing if there is no tenant | `TenantScopedDbContext` query filter |
| A row can't be added, changed or deleted outside the current tenant, or moved to another one | `TenantScopedDbContext` write guard |
| One user profile per Entra `oid`, so a user never gets two tenants | `UserProfiles` primary key |
| Look-ahead is 1–14 days (default 3), expiry warning 0–7 (default 2), leftovers 1–7 (default 3) | `LookAheadDays`, `ExpiryWarningDays`, `LeftoverDefaultDays` |
| An ingredient name is 1–100 characters after trimming | `IngredientName` |
| An ingredient name is unique per tenant, ignoring case | Create and update handlers, then the unique index and its case-insensitive collation |
| Nutrition values are 0 or more | `Nutrition.Create` |
| A piece size is more than 0 | `UnitsPerPiece` |
| Archiving twice keeps the first date | `Ingredient.Archive` |
| A quantity is more than 0, and `piece` needs a piece size | `BaseQuantity` (`partial`: unit tests only) |
| A recipe makes at least 1 serving; a portion is more than 0 servings | `Servings`, `PortionServings` (`partial`: unit tests only) |

### Spec only

From spec §5.2, placed in modules by ADR-0005.

| ID | Name | Context | Main rules in the spec |
|---|---|---|---|
| `ASIS-AGG-Recipe` | Recipe (with RecipeLine) | `ASIS-BC-CAT` | Servings ≥ 1. Archived, not deleted. An archived ingredient can't be added. |
| `ASIS-AGG-ScheduledMeal` | ScheduledMeal | `ASIS-BC-PLN` | `Planned` → `Eaten` or `Skipped`. Source is Recipe, Leftover or Catering. The nutrition snapshot is written when eaten and never recomputed. |
| `ASIS-AGG-CookedBatch` | CookedBatch | `ASIS-BC-PLN` | Scheduling a leftover reserves servings; eating consumes them. Expires 3 days after cooking by default. |
| `ASIS-AGG-NutritionTarget` | NutritionTarget | `ASIS-BC-PLN` | Effective-dated: past days keep the target in force at the time |
| `ASIS-AGG-InventoryLot` | InventoryLot | `ASIS-BC-KIT` | Stored in base units. Consumed oldest expiry first (FEFO), never below 0. |
| `ASIS-AGG-ShoppingList` | ShoppingList (with ShoppingLine) | `ASIS-BC-KIT` | Regenerating keeps manual lines and ticks |
| `ASIS-AGG-CateringProvider` | CateringProvider | `ASIS-BC-CTR` | Has a choice deadline in days |
| `ASIS-AGG-CateringOrder` | CateringOrder | `ASIS-BC-CTR` | Covers a date range and slots. A day can be marked "chosen, details later". |
| `ASIS-AGG-WeightEntry` | WeightEntry | `ASIS-BC-BOD` | Garmin entries are upserted by measurement ID. Garmin wins over a manual entry on the chart. |
| `ASIS-AGG-GarminConnection` | GarminConnection | `ASIS-BC-BOD` | Holds the name of a Key Vault secret, never the key |
| `ASIS-AGG-DeviceRegistration` | DeviceRegistration | `ASIS-BC-NOT` | Channel is APNs or Web Push |
| `ASIS-AGG-NotificationLog` | NotificationLog | `ASIS-BC-NOT` | A dedupe key stops repeated reminders |

Domain logic outside these aggregates:

- **`NutritionMath`** (Catalog, `partial`): ingredient line, recipe total, per serving, portion.
- **`InventoryProjection`** (`spec`, §5.3): the pure FEFO projection behind F12 and F14. ADR-0005 doesn't say which module owns it.

## Events

### Tenancy

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-01` | Tenant provisioned | A user's first authenticated request | `ASIS-AGG-Tenant` | §5.1 | `built` |
| `ASIS-EV-02` | Tenant data deleted | User | `ASIS-AGG-Tenant` | §6.5 | `built` |
| `ASIS-EV-03` | Settings changed | User | `ASIS-AGG-TenantSettings` | F4, F11, F14, F15 | `spec` |

### Catalog

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-04` | Ingredient created | User | `ASIS-AGG-Ingredient` | F1 | `built` |
| `ASIS-EV-05` | Ingredient updated | User | `ASIS-AGG-Ingredient` | F1 | `built` |
| `ASIS-EV-06` | Ingredient archived | User | `ASIS-AGG-Ingredient` | F1 | `built` |
| `ASIS-EV-07` | Recipe added | User | `ASIS-AGG-Recipe` | F2 | `spec` |
| `ASIS-EV-08` | Recipe edited | User | `ASIS-AGG-Recipe` | F2 | `spec` |
| `ASIS-EV-09` | Recipe archived | User | `ASIS-AGG-Recipe` | F3 | `spec` |

### Planning

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-10` | Meal scheduled | User (recipe, leftover or catering) | `ASIS-AGG-ScheduledMeal` | F4, F7 | `spec` |
| `ASIS-EV-11` | Scheduled meal changed | User | `ASIS-AGG-ScheduledMeal` | F4 | `spec` |
| `ASIS-EV-12` | Scheduled meal removed | User, or archiving its recipe | `ASIS-AGG-ScheduledMeal` | F3, F5 | `spec` |
| `ASIS-EV-13` | Meal cooked | User | `ASIS-AGG-ScheduledMeal` | F6 | `spec` |
| `ASIS-EV-14` | Meal eaten | User | `ASIS-AGG-ScheduledMeal` | F6 | `spec` |
| `ASIS-EV-15` | Meal skipped | User | `ASIS-AGG-ScheduledMeal` | F4 | `spec` |
| `ASIS-EV-16` | Meal reverted to planned | User | `ASIS-AGG-ScheduledMeal` | F5 | `spec` |
| `ASIS-EV-17` | Leftover batch created | `ASIS-EV-13`, if servings are left over | `ASIS-AGG-CookedBatch` | F6, F11 | `spec` |
| `ASIS-EV-18` | Leftover portion reserved | `ASIS-EV-10` with source Leftover | `ASIS-AGG-CookedBatch` | F11 | `spec` |
| `ASIS-EV-19` | Leftover portion released | `ASIS-EV-12` for a leftover meal | `ASIS-AGG-CookedBatch` | F5 | `spec` |
| `ASIS-EV-20` | Leftover portion consumed | `ASIS-EV-14` for a leftover meal | `ASIS-AGG-CookedBatch` | F11 | `spec` |
| `ASIS-EV-21` | Daily target set | User | `ASIS-AGG-NutritionTarget` | F10 | `spec` |

### Kitchen

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-22` | Inventory lot added | User | `ASIS-AGG-InventoryLot` | F12, F13 | `spec` |
| `ASIS-EV-23` | Inventory lot adjusted | User | `ASIS-AGG-InventoryLot` | F13 | `spec` |
| `ASIS-EV-24` | Inventory lot discarded | User | `ASIS-AGG-InventoryLot` | F13 | `spec` |
| `ASIS-EV-25` | Ingredients deducted | `ASIS-EV-13` | `ASIS-AGG-InventoryLot` | F6, F13 | `spec` |
| `ASIS-EV-26` | Stock shortfall detected | `ASIS-EV-13`, or the daily projection | `ASIS-AGG-InventoryLot` | F6, F14 | `spec` |
| `ASIS-EV-27` | Shopping list generated | User | `ASIS-AGG-ShoppingList` | F12 | `spec` |
| `ASIS-EV-28` | Shopping list item added | User | `ASIS-AGG-ShoppingList` | F12 | `spec` |
| `ASIS-EV-29` | Shopping list item ticked | User | `ASIS-AGG-ShoppingList` | F12 | `spec` |

### Catering

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-30` | Catering provider saved | User | `ASIS-AGG-CateringProvider` | F7 | `spec` |
| `ASIS-EV-31` | Catering order saved | User | `ASIS-AGG-CateringOrder` | F7 | `spec` |
| `ASIS-EV-32` | Catering day marked chosen | User | `ASIS-AGG-CateringOrder` | F7 | `spec` |

### Body

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-33` | Garmin connected | User | `ASIS-AGG-GarminConnection` | F16 | `spec` |
| `ASIS-EV-34` | Garmin disconnected | User | `ASIS-AGG-GarminConnection` | F16 | `spec` |
| `ASIS-EV-35` | Weight imported | Scheduled job | `ASIS-AGG-WeightEntry` | F16 | `spec` |
| `ASIS-EV-36` | Weight entered by hand | User | `ASIS-AGG-WeightEntry` | F16 | `spec` |
| `ASIS-EV-37` | Garmin sync failed | Scheduled job | `ASIS-AGG-GarminConnection` | F16 | `spec` |

### Notifications

| ID | Event | Triggered by | Aggregate | Feature | Status |
|---|---|---|---|---|---|
| `ASIS-EV-38` | Device registered | User's device | `ASIS-AGG-DeviceRegistration` | F7, F14, F15 | `spec` |
| `ASIS-EV-39` | Device removed | User's device | `ASIS-AGG-DeviceRegistration` | F7, F14, F15 | `spec` |
| `ASIS-EV-40` | Catering choice reminder sent | Scheduled job | `ASIS-AGG-NotificationLog` | F7 | `spec` |
| `ASIS-EV-41` | Missing-ingredient reminder sent | Scheduled job | `ASIS-AGG-NotificationLog` | F14 | `spec` |
| `ASIS-EV-42` | Expiry reminder sent | Scheduled job | `ASIS-AGG-NotificationLog` | F15 | `spec` |

The event names for cooking and leftovers come from the PA-305 fixture. That fixture also has a policy that adds missing stock to the shopping list. It's left out here, because the spec only warns about a shortfall (F6).

## Commands, queries and endpoints

### Built

| ID | Message | Reached through | Result |
|---|---|---|---|
| `ASIS-CMD-01` | `EnsureTenantCommand` | `TenantResolutionFilter`, before every controller action | `ASIS-EV-01` on the first request |
| `ASIS-CMD-02` | `DeleteMyTenantCommand` | `DELETE /api/v1/me` | `ASIS-EV-02` |
| `ASIS-CMD-03` | `CreateIngredientCommand` | `POST /api/v1/ingredients` | `ASIS-EV-04` |
| `ASIS-CMD-04` | `UpdateIngredientCommand` | `PUT /api/v1/ingredients/{id}` | `ASIS-EV-05` |
| `ASIS-CMD-05` | `ArchiveIngredientCommand` | `DELETE /api/v1/ingredients/{id}` | `ASIS-EV-06` |
| `ASIS-RM-01` | `GetMeQuery` | `GET /api/v1/me` | User ID and name from the profile, email from the token |
| `ASIS-RM-02` | `ListIngredientsQuery` | `GET /api/v1/ingredients?search=` | Active ingredients, by name |
| `ASIS-RM-03` | `GetIngredientQuery` | `GET /api/v1/ingredients/{id}` | One ingredient, archived or not |

- `GET /health` is anonymous and sends no message.
- Every `/api/v1` endpoint needs a JWT with the `access_as_user` scope and an `oid` claim.
- Errors are ProblemDetails: 400, 403, 404 or 409 (ADR-0004).

### Spec only

The rest of spec §6.3. The spec names routes, not messages, so these get no IDs.

| Context | Endpoints (under `/api/v1`) | Feature |
|---|---|---|
| `ASIS-BC-TEN` | `GET/PUT /settings` | F4, F11, F14, F15 |
| `ASIS-BC-CAT` | `GET/POST/PUT/DELETE /recipes[/{id}]`, with `?removeFutureMeals=true` on delete | F2, F3 |
| `ASIS-BC-PLN` | `GET /meals?from=&to=`, `POST/PUT/DELETE /meals[/{id}]` | F4, F5, F7, F8 |
| `ASIS-BC-PLN` | `POST /meals/{id}/eat`, `/skip`, `/plan`, `/cook` | F4, F5, F6 |
| `ASIS-BC-PLN` | `GET /batches` | F11 |
| `ASIS-BC-PLN` | `GET /days/{date}/summary`, `GET /days/summary?from=&to=` | F9 |
| `ASIS-BC-PLN` | `GET/POST /targets` | F10 |
| `ASIS-BC-KIT` | `GET/POST/PUT/DELETE /inventory[/{id}]` | F13 |
| `ASIS-BC-KIT` | `POST /shopping-lists/generate`, `GET/PUT /shopping-lists/current` | F12 |
| `ASIS-BC-KIT` | `POST /shopping-lists/current/lines`, `PATCH /shopping-lists/current/lines/{id}` | F12 |
| `ASIS-BC-CTR` | `GET/POST/PUT/DELETE /catering/providers[/{id}]` | F7 |
| `ASIS-BC-CTR` | `GET/POST/PUT/DELETE /catering/orders[/{id}]`, `POST /catering/orders/{id}/chosen/{date}` | F7 |
| `ASIS-BC-BOD` | `GET/POST /weight`, `POST/DELETE /garmin/connection` | F16 |
| `ASIS-BC-NOT` | `POST/DELETE /devices` | F7, F14, F15 |

## Policies

| ID | Policy | Feature | Status |
|---|---|---|---|
| `ASIS-POL-01` | Whenever an unknown user makes a request, provision a tenant with default settings and five meal slots | §5.1 | `built` |
| `ASIS-POL-02` | Whenever a tenant is deleted, run every module's eraser first | §6.5 | `built` |
| `ASIS-POL-03` | Whenever a meal is cooked, deduct its ingredients and create a batch for the servings left over | F6, F11 | `spec` |
| `ASIS-POL-04` | Whenever an archived recipe has future planned meals, ask the user to remove them or cancel | F3 | `spec` |
| `ASIS-POL-05` | Every day, remind about covered catering days whose choice deadline is today and that have no menu | F7 | `spec` |
| `ASIS-POL-06` | Every day, project stock over the look-ahead and report new shortfalls | F14 | `spec` |
| `ASIS-POL-07` | Every day, report lots and batches that expire within the warning window | F15 | `spec` |
| `ASIS-POL-08` | On every job run, import weight from Garmin with a 7-day overlap | F16 | `spec` |
| `ASIS-POL-09` | Whenever the Garmin sync fails, mark the connection failed and notify the user | F16 | `spec` |
| `ASIS-POL-10` | Whenever a shopping list ingredient is ticked, offer to add it to the fridge (optional) | F12 | `spec` |

## External systems

| System | Direction | Used for | Status |
|---|---|---|---|
| Entra External ID (shared tenant, `platform`) | inbound tokens | Sign-in; self-service sign-up is off | `built` |
| Garmin Connect Personal API | outbound | Weight import | `spec` |
| APNs | outbound | iOS push | `spec` |
| Web Push | outbound | Browser push | `spec` |

## Runtime

### Infrastructure (`infra/main`)

| Resource | Role | Status |
|---|---|---|
| Container app `meal-math-api` | REST API, 0–1 replicas | `built` |
| Container Apps job `meal-math-jobs` | Scheduled at 10:00 and 11:00 UTC for reminders and the Garmin sync | `partial` |
| Container Apps job `meal-math-migrate` | EF Core migrations, started by CI before each API rollout | `built` |
| Static Web App `stapp-meal-math` | Hosts the web client, with PR previews | `built` |
| Key Vault | For the APNs, VAPID and Garmin keys; no code reads it yet | `partial` |
| Storage account | ASP.NET Core data protection keys | `built` |
| Three managed identities | API, jobs, migrations | `built` |
| Entra registrations and user flow | API, web and iOS apps | `built` (iOS has no app yet) |

`platform` provides the Container Apps environment, the SQL server and database, and the External ID tenant. All containers run the image `ghcr.io/lukaszkot/meal-math-api`.

### Clients

| Client | What it does | Status |
|---|---|---|
| Web (React, `web/`) | Sign-in, an empty home page, and an ingredients page (search, add, edit, archive) | `partial` |
| iOS (SwiftUI) | — | `spec` |

## Where the sources disagree

Facts for the gap analysis. This file doesn't propose fixes.

| ID | Finding | Sources |
|---|---|---|
| `ASIS-D-01` | The fourth default slot is "Snack" in the spec and "Afternoon snack" in the code | Spec F4; ADR-0003, `ProvisionedTenant` |
| `ASIS-D-02` | `DELETE /api/v1/me` exists, but the spec's endpoint list doesn't have it | Spec §6.3; ADR-0003, `MeController` |
| `ASIS-D-03` | Settings and slots are created for each tenant, but nothing reads or changes them | `EnsureTenantHandler` |
| `ASIS-D-04` | The scheduled job is deployed and runs twice a day, but exits without doing anything | `infra/main/container_apps.tf`, `MealMath.Jobs` |
| `ASIS-D-05` | Slots are part of TenantSettings in the spec, but separate rows with their own ID in the code | Spec §5.2; `MealSlot` |
| `ASIS-D-06` | An archived ingredient keeps its name reserved, and can still be edited through the API. The spec covers neither case. | Spec F1; `CheckNameIsFreeAsync`, `UpdateIngredientHandler` |
| `ASIS-D-07` | Recipe math exists (`NutritionMath`, `BaseQuantity`, `Servings`, `PortionServings`), but only unit tests use it | `MealMath.Catalog.Domain` |
| `ASIS-D-08` | The spec asks for a generated OpenAPI document, with clients generated from it or checked against it. There is none; the web client's types are written by hand. | Spec §6.3; `web/src/ingredients/api.ts` |
| `ASIS-D-09` | Application Insights is decided, but neither the code nor the Terraform has it | ADR-0001, spec §6.6; `infra/main` |
| `ASIS-D-10` | The C4 model has no Meal Math system or containers (PA-52 and PA-476 are open) | `platform/workspace.dsl` |
| `ASIS-D-11` | ADR-0002 says `GET /me` returns the name from the token. It returns the name stored at provisioning, as ADR-0004 says. | ADR-0002, ADR-0004; `GetMeHandler` |

## Feature coverage

| Feature | Events | Aggregates | Status |
|---|---|---|---|
| F1 Ingredient catalog | `ASIS-EV-04`, `ASIS-EV-05`, `ASIS-EV-06` | `ASIS-AGG-Ingredient` | `built` |
| F2 Add recipe | `ASIS-EV-07`, `ASIS-EV-08` | `ASIS-AGG-Recipe` | `partial` (math only) |
| F3 Remove recipe | `ASIS-EV-09`, `ASIS-EV-12` | `ASIS-AGG-Recipe`, `ASIS-AGG-ScheduledMeal` | `spec` |
| F4 Schedule meal | `ASIS-EV-03`, `ASIS-EV-10`, `ASIS-EV-11`, `ASIS-EV-15` | `ASIS-AGG-ScheduledMeal`, `ASIS-ENT-MealSlot` | `partial` (default slots only) |
| F5 Remove meal schedule | `ASIS-EV-12`, `ASIS-EV-16`, `ASIS-EV-19` | `ASIS-AGG-ScheduledMeal`, `ASIS-AGG-CookedBatch` | `spec` |
| F6 Cooked / eaten tracking | `ASIS-EV-13`, `ASIS-EV-14`, `ASIS-EV-17`, `ASIS-EV-25`, `ASIS-EV-26` | `ASIS-AGG-ScheduledMeal`, `ASIS-AGG-CookedBatch`, `ASIS-AGG-InventoryLot` | `spec` |
| F7 Catering meals and choice reminder | `ASIS-EV-10`, `ASIS-EV-30`, `ASIS-EV-31`, `ASIS-EV-32`, `ASIS-EV-38`, `ASIS-EV-39`, `ASIS-EV-40` | `ASIS-AGG-CateringProvider`, `ASIS-AGG-CateringOrder`, `ASIS-AGG-ScheduledMeal`, `ASIS-AGG-DeviceRegistration`, `ASIS-AGG-NotificationLog` | `spec` |
| F8 Nutrition of a scheduled meal | none, a view | `ASIS-AGG-ScheduledMeal` | `spec` |
| F9 Daily calories and macros | none, a view | `ASIS-AGG-ScheduledMeal`, `ASIS-AGG-NutritionTarget` | `spec` |
| F10 Daily targets | `ASIS-EV-21` | `ASIS-AGG-NutritionTarget` | `spec` |
| F11 Servings and leftovers | `ASIS-EV-03`, `ASIS-EV-17`, `ASIS-EV-18`, `ASIS-EV-20` | `ASIS-AGG-CookedBatch`, `ASIS-AGG-TenantSettings` | `partial` (default shelf life only) |
| F12 Shopping list | `ASIS-EV-22`, `ASIS-EV-27`, `ASIS-EV-28`, `ASIS-EV-29` | `ASIS-AGG-ShoppingList`, `ASIS-AGG-InventoryLot` | `spec` |
| F13 Fridge inventory | `ASIS-EV-22`, `ASIS-EV-23`, `ASIS-EV-24`, `ASIS-EV-25` | `ASIS-AGG-InventoryLot` | `spec` |
| F14 Missing-ingredient reminder | `ASIS-EV-03`, `ASIS-EV-26`, `ASIS-EV-38`, `ASIS-EV-39`, `ASIS-EV-41` | `ASIS-AGG-InventoryLot`, `ASIS-AGG-NotificationLog`, `ASIS-AGG-DeviceRegistration`, `ASIS-AGG-TenantSettings` | `partial` (default look-ahead only) |
| F15 Expiry reminder | `ASIS-EV-03`, `ASIS-EV-38`, `ASIS-EV-39`, `ASIS-EV-42` | `ASIS-AGG-NotificationLog`, `ASIS-AGG-DeviceRegistration`, `ASIS-AGG-TenantSettings` | `partial` (default warning window only) |
| F16 Body weight | `ASIS-EV-33`, `ASIS-EV-34`, `ASIS-EV-35`, `ASIS-EV-36`, `ASIS-EV-37` | `ASIS-AGG-WeightEntry`, `ASIS-AGG-GarminConnection` | `spec` |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `ASIS-BC-TEN` | Tenancy | `ASIS-AGG-Tenant`, `ASIS-AGG-UserProfile`, `ASIS-AGG-TenantSettings`, `ASIS-ENT-TenantMembership`, `ASIS-ENT-MealSlot` |
| `ASIS-BC-CAT` | Catalog | `ASIS-AGG-Ingredient`, `ASIS-AGG-Recipe` |
| `ASIS-BC-PLN` | Planning | `ASIS-AGG-ScheduledMeal`, `ASIS-AGG-CookedBatch`, `ASIS-AGG-NutritionTarget` |
| `ASIS-BC-KIT` | Kitchen | `ASIS-AGG-InventoryLot`, `ASIS-AGG-ShoppingList` |
| `ASIS-BC-CTR` | Catering | `ASIS-AGG-CateringProvider`, `ASIS-AGG-CateringOrder` |
| `ASIS-BC-BOD` | Body | `ASIS-AGG-WeightEntry`, `ASIS-AGG-GarminConnection` |
| `ASIS-BC-NOT` | Notifications | `ASIS-AGG-DeviceRegistration`, `ASIS-AGG-NotificationLog` |
| `ASIS-AGG-Tenant` | Tenant | §5.1 |
| `ASIS-AGG-UserProfile` | UserProfile | §5.1 |
| `ASIS-AGG-TenantSettings` | TenantSettings | F11, F14, F15 |
| `ASIS-AGG-Ingredient` | Ingredient | F1 |
| `ASIS-AGG-Recipe` | Recipe (with RecipeLine) | F2, F3 |
| `ASIS-AGG-ScheduledMeal` | ScheduledMeal | F3, F4, F5, F6, F7, F8, F9 |
| `ASIS-AGG-CookedBatch` | CookedBatch | F5, F6, F11 |
| `ASIS-AGG-NutritionTarget` | NutritionTarget | F9, F10 |
| `ASIS-AGG-InventoryLot` | InventoryLot | F6, F12, F13, F14 |
| `ASIS-AGG-ShoppingList` | ShoppingList (with ShoppingLine) | F12 |
| `ASIS-AGG-CateringProvider` | CateringProvider | F7 |
| `ASIS-AGG-CateringOrder` | CateringOrder | F7 |
| `ASIS-AGG-WeightEntry` | WeightEntry | F16 |
| `ASIS-AGG-GarminConnection` | GarminConnection | F16 |
| `ASIS-AGG-DeviceRegistration` | DeviceRegistration | F7, F14, F15 |
| `ASIS-AGG-NotificationLog` | NotificationLog | F7, F14, F15 |
| `ASIS-ENT-TenantMembership` | TenantMembership | §5.1 |
| `ASIS-ENT-MealSlot` | MealSlot | F4 |
| `ASIS-EV-01` | Tenant provisioned | §5.1 |
| `ASIS-EV-02` | Tenant data deleted | §6.5 |
| `ASIS-EV-03` | Settings changed | F4, F11, F14, F15 |
| `ASIS-EV-04` | Ingredient created | F1 |
| `ASIS-EV-05` | Ingredient updated | F1 |
| `ASIS-EV-06` | Ingredient archived | F1 |
| `ASIS-EV-07` | Recipe added | F2 |
| `ASIS-EV-08` | Recipe edited | F2 |
| `ASIS-EV-09` | Recipe archived | F3 |
| `ASIS-EV-10` | Meal scheduled | F4, F7 |
| `ASIS-EV-11` | Scheduled meal changed | F4 |
| `ASIS-EV-12` | Scheduled meal removed | F3, F5 |
| `ASIS-EV-13` | Meal cooked | F6 |
| `ASIS-EV-14` | Meal eaten | F6 |
| `ASIS-EV-15` | Meal skipped | F4 |
| `ASIS-EV-16` | Meal reverted to planned | F5 |
| `ASIS-EV-17` | Leftover batch created | F6, F11 |
| `ASIS-EV-18` | Leftover portion reserved | F11 |
| `ASIS-EV-19` | Leftover portion released | F5 |
| `ASIS-EV-20` | Leftover portion consumed | F11 |
| `ASIS-EV-21` | Daily target set | F10 |
| `ASIS-EV-22` | Inventory lot added | F12, F13 |
| `ASIS-EV-23` | Inventory lot adjusted | F13 |
| `ASIS-EV-24` | Inventory lot discarded | F13 |
| `ASIS-EV-25` | Ingredients deducted | F6, F13 |
| `ASIS-EV-26` | Stock shortfall detected | F6, F14 |
| `ASIS-EV-27` | Shopping list generated | F12 |
| `ASIS-EV-28` | Shopping list item added | F12 |
| `ASIS-EV-29` | Shopping list item ticked | F12 |
| `ASIS-EV-30` | Catering provider saved | F7 |
| `ASIS-EV-31` | Catering order saved | F7 |
| `ASIS-EV-32` | Catering day marked chosen | F7 |
| `ASIS-EV-33` | Garmin connected | F16 |
| `ASIS-EV-34` | Garmin disconnected | F16 |
| `ASIS-EV-35` | Weight imported | F16 |
| `ASIS-EV-36` | Weight entered by hand | F16 |
| `ASIS-EV-37` | Garmin sync failed | F16 |
| `ASIS-EV-38` | Device registered | F7, F14, F15 |
| `ASIS-EV-39` | Device removed | F7, F14, F15 |
| `ASIS-EV-40` | Catering choice reminder sent | F7 |
| `ASIS-EV-41` | Missing-ingredient reminder sent | F14 |
| `ASIS-EV-42` | Expiry reminder sent | F15 |
| `ASIS-CMD-01` | `EnsureTenantCommand` | `ASIS-EV-01` |
| `ASIS-CMD-02` | `DeleteMyTenantCommand` | `ASIS-EV-02` |
| `ASIS-CMD-03` | `CreateIngredientCommand` | `ASIS-EV-04` |
| `ASIS-CMD-04` | `UpdateIngredientCommand` | `ASIS-EV-05` |
| `ASIS-CMD-05` | `ArchiveIngredientCommand` | `ASIS-EV-06` |
| `ASIS-RM-01` | `GetMeQuery` | §6.3 |
| `ASIS-RM-02` | `ListIngredientsQuery` | F1 |
| `ASIS-RM-03` | `GetIngredientQuery` | F1 |
| `ASIS-POL-01` | Whenever an unknown user makes a request, provision a tenant with default settings and five meal slots | §5.1 |
| `ASIS-POL-02` | Whenever a tenant is deleted, run every module's eraser first | §6.5 |
| `ASIS-POL-03` | Whenever a meal is cooked, deduct its ingredients and create a batch for the servings left over | F6, F11 |
| `ASIS-POL-04` | Whenever an archived recipe has future planned meals, ask the user to remove them or cancel | F3 |
| `ASIS-POL-05` | Every day, remind about covered catering days whose choice deadline is today and that have no menu | F7 |
| `ASIS-POL-06` | Every day, project stock over the look-ahead and report new shortfalls | F14 |
| `ASIS-POL-07` | Every day, report lots and batches that expire within the warning window | F15 |
| `ASIS-POL-08` | On every job run, import weight from Garmin with a 7-day overlap | F16 |
| `ASIS-POL-09` | Whenever the Garmin sync fails, mark the connection failed and notify the user | F16 |
| `ASIS-POL-10` | Whenever a shopping list ingredient is ticked, offer to add it to the fridge (optional) | F12 |
| `ASIS-D-01` | The fourth default slot is "Snack" in the spec and "Afternoon snack" in the code | F4, ADR-0003 |
| `ASIS-D-02` | `DELETE /api/v1/me` exists, but the spec's endpoint list doesn't have it | §6.3, ADR-0003 |
| `ASIS-D-03` | Settings and slots are created for each tenant, but nothing reads or changes them | — |
| `ASIS-D-04` | The scheduled job is deployed and runs twice a day, but exits without doing anything | — |
| `ASIS-D-05` | Slots are part of TenantSettings in the spec, but separate rows with their own ID in the code | §5.2 |
| `ASIS-D-06` | An archived ingredient keeps its name reserved, and can still be edited through the API. The spec covers neither case. | F1 |
| `ASIS-D-07` | Recipe math exists (`NutritionMath`, `BaseQuantity`, `Servings`, `PortionServings`), but only unit tests use it | — |
| `ASIS-D-08` | The spec asks for a generated OpenAPI document, with clients generated from it or checked against it. There is none; the web client's types are written by hand. | §6.3 |
| `ASIS-D-09` | Application Insights is decided, but neither the code nor the Terraform has it | ADR-0001, §6.6 |
| `ASIS-D-10` | The C4 model has no Meal Math system or containers (PA-52 and PA-476 are open) | — |
| `ASIS-D-11` | ADR-0002 says `GET /me` returns the name from the token. It returns the name stored at provisioning, as ADR-0004 says. | ADR-0002, ADR-0004 |
