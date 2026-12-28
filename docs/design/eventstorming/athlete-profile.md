# CrossPeak: Design-level EventStorming: Athlete profile

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 1; pivotal event `EV-03`), design spec F16, F17, QA6
**Jira**: PA-531 (epic PA-527)

Board: [`athlete-profile.storm`](athlete-profile.storm), rendered to [`athlete-profile.svg`](athlete-profile.svg).

This supporting process keeps the athlete's thresholds, zones and weight, and decides which source wins. It starts with the health-data consent, because nothing here may be stored without it.

## Flow

1. The athlete gives the health-data consent (`CMD-110`).
2. Garmin values are applied on import (`POL-51`). While a lab value is valid, they are only suggested (`POL-52`).
3. The athlete enters values (`CMD-111`), records a lab test (`CMD-112`) or logs a drift test (`CMD-118`), and accepts or reverts changes.
4. Every profile change recalculates the zones (`POL-55`), and an AeT or LTHR change checks the AeT/LT gap (`POL-56`).
5. Weight comes from Garmin (`POL-58`) or is entered by hand (`CMD-123`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-110` | Give health-data consent | Athlete | `AGG-HealthConsent` | QA6. Stores the date and the version of the text. Withdrawn only by deleting the tenant. | `EV-03` Health-data consent given |
| `CMD-111` | Enter profile value | Athlete | `AGG-AthleteProfile` | F17, QA6. Consent was given. Any value, including climbing grades, start date, hang tests, usual weekly running minutes, height, birth date and sex. | `EV-09` Athlete profile updated |
| `CMD-112` | Record lab test | Athlete | `AGG-AthleteProfile` | F17. Test date, and at least one of VO2max, max HR, LTHR, AeT and threshold pace. | `EV-159` Lab test recorded, `EV-09` Athlete profile updated |
| `CMD-113` | Apply Garmin profile value | `POL-51`, `POL-54` | `AGG-AthleteProfile` | F17. Newer than the current value, and no valid lab value. | `EV-158` Garmin profile value applied, `EV-09` Athlete profile updated |
| `CMD-114` | Suggest profile value | `POL-52` | `AGG-AthleteProfile` | F17. A valid lab value exists and Garmin's differs. A newer suggestion replaces the older one. | `EV-11` Profile value suggested |
| `CMD-115` | Accept suggested value | Athlete | `AGG-AthleteProfile` | F17. From Garmin or from a drift test. | `EV-09` Athlete profile updated |
| `CMD-116` | Revert profile change | Athlete | `AGG-AthleteProfile` | F17. Automatic changes only. The same Garmin value isn't applied again. | `EV-09` Athlete profile updated |
| `CMD-117` | Expire lab value | `POL-53` | `AGG-AthleteProfile` | F17. 12 months after the test date *(default)*. | `EV-160` Lab value expired |
| `CMD-118` | Log AeT drift test | Athlete | `AGG-AthleteProfile` | F17. A steady effort of 40 to 60 min, with the average HR of both halves. | `EV-12` AeT drift test logged, `EV-13` AeT change proposed |
| `CMD-119` | Check AeT/LT gap | `POL-56` | `AGG-AthleteProfile` | F17. Passed when AeT ≥ 90% of LTHR *(default)*. | `EV-14` AeT/LT gap test passed, `EV-195` AeT/LT gap test failed |
| `CMD-120` | Recalculate zones | `POL-55` | `AGG-ZoneSet` | F17. Applies from tomorrow. Past sessions keep their zones. | `EV-10` Zones recalculated |
| `CMD-121` | Send retest reminder | `POL-57` | `AGG-AthleteProfile` | F17. Once per threshold test. | `EV-77` Retest reminder sent |
| `CMD-122` | Import weight | `POL-58` | `AGG-BodyWeight` | F16, F32. With body fat % when Garmin has one. Wins over a manual entry for the same date. | `EV-145` Weight imported |
| `CMD-123` | Enter weight by hand | Athlete | `AGG-BodyWeight` | F16, QA6. Consent was given. Body fat % is optional. Refused when Garmin has a value for that date. | `EV-146` Weight entered by hand |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-HealthConsent` | One per tenant: date and version | Without it, no health data is imported or entered anywhere in the app (QA6). |
| `AGG-AthleteProfile` | One per athlete: each value with its source, date and history; suggestions; lab and drift tests; gap test result | One current value per field. A valid lab value is replaced only by the athlete or a newer lab test. Resting HR < AeT < LTHR < max HR. |
| `AGG-ZoneSet` | HR zones and paces, effective-dated | One set per start date. A past day keeps the set that was in force on that day. |
| `AGG-BodyWeight` | One per local date: weight, body fat % if known, and source | One value per date. Garmin wins over manual. Body fat % is between 0 and 100 and is shown as an estimate. |

## Which value wins (F17)

| Current value | New value | Result |
|---|---|---|
| Garmin or manual | Garmin, newer | Applied automatically, can be reverted |
| Lab, still valid | Garmin | Suggested. The lab value stays |
| Lab, still valid | Drift test, AeT ± 3 bpm | Suggested. The lab value stays until the athlete accepts (owner, 2026-12-28) |
| Garmin or manual AeT | Drift test, AeT ± 3 bpm | Proposed (`EV-13`). Applied when the athlete accepts |
| Lab, expired | Garmin | The latest Garmin value is applied |
| Lab, expired | None from Garmin | The lab value stays, marked as expired |
| Any | Manual or a newer lab test | Applied |

A drift test always restarts the 5-month retest reminder. A lab test does so only when it measured AeT, LTHR or threshold pace.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-51` | When Garmin has a newer value and no lab value is valid, apply it | `EV-07` Garmin history backfilled, `EV-181` Garmin import finished | `CMD-113` Apply Garmin profile value |
| `POL-52` | When Garmin differs from a valid lab value, suggest it | `EV-07` Garmin history backfilled, `EV-181` Garmin import finished | `CMD-114` Suggest profile value |
| `POL-53` | When a lab value reaches its end date, expire it | `EV-185` Local day started | `CMD-117` Expire lab value |
| `POL-54` | When a lab value expires, apply Garmin's latest value | `EV-160` Lab value expired | `CMD-113` Apply Garmin profile value |
| `POL-55` | When a threshold or pace changes, recalculate the zones | `EV-09` Athlete profile updated | `CMD-120` Recalculate zones |
| `POL-56` | When AeT or LTHR changes, check the gap | `EV-09` Athlete profile updated | `CMD-119` Check AeT/LT gap |
| `POL-57` | When 5 months have passed since the last threshold test, remind | `EV-185` Local day started | `CMD-121` Send retest reminder |
| `POL-58` | When an import is due, import the weight | `EV-180` Garmin import due | `CMD-122` Import weight |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-29` | Profile: values with source, date and validity, suggestions and recent changes | `EV-09`, `EV-11`, `EV-13`, `EV-14`, `EV-158`, `EV-159`, `EV-160`, `EV-195` | Athlete, before `CMD-115` Accept suggested value |
| `RM-30` | Zones: the set in force on a date | `EV-10` | Athlete, after `CMD-111` Enter profile value |
| `RM-31` | Weight chart: weight and body fat %, next to kcal adherence, 30 or 90 days | `EV-141`, `EV-145`, `EV-146`, `EV-147` | Athlete, before `CMD-123` Enter weight by hand |

## External systems

| System | Called by | For |
|---|---|---|
| Garmin Personal API | `CMD-122` Import weight | Weight, and body fat % if there is one. A Garmin scale measures it, the watch doesn't. |

Profile values arrive with the import run in [session-to-load](session-to-load.md), and `CMD-113` only uses what is already there. Which profile values Garmin provides is `HS-05` (PA-541). The athlete enters the rest.

## Hotspots

None. The owner decided on 2026-12-28 how a drift test relates to a valid lab AeT (table above).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-195` | AeT/LT gap test failed | `POL-56` | F17, F19 |

After `EV-195`, the planner adds no new weighted carries.

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-110` | Give health-data consent | QA6, `EV-03` |
| `CMD-111` | Enter profile value | F17, QA6, `EV-09` |
| `CMD-112` | Record lab test | F17, `EV-159`, `EV-09` |
| `CMD-113` | Apply Garmin profile value | F17, `EV-158`, `EV-09` |
| `CMD-114` | Suggest profile value | F17, `EV-11` |
| `CMD-115` | Accept suggested value | F17, `EV-09` |
| `CMD-116` | Revert profile change | F17, `EV-09` |
| `CMD-117` | Expire lab value | F17, `EV-160` |
| `CMD-118` | Log AeT drift test | F17, `EV-12`, `EV-13` |
| `CMD-119` | Check AeT/LT gap | F17, `EV-14`, `EV-195` |
| `CMD-120` | Recalculate zones | F17, `EV-10` |
| `CMD-121` | Send retest reminder | F17, `EV-77` |
| `CMD-122` | Import weight | F16, F32, `EV-145` |
| `CMD-123` | Enter weight by hand | F16, QA6, `EV-146` |
| `POL-51` | When Garmin has a newer value and no lab value is valid, apply it | `EV-07`, `EV-181` → `CMD-113` |
| `POL-52` | When Garmin differs from a valid lab value, suggest it | `EV-07`, `EV-181` → `CMD-114` |
| `POL-53` | When a lab value reaches its end date, expire it | `EV-185` → `CMD-117` |
| `POL-54` | When a lab value expires, apply Garmin's latest value | `EV-160` → `CMD-113` |
| `POL-55` | When a threshold or pace changes, recalculate the zones | `EV-09` → `CMD-120` |
| `POL-56` | When AeT or LTHR changes, check the gap | `EV-09` → `CMD-119` |
| `POL-57` | When 5 months have passed since the last threshold test, remind | `EV-185` → `CMD-121` |
| `POL-58` | When an import is due, import the weight | `EV-180` → `CMD-122` |
| `RM-29` | Profile | `EV-09`, `EV-11`, `EV-13`, `EV-14`, `EV-158`, `EV-159`, `EV-160`, `EV-195` |
| `RM-30` | Zones | `EV-10` |
| `RM-31` | Weight chart | `EV-141`, `EV-145`, `EV-146`, `EV-147` |
| `AGG-HealthConsent` | Health consent | `CMD-110` |
| `AGG-AthleteProfile` | Athlete profile | `CMD-111`, `CMD-112`, `CMD-113`, `CMD-114`, `CMD-115`, `CMD-116`, `CMD-117`, `CMD-118`, `CMD-119`, `CMD-121` |
| `AGG-ZoneSet` | Zone set | `CMD-120` |
| `AGG-BodyWeight` | Body weight | `CMD-122`, `CMD-123` |
| `EV-195` | AeT/LT gap test failed | F17, F19 |
