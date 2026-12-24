# ADR-0006: Meal Math becomes the Nutrition module of CrossPeak, and everything is renamed

**Date**: 2026-12-24
**Status**: accepted (2026-12-24)
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-528

## Context

The owner wants a cross-training planner: running, mountains, climbing, gym and cycling, adapted to goals, conditions, readiness and injuries (see the [design spec](../design-spec.md)). Training and nutrition share several things:

- one athlete;
- one Garmin connection (weight today; activities, sleep and HRV next);
- one notification channel;
- one daily view.

F34 sets nutrition targets from the training load of the day.

Meal Math already has:

- the hosting (ADR-0001);
- identity (ADR-0002);
- tenancy (ADR-0003);
- the Mediator pipeline (ADR-0004);
- the modular monolith layout (ADR-0005);
- a deployed database with data.

A second app would duplicate all of that and need a cross-app integration for F34.

## Decision

### One app, two areas

CrossPeak is one app: one modular monolith API, one jobs image, one web app and one iOS app. Meal Math’s modules become the **Nutrition** area. The training contexts are new modules next to them in the ADR-0005 layout. Their exact boundaries come from design stage 4. ADR-0001 to ADR-0005 stay in force, with `MealMath` read as `CrossPeak`.

### Rename everything

Everything is renamed: repo, solution, projects, namespaces, container image, Azure resources, Entra registrations, GitHub variables, `platform` and `agentic-development` references, and the Jira label. No `MealMath` name stays behind.

- **In place**: the GitHub repo (GitHub redirects the old URL), code, docs and the Jira label.
- **SQL database renamed in place, data kept**: `sqldb-meal-math` → `sqldb-crosspeak` with `az sql db rename`. `platform` Terraform adopts the new name with `removed` + `import` blocks through CI. Database users are recreated for the new managed identities.
- **Recreated**: everything Azure can’t rename and that holds no app data:
  - the resource group and state container (new bootstrap `apps` key `crosspeak`);
  - container apps and jobs;
  - managed identities;
  - storage and Key Vault (secrets re-entered);
  - the Static Web App;
  - Entra registrations (new client IDs).
- **Removed last**: old resources are destroyed only after the new deployment is verified, and only with the owner's approval.

The cutover order and the full item list are in [`reference/crosspeak-design-notes.md`](../reference/crosspeak-design-notes.md#rename-to-crosspeak). Each step is a Jira task.

## Alternatives Considered

### Alternative 1: Two apps, CrossPeak and Meal Math

Each app would stay small and focused. Against that:

- hosting, identity, tenancy and the Garmin integration would all be duplicated;
- F34 would need a cross-app API and a shared athlete identity;
- the portfolio cost budget would pay for a second API and database.

### Alternative 2: Merge, but keep the `MealMath` names internally

This avoids the rename cost. But it leaves two names for one product in code, Azure and Jira, and every new reader would trip over them. The owner chose a full rename.

### Alternative 3: Rename by recreating the database

It's simpler in Terraform, but it loses the Meal Math data, or needs an export and import. The owner chose to keep the data.

## Consequences

### Positive

- F34 and the shared Garmin connection are in-process calls, not an integration.
- One deployment, one database, one set of platform grants.
- Existing Meal Math work (catalog, tenancy, CI) carries over.

### Negative

- The rename touches three repos (`meal-math`, `platform`, `agentic-development`), needs one bootstrap apply by the owner, and recreates most Azure resources.
- New Entra client IDs mean that web and iOS sign-in config changes, and existing sessions end.
- The training contexts must respect the ADR-0005 boundaries from the start, or the larger monolith tangles.

### Risks

- The free-tier database offer may not survive `az sql db rename`. Check it before the rename; if it doesn't survive, fall back to a new free database plus a data copy.
- Until cutover, two resource groups exist side by side, which doubles the idle cost for a short time.
- Destroying the old resources is irreversible. It needs explicit owner approval at that step.
