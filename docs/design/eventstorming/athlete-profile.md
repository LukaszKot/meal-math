# CrossPeak: Design-level EventStorming: Athlete profile

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 1; pivotal event `EV-03`), design spec F16, F17, QA6
**Jira**: PA-531 (epic PA-527)

Board: [`athlete-profile.storm`](athlete-profile.storm), rendered to [`athlete-profile.svg`](athlete-profile.svg).

This supporting process keeps the athlete's thresholds, zones and weight, and decides which source wins. It starts with the health-data consent, because nothing here may be stored without it.

## Flow

1. The athlete gives the health-data consent (`CMD-104`).
2. Garmin values are applied on import (`POL-48`). While a lab value is valid, they are only suggested (`POL-49`).
3. The athlete enters values (`CMD-105`), records a lab test (`CMD-106`) or logs a drift test (`CMD-112`), and accepts or reverts changes.
4. Every profile change recalculates the zones (`POL-52`), and an AeT or LTHR change checks the AeT/LT gap (`POL-53`).
5. Weight comes from Garmin (`POL-55`) or is entered by hand (`CMD-117`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-104` | Give health-data consent | Athlete | `AGG-HealthConsent` | QA6. Stores the date and the version of the text. Withdrawn only by deleting the tenant. | `EV-03` Health-data consent given |
| `CMD-105` | Enter profile value | Athlete | `AGG-AthleteProfile` | F17, QA6. Consent was given. Any value, including climbing grades, start date, hang tests and usual weekly running minutes. | `EV-09` Athlete profile updated |
| `CMD-106` | Record lab test | Athlete | `AGG-AthleteProfile` | F17. Test date, and at least one of VO2max, max HR, LTHR, AeT and threshold pace. | `EV-159` Lab test recorded, `EV-09` Athlete profile updated |
| `CMD-107` | Apply Garmin profile value | `POL-48`, `POL-51` | `AGG-AthleteProfile` | F17. Newer than the current value, and no valid lab value. | `EV-158` Garmin profile value applied, `EV-09` Athlete profile updated |
| `CMD-108` | Suggest profile value | `POL-49` | `AGG-AthleteProfile` | F17. A valid lab value exists and Garmin's differs. A newer suggestion replaces the older one. | `EV-11` Profile value suggested |
| `CMD-109` | Accept suggested value | Athlete | `AGG-AthleteProfile` | F17. From Garmin or from a drift test. | `EV-09` Athlete profile updated |
| `CMD-110` | Revert profile change | Athlete | `AGG-AthleteProfile` | F17. Automatic changes only. The same Garmin value isn't applied again. | `EV-09` Athlete profile updated |
| `CMD-111` | Expire lab value | `POL-50` | `AGG-AthleteProfile` | F17. 12 months after the test date *(default)*. | `EV-160` Lab value expired |
| `CMD-112` | Log AeT drift test | Athlete | `AGG-AthleteProfile` | F17. A steady effort of 40 to 60 min, with the average HR of both halves. | `EV-12` AeT drift test logged, `EV-13` AeT change proposed |
| `CMD-113` | Check AeT/LT gap | `POL-53` | `AGG-AthleteProfile` | F17. Passed when AeT ≥ 90% of LTHR *(default)*. | `EV-14` AeT/LT gap test passed, `EV-190` AeT/LT gap test failed |
| `CMD-114` | Recalculate zones | `POL-52` | `AGG-ZoneSet` | F17. Applies from tomorrow. Past sessions keep their zones. | `EV-10` Zones recalculated |
| `CMD-115` | Send retest reminder | `POL-54` | `AGG-AthleteProfile` | F17. Once per threshold test. | `EV-77` Retest reminder sent |
| `CMD-116` | Import weight | `POL-55` | `AGG-BodyWeight` | F16, F32. Wins over a manual entry for the same date. | `EV-145` Weight imported |
| `CMD-117` | Enter weight by hand | Athlete | `AGG-BodyWeight` | F16, QA6. Consent was given. Refused when Garmin has a value for that date. | `EV-146` Weight entered by hand |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-HealthConsent` | One per tenant: date and version | Without it, no health data is imported or entered anywhere in the app (QA6). |
| `AGG-AthleteProfile` | One per athlete: each value with its source, date and history; suggestions; lab and drift tests; gap test result | One current value per field. A valid lab value is replaced only by the athlete or a newer lab test. Resting HR < AeT < LTHR < max HR. |
| `AGG-ZoneSet` | HR zones and paces, effective-dated | One set per start date. A past day keeps the set that was in force on that day. |
| `AGG-BodyWeight` | One per local date: value and source | One value per date. Garmin wins over manual. |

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
| `POL-48` | When Garmin has a newer value and no lab value is valid, apply it | `EV-07` Garmin history backfilled, `EV-181` Garmin import run ended | `CMD-107` Apply Garmin profile value |
| `POL-49` | When Garmin differs from a valid lab value, suggest it | `EV-07` Garmin history backfilled, `EV-181` Garmin import run ended | `CMD-108` Suggest profile value |
| `POL-50` | When a lab value reaches its end date, expire it | `EV-185` Local day started | `CMD-111` Expire lab value |
| `POL-51` | When a lab value expires, apply Garmin's latest value | `EV-160` Lab value expired | `CMD-107` Apply Garmin profile value |
| `POL-52` | When a threshold or pace changes, recalculate the zones | `EV-09` Athlete profile updated | `CMD-114` Recalculate zones |
| `POL-53` | When AeT or LTHR changes, check the gap | `EV-09` Athlete profile updated | `CMD-113` Check AeT/LT gap |
| `POL-54` | When 5 months have passed since the last threshold test, remind | `EV-185` Local day started | `CMD-115` Send retest reminder |
| `POL-55` | When an import is due, import the weight | `EV-180` Garmin import due | `CMD-116` Import weight |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-27` | Profile: values with source, date and validity, suggestions and recent changes | `EV-09`, `EV-11`, `EV-13`, `EV-14`, `EV-158`, `EV-159`, `EV-160`, `EV-190` | Athlete, before `CMD-109` Accept suggested value |
| `RM-28` | Zones: the set in force on a date | `EV-10` | Athlete, after `CMD-105` Enter profile value |
| `RM-29` | Weight chart: next to kcal adherence, 30 or 90 days | `EV-141`, `EV-145`, `EV-146`, `EV-147` | Athlete, before `CMD-117` Enter weight by hand |

## External systems

| System | Called by | For |
|---|---|---|
| Garmin Personal API | `CMD-116` Import weight | Weight. |

Profile values arrive with the import run in [session-to-load](session-to-load.md), and `CMD-107` only uses what is already there. Which profile values Garmin provides is `HS-05` (PA-541). The athlete enters the rest.

## Hotspots

None. The owner decided on 2026-12-28 how a drift test relates to a valid lab AeT (table above).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-190` | AeT/LT gap test failed | `POL-53` | F17, F19 |

After `EV-190`, the planner adds no new weighted carries.

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-104` | Give health-data consent | QA6, `EV-03` |
| `CMD-105` | Enter profile value | F17, QA6, `EV-09` |
| `CMD-106` | Record lab test | F17, `EV-159`, `EV-09` |
| `CMD-107` | Apply Garmin profile value | F17, `EV-158`, `EV-09` |
| `CMD-108` | Suggest profile value | F17, `EV-11` |
| `CMD-109` | Accept suggested value | F17, `EV-09` |
| `CMD-110` | Revert profile change | F17, `EV-09` |
| `CMD-111` | Expire lab value | F17, `EV-160` |
| `CMD-112` | Log AeT drift test | F17, `EV-12`, `EV-13` |
| `CMD-113` | Check AeT/LT gap | F17, `EV-14`, `EV-190` |
| `CMD-114` | Recalculate zones | F17, `EV-10` |
| `CMD-115` | Send retest reminder | F17, `EV-77` |
| `CMD-116` | Import weight | F16, F32, `EV-145` |
| `CMD-117` | Enter weight by hand | F16, QA6, `EV-146` |
| `POL-48` | When Garmin has a newer value and no lab value is valid, apply it | `EV-07`, `EV-181` → `CMD-107` |
| `POL-49` | When Garmin differs from a valid lab value, suggest it | `EV-07`, `EV-181` → `CMD-108` |
| `POL-50` | When a lab value reaches its end date, expire it | `EV-185` → `CMD-111` |
| `POL-51` | When a lab value expires, apply Garmin's latest value | `EV-160` → `CMD-107` |
| `POL-52` | When a threshold or pace changes, recalculate the zones | `EV-09` → `CMD-114` |
| `POL-53` | When AeT or LTHR changes, check the gap | `EV-09` → `CMD-113` |
| `POL-54` | When 5 months have passed since the last threshold test, remind | `EV-185` → `CMD-115` |
| `POL-55` | When an import is due, import the weight | `EV-180` → `CMD-116` |
| `RM-27` | Profile | `EV-09`, `EV-11`, `EV-13`, `EV-14`, `EV-158`, `EV-159`, `EV-160`, `EV-190` |
| `RM-28` | Zones | `EV-10` |
| `RM-29` | Weight chart | `EV-141`, `EV-145`, `EV-146`, `EV-147` |
| `AGG-HealthConsent` | Health consent | `CMD-104` |
| `AGG-AthleteProfile` | Athlete profile | `CMD-105`, `CMD-106`, `CMD-107`, `CMD-108`, `CMD-109`, `CMD-110`, `CMD-111`, `CMD-112`, `CMD-113`, `CMD-115` |
| `AGG-ZoneSet` | Zone set | `CMD-114` |
| `AGG-BodyWeight` | Body weight | `CMD-116`, `CMD-117` |
| `EV-190` | AeT/LT gap test failed | F17, F19 |
