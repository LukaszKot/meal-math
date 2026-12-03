# ADR-0001: Hosting and runtime on the shared portfolio platform

**Date**: 2026-12-02
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-51

## Context

Meal Math has a .NET REST API used by a React web client and a SwiftUI iOS app (design spec §6.1). It also has scheduled background work: the daily reminders for catering choices, missing ingredients and expiring food (F7, F14, F15), and the Garmin Connect weight sync (§6.4). Reminders go out as iOS push and Web Push. There's one real user today, and the app sits idle most of the day, so it should cost close to nothing while idle. The repo is public, so it can't hold secrets or cloud identifiers.

`platform` already provides most of what the app needs:

- the shared Entra External ID tenant (platform ADR-0002);
- one shared Container Apps environment (platform ADR-0004);
- one shared Azure SQL logical server with a free-tier database per app (platform ADR-0005);
- per-app onboarding: resource group, Terraform state and CI identity (platform ADR-0007).

This ADR decides how Meal Math uses that platform, which runtime it targets, and how it sends push notifications.

## Decision

### Compute

- **`meal-math-api`** runs as a **container app** in the shared environment with `minReplicas = 0`, so it scales to zero when idle. It serves the REST API only. Auth is JWT bearer only (no cookies), and CORS allows only the Static Web App's origin.
- **`meal-math-jobs`** uses the same image with a different entrypoint and runs as **Container Apps Jobs** in the same environment. A job runs only when it's triggered, and nothing is billed between runs.
  - A **scheduled** job runs at **10:00 and 11:00 UTC**. Together these cover 12:00 Europe/Warsaw in both summer and winter time. Each run handles only tenants whose local reminder time has passed and that haven't been notified today (`NotificationLog` dedupe), so exactly one reminder batch goes out per day. The same run does the Garmin sync (spec §6.2).
  - A **manually triggered** job runs EF Core migrations. CI starts it and waits for it to succeed before rolling out a new API revision. This meets platform ADR-0005's rule that migrations run inside Azure, because GitHub-hosted runners can't reach the SQL server.
- **ASP.NET Core Data Protection** keys are persisted to Blob Storage, as platform ADR-0004 requires for .NET apps on Container Apps.

### Runtime

- The backend targets **.NET 11** (STS). It's supported until 2028-11-14, the same end date as .NET 10 LTS, so choosing it costs no support time.
- The move to **.NET 12 LTS** (expected November 2027) has to happen before that date.

### Database

- Meal Math uses **one free-tier serverless database on the shared platform SQL server**, as platform ADR-0005 decides. It's General Purpose serverless Gen5 with `useFreeLimit = true` and `freeLimitExhaustionBehavior = BillOverUsage`, and its maximum vCores are capped low. If the monthly allowance runs out, the database stays online and the overage is billed.
- **`platform` creates the database** and its users: the API's and the jobs' managed identities, and the owner. **Meal Math owns the contents**: the schema, the EF Core migrations, and which roles its identities need.
- Connections use **Entra managed identity only** (`Authentication=Active Directory Managed Identity`). There's no SQL password anywhere.
- **The free allowance (about 27.8 vCore-hours a month) should cover this load comfortably.** The scheduled job wakes the database twice a day, and interactive use is a few short sessions a day. Each wake costs the activity plus the fixed 15-minute auto-pause delay.

### Web client

- The React SPA is hosted on **Azure Static Web Apps, Free plan**, as one site in Meal Math's resource group. The API is a separate container app, not an SWA-linked backend.
- Static Web Apps isn't offered in Poland Central, so the site's resource goes in **West Europe**, as with PromptCards. The content itself is served from SWA's global edge.

### Container images

- Images are published to **GitHub Container Registry**: `ghcr.io/lukaszkot/meal-math-api`, and `ghcr.io/lukaszkot/meal-math-jobs` if the jobs ever need a separate image.
- They're tagged `sha-<short>` on every merge to `main`, and `latest` for the newest one, as in TaskHive and PromptCards.
- The repo is public, so the packages are public too. Container Apps pulls them without registry credentials.

### Push notifications

- The scheduled job sends push **directly**: to **APNs** over HTTP/2 with token-based auth (the `.p8` key), and to browsers through **Web Push** with VAPID. There's no Azure Notification Hubs in between.
- Both sit behind `INotificationSender`, so a broker could be swapped in later without touching the reminder logic.
- Device registrations (APNs tokens and Web Push subscriptions) live in Meal Math's own database (`DeviceRegistration`), registered through `POST /api/v1/devices`.

### Secrets and telemetry

- **Key Vault** with RBAC authorisation, in Meal Math's resource group. The API and jobs read it through their managed identities. It holds the APNs `.p8` key, the VAPID private key, and one Garmin credential per tenant connection. Nothing secret goes in the repo or Terraform state.
- **Application Insights**, workspace-based, with sampling. It writes to the **shared Log Analytics workspace** behind the platform Container Apps environment, as in PromptCards.

## Alternatives Considered

### Alternative 1: SPA served from the API container
- **Pros**: one deployment and one origin, so no CORS. The design spec's first repository layout had the API serving `web/dist`.
- **Cons**: every page load hits the API container. After idle, the user waits for a replica to start just to see the shell, and static traffic keeps the replica awake longer. Web releases would also need an API image rebuild.
- **Why not**: SWA Free serves the SPA from the edge at no cost and keeps the web deployment independent. CORS for one known origin is a single setting.

### Alternative 2: Meal Math's own serverless database (a paid database or a separate server)
- **Pros**: Meal Math controls its own server's firewall and Entra admin. A paid database has no free-tier limits.
- **Cons**: a second server to configure and watch. A paid serverless database bills for every vCore-second from the first one.
- **Why not**: platform ADR-0005 already gives every app a free database on a shared server, with per-database users for isolation.

### Alternative 3: Azure Notification Hubs
- **Pros**: one API for APNs and Web Push (VAPID is supported for Chrome, Edge and Firefox), with tag-based audience sends and built-in device registration. The Free tier includes 1 million pushes and 500 active devices ([pricing](https://azure.microsoft.com/en-us/pricing/details/notification-hubs/)).
- **Cons**:
  - It's one more resource with its own credentials (APNs and VAPID keys get uploaded to it) and its own connection string to keep secret.
  - Device registrations would live in two places, the hub and Meal Math's database.
  - The Free tier has no SLA.
  - Notification Hubs' browser push doesn't cover Safari ([browser push](https://learn.microsoft.com/en-us/azure/notification-hubs/browser-push)).
- **Why not**: at one user and a handful of pushes a day, a broker adds a resource and a secret without saving any real work. Direct APNs and VAPID sends are well supported by .NET libraries, and `INotificationSender` keeps the option open.

### Alternative 4: Azure Container Registry
- **Pros**: private registry in the same Azure tenant, and pulls through managed identity.
- **Cons**: Basic costs about $5 a month, and it's one more resource.
- **Why not**: the images contain nothing private, since the repo is public, and GHCR is free for public packages.

### Alternative 5: .NET 10 LTS
- **Pros**: the long-term support release, and the default choice for a new service.
- **Cons**: its support ends on 2028-11-14, the same date as .NET 11, with an older feature set.
- **Why not**: both need the move to .NET 12 LTS by the same date, so .NET 11 gives newer features for no extra support risk. TaskHive and PromptCards use .NET 11 too.

### Alternative 6: Background work in the API process
- **Pros**: one deployment. A hosted service can run the reminders and the sync on a timer.
- **Cons**: a timer needs a running replica, so the API could never scale to zero.
- **Why not**: the background work is a fixed twice-daily batch. A cron-triggered Container Apps Job is the simplest fit and costs nothing between runs.

## Consequences

### Positive
- Idle cost is close to zero. The API scales to zero, the jobs run only when triggered, the database is free within its allowance, and SWA Free and GHCR cost nothing at this scale.
- No passwords anywhere. SQL, Blob and Key Vault are reached through managed identities.
- The app reuses `platform`'s environment, SQL server, tenant and workspace, and follows the same hosting pattern as TaskHive and PromptCards, so its resource group holds only what's specific to Meal Math.
- Push delivery has no extra Azure resource and no third-party broker.

### Negative
- **Cold starts stack up.** The first request after idle waits for a Container Apps replica to start and for the database to resume, which can take tens of seconds. The iOS read-only cache hides this for viewing, but the web client doesn't.
- **A runtime deadline.** The move to .NET 12 LTS has to be done before 2028-11-14.
- **Meal Math owns push delivery.** That includes APNs token-auth JWT signing, handling expired or unregistered tokens and subscriptions (APNs `410`, Web Push `404`/`410`), and retries.
- **`platform` must onboard Meal Math** (platform ADR-0007): the resource group, the CI identity, the database and its users, and the outputs the app needs.
- **Two workloads to build and deploy**, the API and the jobs (scheduled and migration), besides the web site.

### Risks
- **A failed migration blocks a release.** If the migration job fails, CI stops before the new API revision rolls out, and the old revision keeps running. Migrations must stay backward compatible with the running API for that to be safe.
- **APNs depends on the Apple Developer account**, which doesn't exist yet (spec §9). Web Push and the rest of the app don't depend on it.
- **Shared free-tier limits**: 10 free databases (platform ADR-0005) and 10 SWA Free apps per subscription, shared across the portfolio.
- **Time zones.** The 10:00 and 11:00 UTC schedule only covers 12:00 in Europe/Warsaw. Supporting other time zones means adding cron hours.
