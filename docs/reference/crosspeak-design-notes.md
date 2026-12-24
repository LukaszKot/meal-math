# CrossPeak: notes for stages 2–5

**Date**: 2026-12-24
**Status**: working hypotheses, not decisions
**Input to**: design pipeline stages 2–5 ([`../design-spec.md`](../design-spec.md))

These are working hypotheses gathered while writing the spec. They feed EventStorming (stages 2–3), bounded contexts (stage 4) and solution planning (stage 5). The stage 1 gate does not approve them.

## Domain model hypotheses

Tenancy works as in the Meal Math spec: `TenantId` on every aggregate, EF Core global query filters, and `TenantMembership` from day one.

| Candidate context | Owns | Analysis-pattern hypotheses |
| --- | --- | --- |
| Athlete | Profile, zones, thresholds, test results | Temporal Property (effective-dated zones), Measurement |
| Planning | Goals, phases, planned sessions, budget, fixed appointments, rules trace | Plan, Proposed vs Implemented action, Suspension, Protocol |
| Activity & Load | Completed sessions, load, fatigue map, readiness | Observation, Quantity, Account/Entry (load ledger) |
| Health | Injuries, illness, return protocols, stage gates | Protocol, Range, Suspension |
| Conditions | Weather, AQI, avalanche bulletins, daylight per area | Observation, Range |
| Integrations | Garmin import, intervals.icu push, FIT export | Anti-corruption layer |
| Nutrition | All Meal Math aggregates | as in the Meal Math spec |

```
AthleteProfile   TenantId, MaxHr, RestHr, Lthr, AetHr, ThresholdPace, Vdot,
                 ClimbGrades, ZoneSet (effective-dated)
Goal             Id, Type, Priority(A|B|C), Date|Range, Targets, CourseGpx?,
                 ExpeditionDetails?(MaxAltitudeM, PackKg, ApproachDays)
TrainingPlan     Id, GoalId, Phases[], Mesocycles[], Version, Source(CrossPeak|GarminCoach)
  PlannedSession Date, Slot?, Sport, Kind(Easy|Long|Quality|Strength|Climb|ME|Mobility),
                 Structure (steps), TargetLoad, Priority, Reason, Status
WeeklyBudget     Week, MaxSessions, MaxHours?
FixedAppointment Id, Sport, Recurrence, Time, Duration, Location
ActivityType     Id, Sport, ConditionRules, IndoorAlternatives[]
CompletedSession Id, Date, Sport, Duration, Rpe, Load, HrLoad?, Vert, Distance,
                 GarminActivityId?, PlannedSessionId?, FitBlobRef?
DailyReadiness   Date, HrvLnRmssd7d, Baseline, RestHr, Sleep, BodyBattery, Subjective, Verdict
Injury           Id, Region, Type, Severity, DiagnosedByClinician, StartedOn,
                 ProtocolId, CurrentStage, StageHistory[], PainLog[], ClearedOn?
ReturnProtocol   Id, InjuryType, AffectedSports[], Substitutes[], Stages[]
StrengthWorkout  Id, Date, Exercises[] (sets, reps, load, rir), EquipmentProfile
ClimbSession     Id, Date, Style, Routes[] (grade, sent, attempts), Hangboard?
MobilityTest     Id, Date, AreaScores
ConditionSnapshot AreaId, ValidFor, Weather, Aqi, AvalancheBulletin?, Daylight
RaceStrategy     GoalId, Segments[], FuelPlan, HeatAdj
GarminConnection TenantId, CredentialRef, LastSyncAt, Status (shared with Nutrition)
BridgeConnection TenantId, Provider(IntervalsIcu), CredentialRef, AthleteId, Status
```

- The rules engine is pure domain code: `PlanGenerator.Generate(...) → plan + trace` and `PlanAdjuster.Adjust(...) → changes + trace`, with no I/O.
- Plans are versioned. An adjustment creates a new version with a reason, and past sessions are never rewritten.
- `Load` is one value object (RPE-minutes plus an optional HR load). The fatigue map is derived from completed sessions and is never stored as the source of truth.
- Garmin Coach sessions are planned sessions with `Source = GarminCoach`, and they are treated as fixed.

## Architecture hypotheses

The hosting pattern is the same as in meal-math ADR-0001:

- one .NET API container app (min 0) and one Container Apps Job image in the shared environment (`platform` ADR-0004);
- a free-tier database on the shared SQL server (ADR-0005);
- sign-in through the shared Entra External ID tenant (ADR-0002);
- onboarding through the platform bootstrap (ADR-0007);
- a React SPA on Static Web Apps Free, and a SwiftUI iOS app.

The diagram is in the spec, under "Proposed architecture".

| Component | Responsibility |
| --- | --- |
| API (modular monolith) | One module per context, with boundaries enforced by NetArchTest. REST `/api/v1`, OpenAPI, JWT bearer. |
| Jobs | Garmin import (every 2–3 h by day, plus a morning run), conditions refresh (every 3 h; avalanche at 17:00 and 08:00 local), plan adjustment, intervals.icu push, notifications. |
| Rules engine | A pure domain library, with versioned rule parameters per tenant. |
| Web | Plan calendar, load charts, injury flow, race strategy editor. |
| iOS | Today view, check-in (RPE, pain), logging, push, offline cache. HealthKit only as a fallback for workouts recorded outside Garmin. |
| Storage | Azure SQL; FIT files in Blob Storage; Key Vault for the Garmin key, the intervals.icu key, and the APNs and VAPID keys. |

| Source | Use | Terms |
| --- | --- | --- |
| Garmin Connect Personal API | Activities + FIT, sleep, HRV, Body Battery, stress, VO2max, weight | Free, own data only, key valid 30 d–1 y, JWT valid 24 h, read-only. No training status, readiness or load endpoints. |
| intervals.icu API | Push planned workouts; Garmin calendar sync (next ~7 days) | The free tier covers the API and Garmin upload; Supporter (~$4/month) isn't needed. AI-use terms not checked. |
| Open-Meteo forecast + air quality | Weather, European AQI, PM2.5/PM10, 4-day AQ forecast | Free for non-commercial use, CC BY 4.0, 10k calls/day |
| GIOŚ API | Polish station measurements (current AQ) | Free, no key, ≤ 2 downloads/hour |
| Avalanche, Slovakia (SLP + HZS) | Tatras and other Slovak ranges, 8 regions | Native CAAML v6 JSON, `static.laviny.sk` |
| Avalanche, Poland (GOPR, TOPR) | GOPR: 3 regions (probably Karkonosze, Beskidy, Bieszczady); TOPR: Polish Tatras | GOPR JSON `lawiny.gopr.pl/api/bulletins`; TOPR HTML only, or the EAWS feed `PL-12` |
| Avalanche, Alps | Euregio, other Austrian Länder, SLF, Bavaria, Italy, Slovenia, France | Mostly CAAML v6; France through its own API with a key. One adapter per format. |
| Sunrise/sunset | Computed locally | — |

**Workouts on the watch.** The Personal API is read-only, so the default route goes through intervals.icu:

- the Integrations module POSTs each structured session to intervals.icu `/api/v1/athlete/{id}/events`;
- intervals.icu pushes the next ~7 days to Garmin Connect.

The fallback is a `.fit` workout file generated with the Garmin FIT C# SDK; a sideloaded Connect IQ app could come later. Unofficial password-based Garmin libraries are rejected (MFA, terms).

**Garmin Coach.** Its plan lives in Garmin’s calendar, which the Personal API doesn’t expose, so the athlete enters its pattern once. Completed Coach runs are matched on import. When CrossPeak’s own running planner takes over, the Coach plan is ended, so the two plans don’t collide on the watch.

**Privacy.** If LLM explanations are ever enabled, they receive only derived data and the rule trace, never raw Garmin exports (HS-02).

## Rename to CrossPeak

Azure can’t rename resource groups or most resources, and the app’s Terraform state lives in a container named after the app. So:

- Azure resources without app data are recreated under new names;
- the database is renamed in place;
- code, repo and Jira are renamed in place.

This is captured in [ADR-0006](../adr/0006-merge-into-crosspeak-and-rename.md) and Jira tasks, not in the spec.

| Item | From | To | How |
| --- | --- | --- | --- |
| GitHub repo | `LukaszKot/meal-math` | `LukaszKot/crosspeak` | Rename in place; GitHub redirects the old URL. The local clone moves to `~/Projects/crosspeak`. |
| Solution, projects, namespaces | `MealMath.slnx`, `MealMath.*` | `CrossPeak.slnx`, `CrossPeak.*` | A code PR, including `ConnectionStrings__MealMath`, Dockerfile, CI workflows, `CLAUDE.md`, the web package name and docs. |
| Container image | `ghcr.io/lukaszkot/meal-math-api` | `ghcr.io/lukaszkot/crosspeak-api` | A new package; the old one is deleted after cutover. |
| Resource group, state container, CI identity | bootstrap `apps` key `meal-math` | `crosspeak` | A new bootstrap entry, which the owner applies locally (the plan must only add). OIDC federated credentials point at the renamed repo. |
| Container apps, jobs, managed identities, storage, Key Vault, Static Web App | `meal-math-*`, `kv-meal-math-*`, `stmealmath*`, `stapp-meal-math` | `crosspeak-*` equivalents | Recreated by the app’s Terraform through CI. They hold no app data; Key Vault secrets are re-entered. |
| SQL database | `sqldb-meal-math` | `sqldb-crosspeak` | **Renamed in place, data kept** (`az sql db rename`). It lives on the shared server in `platform`. Terraform adopts the new name with `removed` + `import` blocks through CI, and database users are recreated for the new managed identities. First check that the free-tier offer survives the rename. |
| Entra registrations | `meal-math-api`, `-web`, `-ios` | `crosspeak-*` | Recreated (new client IDs); web and iOS config updated. |
| `platform` references | `MEAL_MATH_*` variables, `app_grants.tf`, `sql_meal_math.tf`, SQL users script, workflow, `workspace.dsl` | `CROSSPEAK_*` | A `platform` PR, applied by CI. |
| `agentic-development` | `meal-math` in the plan, design pipeline and policy files | `crosspeak` | A PR. |
| Jira | label `meal-math` | label `crosspeak` | Relabel all tickets; history is kept. |
| ADRs | meal-math ADR-0001–0005 | numbers unchanged | ADR-0006 covers the merge and rename. |

Cutover order:

1. code PR;
2. repo rename;
3. bootstrap entry;
4. `platform` grants and database rename;
5. app infra into the new resource group;
6. deploy and verify sign-in;
7. remove old resources (destroy, with owner approval);
8. Jira relabel.

Also needed: an intervals.icu account connected to the owner’s Garmin, with “Upload planned workouts” turned on.
