# Meal Math — Design Specification

**Date**: 2026-11-24
**Status**: draft (for review)
**Owner**: Łukasz Kot (with Claude Code)
**Jira**: TBD (no epic yet)

## 1. Purpose

Meal Math plans meals and tracks nutrition. You define recipes from your own ingredients, schedule home-cooked and catering (box diet) meals, see kcal and macros against daily targets, and generate a shopping list from the plan and what's in the fridge. The app sends reminders for catering menu deadlines, missing ingredients and expiring food. Body weight comes from Garmin Connect.

It's built as a **multi-tenant SaaS** from day one, following the portfolio's "designed as if it could serve many users" principle (see `platform` ADR-0002). In practice it serves **only the owner**, it's **free** (no billing), and there's **no public sign-up**.

## 2. Decisions taken during requirements

| Topic | Decision |
|---|---|
| "Ordered meal" | A meal from an external **catering / box-diet** provider. You choose its menu on the provider's side N days ahead. |
| Users | Single user per account, **multi-tenant SaaS**: every row is tenant-scoped. No households in v1. |
| SaaS scope | Serves only the owner in practice. **Free**: no billing or plans. **No public sign-up**: self-service sign-up is disabled in the External ID user flow. |
| Repo | **Public** from day one (same posture as `email-triage`, `platform` ADR-0001). |
| Macros | kcal, protein, carbs and fat only. |
| Targets | One target per effective date range. No per-weekday or training-day variants. |
| Reminder time | **12:00** local time, per tenant setting. |
| Nutrition data | **Manual only**: each tenant keeps its own ingredient catalog. No external food database. |
| Catering entry | **Manual per meal**: name, slot, kcal and macros. Catering meals have no ingredients, so they never affect the fridge or the shopping list. |
| Reminder channels | **iOS push (APNs)** and **Web Push**. |
| iOS offline | **Read-only cache**. Shopping-list check-offs are queued and synced later. |
| Extras in scope | Cooked/eaten tracking, servings and leftovers, Garmin Connect weight import. |

## 3. Features

Each feature is listed with acceptance criteria that can be verified.

### F1. Ingredient catalog (prerequisite for recipes)
- Create, edit and archive ingredients: name; base unit (`g` or `ml`); kcal, protein, carbs and fat **per 100 base units**; optional `gramsPerPiece` (or `mlPerPiece`) so you can enter "2 eggs".
- An archived ingredient can't be added to new recipes. Existing recipes and inventory that use it keep working.
- Names are unique per tenant, ignoring case.

### F2. Add recipe
- Fields: name, description, **servings** (≥ 1), ingredient lines (ingredient, quantity, unit ∈ {base unit, `piece` if the ingredient defines a piece size}).
- The app computes and shows total and **per-serving** kcal, protein, carbs and fat.
- Edits are versioned only in the sense that meals already eaten keep a **nutrition snapshot** (see F6), so editing a recipe never changes history.

### F3. Remove recipe
- Removing a recipe **archives** it (soft delete). It disappears from pickers and lists.
- If future planned meals use the recipe, the user sees them and chooses to **remove those meals too** or **cancel**. Eaten or past meals stay, through their snapshot.

### F4. Schedule meal
- A scheduled meal has a **date**, a **slot** and a **source**:
  - `Recipe`: a recipe plus a portion in servings (e.g. 1.5).
  - `Leftover`: a portion from an existing cooked batch (F11).
  - `Catering`: name, provider, and kcal and macros entered by hand (F7).
- Slots are configurable per tenant. The defaults are Breakfast, Second breakfast, Lunch, Snack and Dinner. One slot can hold several meals.
- Meal status: `Planned` → `Eaten` | `Skipped`.

### F5. Remove meal schedule
- Deletes a `Planned` meal. An `Eaten` meal can be reverted to `Planned` (undo), but the app doesn't delete it silently.
- Removing a planned `Leftover` meal frees its reserved portion back to the batch.

### F6. Cooked / eaten tracking
- **Mark eaten**: stores a nutrition snapshot (kcal and macros for that portion) on the meal and counts it in "actual" intake.
- **Cook** (recipe meals only): you confirm the batch size, which defaults to the recipe's servings. The app:
  1. deducts the scaled ingredient quantities from inventory, oldest expiry first (FEFO). If stock is short, you're warned and the inventory floors at 0;
  2. creates a **cooked batch** for the servings not taken by this meal (F11).
- Cooking and eating are separate actions, because you can cook on Sunday and eat on Monday. A shortcut, "cooked & eaten", does both.

### F7. Catering meals and choice reminder
- **Catering provider**: name, plus **choice deadline in days** (e.g. 3 = you must choose the menu at least 3 days before delivery).
- **Catering order**: provider, date range and covered slots. This is the period you paid for.
- For every covered day that has **no catering meal entered yet**, a reminder fires on `deliveryDate − deadlineDays`, at the tenant's reminder time (12:00). One reminder covers all days due on that date, e.g. "Choose your Maczfit menu for Thu 27 Nov".
- The reminder for a day resolves once a catering meal is entered for each covered slot of that day, or the day is marked "chosen, details later".

### F8. Nutrition of a scheduled meal
- Every meal card shows kcal, protein, carbs and fat for its portion. Recipe and leftover meals are computed live from the current recipe until eaten, then from the snapshot. Catering meals use the entered values.

### F9. Daily calories and macros
- Per day the app shows: **Planned** (all non-skipped meals), **Eaten** (eaten meals only) and **Target**, with the difference and the % of target for kcal, P, C and F.
- A week view shows the same numbers per day, plus a weekly average.

### F10. Daily targets
- Targets: kcal, protein g, carbs g, fat g. Each macro is optional.
- Targets are **effective-dated**: a new target applies from a chosen date onward, and past days are compared against the target in force at the time.

### F11. Servings and leftovers
- A **cooked batch** records: recipe, cooked date, servings remaining, and an expiry date (default: cooked date + 3 days, editable).
- A batch shows up in the fridge view and can be scheduled as `Leftover` meals. Scheduling reserves servings and eating consumes them.
- Batches near expiry trigger the expiry reminder (F15).

### F12. Shopping list
- You generate it for a **date range**, defaulting to the next 7 days. Required quantity per ingredient = the sum over `Planned` recipe meals in range that **aren't yet cooked**, scaled by portion. If a recipe is scheduled for several meals, the app assumes one batch per meal.
- Net quantity = required − usable inventory. Inventory counts as usable when it doesn't expire before the meal date that needs it (FEFO projection, see F14).
- The list holds generated lines (with "why": which meals need them) and **manual lines** (free text or an ingredient). You can tick lines off. Regenerating keeps manual lines and ticks.
- Optional: ticking an ingredient line offers "add to fridge" with quantity and expiry pre-filled.

### F13. Fridge inventory
- Inventory lots: ingredient, quantity (base unit or pieces), optional expiry date, added date. One ingredient can have several lots with different expiries.
- You can add, edit, consume (manual adjustment) and discard lots.
- Cooking (F6) consumes lots automatically. Cooked batches (F11) are listed alongside.

### F14. Missing-ingredient reminder
- A daily job projects inventory forward over a **look-ahead horizon** (default 3 days, per tenant). It walks planned, uncooked recipe meals in date order, consumes inventory FEFO, and skips lots that expire before the meal date.
- Any shortfall produces one grouped notification, e.g. "Missing for Wed dinner (Chili): 300 g minced beef, 1 onion". The app doesn't repeat a reminder for the same shortfall unless the shortfall changes.

### F15. Expiry reminder
- A daily job checks inventory lots and cooked batches that expire within a **warning window** (default 2 days, per tenant). It sends one grouped notification per day and notes whether each item is already planned to be used.

### F16. Body weight (Garmin Connect)
- The app imports daily weight from the **Garmin Connect Developer Program**. A manual weight entry is the fallback.
- The weight chart sits next to daily kcal adherence (e.g. a 30/90-day view).
- Integration details and constraints are in §6.4.

## 4. Out of scope for v1 (candidates for later)

- Households / shared fridge and lists (the data model leaves room for it, see §5.1)
- External food database, barcode scanning, recipe import from URL
- Catering provider integrations (menu scraping)
- Pack-size rounding on the shopping list, prices, store sections
- Meal suggestions ("what can I cook with what's expiring"), AI features
- Micronutrients, fiber and sugar
- Billing / subscription plans, public self-sign-up
- Per-weekday or training-day targets
- Email notifications

## 5. Domain model

### 5.1 Tenancy
- **Tenant** = one account. In v1 a tenant has exactly one **User** (the Entra External ID subject `oid`). The `TenantId` lives on every aggregate. EF Core global query filters enforce isolation, and the tenant comes from the token only, never from the request body.
- A `TenantMembership(TenantId, UserId, Role)` table exists from the start, so households later only means allowing more than one membership row.

### 5.2 Entities (aggregate roots in bold)

```
**Tenant**            Id, Name, TimeZone (IANA), CreatedAt
**UserProfile**       Id (= Entra oid), TenantId, DisplayName
**TenantSettings**    TenantId, Slots[], LookAheadDays=3, ExpiryWarningDays=2,
                      LeftoverDefaultDays=3, ReminderTimeOfDay=12:00
**Ingredient**        Id, TenantId, Name, BaseUnit(g|ml), Kcal100, Protein100,
                      Carbs100, Fat100, UnitsPerPiece?, ArchivedAt?
**Recipe**            Id, TenantId, Name, Description, Servings, ArchivedAt?
  RecipeLine          IngredientId, Quantity, Unit(base|piece)
**ScheduledMeal**     Id, TenantId, Date, SlotId, Status(Planned|Eaten|Skipped),
                      Source(Recipe|Leftover|Catering), PortionServings?,
                      RecipeId?, CookedBatchId?, CateringOrderId?,
                      CateringName?, ManualNutrition?, NutritionSnapshot?, CookedAt?
**CookedBatch**       Id, TenantId, RecipeId, CookedOn, ServingsTotal,
                      ServingsRemaining, ExpiresOn
**InventoryLot**      Id, TenantId, IngredientId, Quantity (base units),
                      ExpiresOn?, AddedOn
**ShoppingList**      Id, TenantId, From, To, GeneratedAt
  ShoppingLine        IngredientId? | FreeText, Quantity?, Unit?, Checked,
                      IsManual, Reasons[] (meal ids)
**NutritionTarget**   Id, TenantId, EffectiveFrom, Kcal, ProteinG?, CarbsG?, FatG?
**CateringProvider**  Id, TenantId, Name, ChoiceDeadlineDays
**CateringOrder**     Id, TenantId, ProviderId, From, To, CoveredSlotIds[],
                      ChosenDays[] (date marked "chosen, details later")
**WeightEntry**       Id, TenantId, Date, WeightKg, Source(Garmin|Manual), ExternalId?
**GarminConnection**  TenantId, CredentialRef (Key Vault secret name), LastSyncAt, Status
**DeviceRegistration** Id, TenantId, UserId, Channel(Apns|WebPush),
                      Token / Subscription JSON, CreatedAt, LastSeenAt
**NotificationLog**   Id, TenantId, Kind, DedupeKey, SentAt, Payload
```

`Nutrition` is a value object (`Kcal, ProteinG, CarbsG, FatG`) with `+` and `× scalar`. All nutrition math lives in the Domain layer and is unit-tested: recipe totals, per serving, portion scaling, piece→base-unit conversion and daily sums.

### 5.3 Key rules
- Quantities are stored in **base units** (g or ml). `piece` converts at input time through `UnitsPerPiece`, and the UI shows the original unit.
- Dates are **local dates in the tenant's time zone**. Jobs evaluate "today" per tenant.
- A `NutritionSnapshot` is written when a meal is marked eaten and is never recomputed.
- The FEFO projection (used by F12 and F14) is a single pure domain service: `InventoryProjection.Project(lots, batches, plannedMeals, horizon) → shortfalls[]`.

## 6. Architecture

### 6.1 Overview

```
 React SPA (Static Web App, Free) ─┐
                                   ├─ HTTPS + JWT ──► meal-math-api (Container App, min 0) ──► free-tier SQL DB
 iOS app (SwiftUI) ────────────────┘   (Entra External ID)   │  REST API               (shared logical server)
                                                             │
                          meal-math-jobs (Container Apps Job, cron) ─┬─► APNs
                            reminders, Garmin sync                   ├─► Web Push (VAPID)
                                                                     └─► Garmin Connect API
                          Key Vault (APNs key, VAPID key, Garmin credentials)
                          Application Insights (sampled)
```

The API and job run in the **shared Container Apps environment** (`platform` ADR-0004, PA-12). The database is a free-tier database on the **shared Azure SQL logical server** (PA-13/PA-14; ADR-0005 once written). Sign-in goes through the **shared Entra External ID tenant** (ADR-0002). Container images go to **GHCR**. This is the same hosting pattern as `email-triage` (PA-18, PA-19).

### 6.2 Components

| Component | Tech | Notes |
|---|---|---|
| `meal-math-api` | .NET 11 (STS, supported to 2028-11-14, the same end date as .NET 10 LTS), ASP.NET Core, EF Core, Azure SQL. Plan the move to .NET 12 LTS (expected Nov 2027) before that date | One container app, `minReplicas = 0`, image from GHCR. REST API only. CORS allows the Static Web App origin. JWT bearer auth only (no cookies). Data protection keys persisted to Blob Storage per ADR-0004's .NET note. |
| `meal-math-jobs` | Same image, different entrypoint | **Container Apps Job** on cron. Job cron runs in UTC, so it fires at **10:00 and 11:00 UTC**, which covers 12:00 Europe/Warsaw in summer and winter time. Each run handles only tenants whose local reminder time has passed and that haven't been notified today (`NotificationLog` dedupe), so exactly one reminder batch goes out per day. Covers F7, F14 and F15 plus the Garmin sync. Zero cost between runs. Supporting other time zones later means adding cron hours. |
| Web | React + TypeScript (Vite), MSAL.js, TanStack Query, Material UI, hosted on **Azure Static Web Apps (Free)**, deployed by CI | Web Push through a service worker. Note: on iPhone, Safari supports Web Push only for a web app added to the Home Screen, so the native app covers iPhone. |
| iOS | Swift / SwiftUI, MSAL for iOS, APNs | Read-only cache (SwiftData) of the next 7 days of plan, the current shopping list and inventory. Shopping check-offs go to an outbox queue and sync when online. |
| Database | Azure SQL Database, **free-tier General Purpose serverless** (`use_free_limit`) on the shared logical server | The app owns its database, its managed-identity access and its EF Core migrations (PA-13). Free allowance: 100k vCore-seconds and 32 GB per month. If the allowance runs out, the database stays online and the overage is billed (`BillOverUsage`, platform ADR-0005). The database auto-pauses after 15 minutes of inactivity, and the first request after a pause has a resume delay, on top of the container cold start. |
| Secrets | Azure Key Vault + managed identity | APNs `.p8` key, VAPID private key, Garmin credentials (one secret per tenant connection). No secret values in the repo. |
| Notifications | Direct APNs (HTTP/2, token auth) and Web Push (VAPID) from the job | No Notification Hubs at this scale. Wrapped behind `INotificationSender` so it could be swapped later. |

### 6.3 API (REST, `/api/v1`, tenant implied by token)

```
GET                  /me                            signed-in user (oid, name, email)
GET/POST/PUT/DELETE  /ingredients[/{id}]           (DELETE = archive)
GET/POST/PUT/DELETE  /recipes[/{id}]               (DELETE = archive; ?removeFutureMeals=true)
GET                  /meals?from=&to=
POST/PUT/DELETE      /meals[/{id}]
POST                 /meals/{id}/eat | /skip | /plan (undo)
POST                 /meals/{id}/cook               { batchServings }
GET                  /batches
GET/POST/PUT/DELETE  /inventory[/{id}]
GET                  /days/{date}/summary          planned / eaten / target
GET                  /days/summary?from=&to=
GET/POST             /targets
POST                 /shopping-lists/generate      { from, to }
GET/PUT              /shopping-lists/current
PATCH                /shopping-lists/current/lines/{id}   { checked }
POST                 /shopping-lists/current/lines        (manual line)
GET/POST/PUT/DELETE  /catering/providers[/{id}]
GET/POST/PUT/DELETE  /catering/orders[/{id}]
POST                 /catering/orders/{id}/chosen/{date}
GET/POST             /weight
POST/DELETE          /garmin/connection
POST/DELETE          /devices                       (APNs token / Web Push subscription)
GET/PUT              /settings
```

An OpenAPI document is generated from the API. The React and Swift clients are generated from it, or at least checked against it.

### 6.4 Garmin Connect integration

Garmin relaunched the Connect Developer Program in October 2026 with three tiers. Sources: [DC Rainmaker](https://www.dcrainmaker.com/2026/10/garmin-connect-api-revamps-connect-developer.html), [the5krunner](https://the5krunner.com/2026/10/22/garmin-personal-api/).
- **Personal**: free. You create the key yourself in Garmin Connect, with no application. Pull-only access to **your own** activity and health data. Garmin says it isn't for apps that serve other people.
- **Starter**: free business tier, up to 1,000 users, approval reported as "virtually instant" (results vary).
- **Enterprise**: paid.

Because the app is a multi-tenant SaaS but has one real user today:
- **Phase A (now)**: the owner's tenant uses the **Personal** key, stored in Key Vault. The job pulls weight from the dedicated weight endpoint (below).
- **Phase B (only if a second real user is ever onboarded)**: apply for **Starter** and move to per-user consent (OAuth). As long as the app serves only the owner, the Personal tier is within its terms, so Phase B isn't planned.
- Code sits behind `IWeightSource`, with `GarminPersonalWeightSource` first and `GarminStarterWeightSource` later. Manual entry is always available.

**Personal API mechanics.** Verified against Garmin's official client, [`garmin/connect-personal-api-python`](https://github.com/garmin/connect-personal-api-python) (v1.1.0, 2026-11-20):

- Base URL: `https://personal.connectapi.garmin.com`
- **Auth is a two-step key → JWT exchange**, not OAuth:
  1. `POST /personalapitoken-service/personal-api/personal-api-key/token` with header `Authorization: ApiKey {key}`. The response body is a raw JWT bearer token, with its expiry in the `exp` claim.
  2. Data calls send `Authorization: Bearer {jwt}`.
  - A token can be revoked before `exp`. Calls then return `401`, and the fix is to exchange the key for a new token.
- **Weight**: `GET /weight-service/weight/range/{yyyy-MM-dd}/{yyyy-MM-dd}?includeAll=true`. The date range is inclusive and returns all weight data in it. There's also `GET /goal-service/goal/user/effective/weightgoal/{start}/{end}` for weight goals, which v1 doesn't use.
- All 26 endpoints are read-only GETs.

**Sync design (`GarminPersonalWeightSource`, run by `meal-math-jobs`):**
- Each run reads the API key from Key Vault and exchanges it for a fresh JWT. The job runs only twice a day, so it doesn't cache tokens. If a data call returns `401`, the job exchanges the key once more and retries once.
- The job pulls the range `LastSyncAt − 7 days … today` and upserts `WeightEntry` by its Garmin measurement id. The 7-day overlap catches back-dated or late-synced scale entries. The first sync backfills 90 days.
- If a run still fails (key revoked or deleted in Garmin Connect), it sets `GarminConnection.Status = Failed` and sends one push notification ("Garmin sync failed: create a new Personal API key"). Manual entry keeps working.
- If the user enters a weight manually for a date that Garmin also has, both entries are kept and the chart prefers the Garmin value. *(Assumption, easy to flip.)*

**Still unknown, so phase 6 starts with a short spike** that calls the endpoint with the real key and records a sanitized response as a test fixture:
- **Response shape and units.** Garmin's client returns raw JSON, and its tests contain no response fixtures. Garmin Connect has historically reported weight in grams, but that's unverified here.
- **Rate limits.** Neither the client nor its README documents any. Two calls a day per tenant is far below any plausible limit.

### 6.5 Security and privacy
- Tenant isolation through global query filters, plus an integration test per endpoint showing that tenant A can't read or modify tenant B's data.
- **Body weight is health data** (special-category data under GDPR Art. 9). While the app serves only the owner, that doesn't require extra consent or export flows. If others were ever onboarded, those flows would be needed. The schema supports per-tenant hard delete from v1.
- Public repo: no tenant IDs, keys or personal data in the repo or its history, only GitHub Variables and Key Vault references.
- Least-privilege managed identity for the API and the job (Key Vault secrets user, SQL contained user).

### 6.6 Cost posture
- Compute: scale to zero (container app `min 0`, job runs only on cron).
- The database is free tier. The job wakes the database only twice a day (§6.2), which keeps usage well within the 100k vCore-seconds monthly allowance.
- Static Web Apps Free: the subscription allows 10 Free apps, shared across the portfolio.
- Application Insights with sampling and short retention.

## 7. Repository layout (proposed)

```
meal-math/
  src/
    BuildingBlocks/           SharedKernel, Persistence (tenant filter and guard)
    Hosts/MealMath.Api/       ASP.NET Core host, REST API only (web is on Static Web Apps)
    Hosts/MealMath.Jobs/      job entrypoints (scheduled reminders/sync, migrations)
    Modules/<Module>/         Domain, Contracts, Application, Infrastructure, UnitTests (ADR-0005):
                              Tenancy, Catalog, Planning, Kitchen, Catering, Body, Notifications
  tests/                      Domain unit, API integration (Testcontainers SQL), E2E (Playwright)
  web/                        React + Vite
  ios/                        Xcode project (SwiftUI)
  infra/                      Terraform: container app, job, SQL, Key Vault, app registration
  .github/workflows/          build/test, image push, terraform plan/apply (OIDC, CI-only)
  docs/                       this spec, app ADRs
```

## 8. Delivery phases

Tracked in Jira project **PA**, label `meal-math`: one epic per phase, plus a repo-foundations epic.

1. **Foundation**: repo, CI, Terraform for the app's resources, app registration in the shared tenant, auth end to end, tenancy filters.
2. **Core nutrition**: F1, F2, F3, F4, F5, F8, F9, F10 (web first).
3. **Kitchen**: F6, F11, F12, F13.
4. **Reminders**: device registration, jobs, F7, F14, F15 (web push first, then APNs).
5. **iOS app**: feature parity for viewing, eat/cook actions, shopping list with offline cache, APNs.
6. **Weight**: F16 Phase A (Personal API).

## 9. Platform dependencies (changes outside this repo)

- `platform` ADR-0004 (shared Container Apps environment) is still **proposed**, and the environment exists only on branch `task/PORT-TBD-shared-container-apps`. Meal Math can't deploy until it's accepted and provisioned (**PA-11**, **PA-12**).
- Shared Azure SQL logical server: ADR-0005 (**PA-13**) and provisioning (**PA-14**).
- Shared External ID tenant imported into Terraform (**PA-10**) before the app registrations.
- `platform/workspace.dsl`: add a `Meal Math` software system (Runs on shared compute, Authenticates via shared identity, uses Garmin Connect as an external system).
- `platform` outputs needed as GitHub Variables: the Container Apps environment ID and its resource group, plus the existing External ID tenant outputs.
- **Apple Developer account** (the owner is creating it): needed for APNs, the APNs `.p8` key and TestFlight. Blocks the APNs part of phase 4 and phase 5, but not the web work.

## 10. Open questions

None blocking. Two items are settled during implementation and recorded in this spec when done:

1. **Garmin weight response shape and units**: the spike at the start of phase 6 (§6.4).
2. **Manual vs Garmin weight on the same date**: the assumption is to prefer Garmin (§6.4).

Confirmed by the owner (2026-11-24): the product name is **Meal Math**. Defaults are look-ahead 3 days, expiry warning 2 days, leftover shelf life 3 days and reminders at 12:00.
