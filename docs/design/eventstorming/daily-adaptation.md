# CrossPeak: Design-level EventStorming: Daily adaptation

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 4; pivotal event `EV-45`), design spec F21, F23, F24, F35, F39
**Jira**: PA-531 (epic PA-527)

Board: [`daily-adaptation.storm`](daily-adaptation.storm), rendered to [`daily-adaptation.svg`](daily-adaptation.svg).

This process answers one question: is the planned session still right? It compares the session with the athlete's readiness, the forecast and the avalanche bulletin. Readiness and avalanche changes apply themselves, except that locked and fixed sessions only get advice on readiness. Weather, smog and heat only propose.

## Flow

1. After the overnight import (`EV-44`), `POL-06` compares the 7-day HRV with its baseline: `CMD-22` → `EV-45`. If the HRV is outside the band, `POL-07` lowers today's `Hard` and `Moderate` sessions one level (`CMD-24`). Locked, hand-edited and fixed sessions stay as they are, with advice (`CMD-26`).
2. The athlete can override readiness for the day (`CMD-23`). `POL-08` then puts the original session back.
3. Every 3 hours, `POL-09` gets the forecasts (`CMD-27`). If one breaks a session's condition rules, `POL-10` creates a swap proposal (`CMD-28`). The athlete accepts it, or it expires when the session starts.
4. For winter sessions, `POL-12` fetches the bulletins and `POL-13` checks them. The check fails closed: a missing or old bulletin on the session day rules the session out. It is cancelled, and `POL-14` plans a safe session on the same day (`CMD-33`).
5. Garmin Coach runs can't be changed on the watch, so CrossPeak only gives advice on them (`CMD-26`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-21` | Change condition rules | Athlete | `AGG-ConditionRules` | F23. The avalanche rules marked *(fixed)* can't be changed. The danger limit can. | `EV-20` Condition rules changed |
| `CMD-22` | Assess readiness | `POL-06` | `AGG-DailyReadiness` | F24. Needs 21 days of HRV and today's value. Skipped while an itinerary is active and for 7 days after it. | `EV-45` Readiness assessed |
| `CMD-23` | Override readiness | Athlete | `AGG-DailyReadiness` | F24. Today only, with a reason. | `EV-47` Readiness overridden |
| `CMD-24` | Downgrade session | `POL-07` | `AGG-TrainingPlan` | F24. Today's `Hard` and `Moderate` sessions that haven't started, one level, once per day. Not locked, hand-edited or fixed ones (`HS-31`). Same sport, no longer duration. Never adds intensity *(fixed)*. | `EV-46` Session downgraded |
| `CMD-25` | Restore downgraded session | `POL-08` | `AGG-TrainingPlan` | F24. Only today's sessions that readiness downgraded, before they start. | `EV-165` Downgraded session restored |
| `CMD-26` | Advise on session | `POL-07`, `POL-10` | `AGG-TrainingPlan` | F21, F24, `HS-31`. Coach runs, and for readiness also fixed, locked and hand-edited sessions. The session itself doesn't change. | `EV-166` Session advice given |
| `CMD-27` | Refresh conditions | `POL-09` | `AGG-AreaForecast` | F23, QA3. Covers the next 72 h for every area that has a planned outdoor session. A failed call keeps the old forecast with its age. | `EV-49` Conditions refreshed |
| `CMD-28` | Propose swap | `POL-10` | `AGG-TrainingPlan` | F23. The forecast is at most 3 h old. One open proposal per session: a new one replaces it. The alternative must satisfy every [hard] rule. At WBGT 23–28 °C it is the same session with HR targets instead of pace. | `EV-50` Swap proposed |
| `CMD-29` | Accept swap | Athlete | `AGG-TrainingPlan` | F35. The proposal is open, and its alternative still satisfies every [hard] rule. The original is kept with the session. | `EV-51` Swap accepted |
| `CMD-30` | Expire swap proposal | `POL-11` | `AGG-TrainingPlan` | F35. At the session's start, or earlier when a new forecast no longer breaks a rule. | `EV-52` Swap proposal expired |
| `CMD-31` | Receive avalanche bulletin | `POL-12` | `AGG-AvalancheBulletin` | F23. Upserted by region and issue time. An unreadable bulletin counts as missing. | `EV-53` Avalanche bulletin received |
| `CMD-32` | Check avalanche danger | `POL-13` | `AGG-TrainingPlan` | F23. Sessions with an EAWS region only. Applies to locked and hand-edited sessions too. A ruled-out session is `Cancelled` with its reason. | `EV-54` Session awaiting bulletin, `EV-55` Session ruled out for avalanche, `EV-168` Danger found within the limit |
| `CMD-33` | Replace ruled-out session | `POL-14` | `AGG-TrainingPlan` | F20, F23, `HS-30`. On the same day, with no avalanche exposure, inside the same availability window and satisfying every [hard] rule. If nothing fits, the day stays empty. | `EV-167` Replacement session planned |
| `CMD-34` | Reinstate session | Athlete | `AGG-TrainingPlan` | F23, `HS-26`. The latest bulletin covers the session date, is at most 24 h old on the session day, and is within the limit. The session hasn't started, and its replacement isn't completed. The replacement is removed. | `EV-169` Session reinstated |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-ConditionRules` | Per activity type: season window, air quality, temperature, wind chill, rain and storms, daylight, avalanche limit | Every activity type has a full set of rules; a missing value falls back to the default. There is one avalanche limit for all sessions (`HS-14`). |
| `AGG-DailyReadiness` | One per local date: 7-day lnRMSSD, baseline mean and SD, verdict, override with its reason | The verdict is `InBand`, `OutOfBand` or `NotGated`, and it is made once per import. Sleep and Body Battery are shown but never change the verdict. An override ends with the day. |
| `AGG-AreaForecast` | Per area: hourly weather, WBGT and air quality for 72 h, with the fetch time | A forecast older than 3 h is never used for a proposal. Where GIOŚ is worse than the European AQI, GIOŚ counts. |
| `AGG-AvalancheBulletin` | Region, issue time, valid period, danger per elevation band and aspect | Never changed after it is received. A newer issue replaces an older one. An unknown danger is never read as low. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

A swap proposal inside `AGG-TrainingPlan`:

```mermaid
stateDiagram-v2
  [*] --> Open: CMD-28 Propose swap / EV-50
  Open --> Accepted: CMD-29 Accept swap / EV-51
  Open --> Expired: CMD-30 Expire swap proposal / EV-52
  Open --> Replaced: CMD-28 Propose swap / EV-50
  Accepted --> [*]
  Expired --> [*]
  Replaced --> [*]
```

The avalanche flags of a winter session. With `NotPlanned-Avalanche` the session is `Cancelled`, otherwise it stays `Planned`.

```mermaid
stateDiagram-v2
  [*] --> AwaitingBulletin: winter session planned / EV-54
  AwaitingBulletin --> NoFlag: bulletin within the limit / EV-168
  AwaitingBulletin --> NotPlannedAvalanche: over the limit, or none on the session day / EV-55
  NoFlag --> NotPlannedAvalanche: newer bulletin over the limit, or too old / EV-55
  NotPlannedAvalanche --> NoFlag: CMD-34 Reinstate session / EV-169
```

## Avalanche check (F23)

| Situation | Result |
|---|---|
| Before the session day, no bulletin covers the session date | `AwaitingBulletin`, shown as "avalanche danger unknown" (`EV-54`) |
| A bulletin covers the date, danger within the limit for the region, elevation and aspects | No flag. The app says "within your limit" with the issue time, and never "safe" *(fixed)* |
| A bulletin covers the date, danger over the limit | Ruled out (`EV-55`) and replaced [hard] *(fixed)* |
| On the session day, no bulletin covers it, or it is older than 24 h | Ruled out (`EV-55`) and replaced [hard] *(fixed)* |
| Ruled out, then a newer bulletin is within the limit | Stays ruled out. The athlete is told and can reinstate it (`CMD-34`) |

If aspects or elevation bands have different danger levels, the highest one that the session touches counts.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-06` | When overnight data arrives, assess readiness | `EV-44` Overnight data imported | `CMD-22` Assess readiness |
| `POL-07` | When HRV is outside the band, downgrade today, or advise on a session it can't change | `EV-45` Readiness assessed | `CMD-24` Downgrade session, `CMD-26` Advise on session |
| `POL-08` | When readiness is overridden, restore today's session | `EV-47` Readiness overridden | `CMD-25` Restore downgraded session |
| `POL-09` | When a refresh is due, get the forecasts | `EV-170` Conditions refresh due | `CMD-27` Refresh conditions |
| `POL-10` | When a forecast breaks a rule, propose a swap, or advise on a Coach run | `EV-49` Conditions refreshed | `CMD-28` Propose swap, `CMD-26` Advise on session |
| `POL-11` | When the session starts or the forecast improves, close the proposal | `EV-171` Session start reached, `EV-49` Conditions refreshed | `CMD-30` Expire swap proposal |
| `POL-12` | When a bulletin check is due, fetch the bulletins | `EV-172` Bulletin check due | `CMD-31` Receive avalanche bulletin |
| `POL-13` | When a bulletin, a winter session, a new limit or the session morning arrives, check the danger | `EV-20` Condition rules changed, `EV-53` Avalanche bulletin received, `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-51` Swap accepted, `EV-75` Plan re-planned, `EV-173` Session-day avalanche check due | `CMD-32` Check avalanche danger |
| `POL-14` | When a session is ruled out for avalanche, replace it | `EV-55` Session ruled out for avalanche | `CMD-33` Replace ruled-out session |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-06` | HRV baseline: mean and SD of daily lnRMSSD over 42 days, and the 7-day mean | `EV-07`, `EV-44`, `EV-104`, `EV-105` | `POL-06` |
| `RM-07` | Today: session, readiness verdict, conditions and open proposal | `EV-45`, `EV-46`, `EV-49`, `EV-50`, `EV-54`, `EV-55`, `EV-75`, `EV-166`, `EV-167` | Athlete, before `CMD-23` Override readiness |
| `RM-08` | Outdoor sessions: the next 72 h, by area (session location, travel destination or home) | `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-98`, `EV-99`, `EV-167` | `POL-09`, `POL-10` |
| `RM-09` | Alternatives: indoor option, other day or other area, checked against the hard rules | `EV-15`, `EV-16`, `EV-20`, `EV-49`, `EV-75` | `POL-10`, `POL-14` |
| `RM-10` | Winter sessions: region, elevation band, aspects and latest bulletin | `EV-25`, `EV-36`, `EV-53`, `EV-75` | `POL-13`, Athlete before `CMD-34` Reinstate session |

## External systems

| System | Called by | For |
|---|---|---|
| Open-Meteo and GIOŚ | `CMD-27` Refresh conditions | Weather, heat and air quality. If a call fails, the last forecast stays with its age, and no proposal is made from data older than 3 h. |
| Avalanche bulletins | `CMD-31` Receive avalanche bulletin | One adapter per source. If a source fails, the danger is unknown and the check fails closed. Region IDs wait for `HS-07` (PA-543). |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-26` | A newer bulletin is back within the limit. Does a ruled-out session return? | Only when the athlete reinstates it (2026-12-28). Affects F23. |
| `HS-30` | Does a session the athlete is told not to do turn `Missed`? | No, it is cancelled and replaced (2026-12-28). Affects F21, F23, F26, F35. |
| `HS-31` | Does readiness downgrade locked and fixed sessions? | No, they only get advice (2026-12-28). Affects F24, F35. |

These small points weren't in the spec, and the model fills them as follows:

- The replacement comes at once, on the same day. Reinstating the original removes it.
- The switch from pace to HR targets in the heat is a proposal, like every other weather change (F35).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-165` | Downgraded session restored | `POL-08` | F24 |
| `EV-166` | Session advice given | `POL-07`, `POL-10` | F21, F23, F24 |
| `EV-167` | Replacement session planned | `POL-14` | F20, F23 |
| `EV-168` | Danger found within the limit | `POL-13` | F23 |
| `EV-169` | Session reinstated | Athlete | F23 |
| `EV-170` | Conditions refresh due | Clock: every 3 hours | F23, QA3 |
| `EV-171` | Session start reached | Clock: the planned start | F35 |
| `EV-172` | Bulletin check due | Clock: around each service's publication times | F23 |
| `EV-173` | Session-day avalanche check due | Clock: the morning of a winter session | F23 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-21` | Change condition rules | F23, `EV-20` |
| `CMD-22` | Assess readiness | F24, `EV-45` |
| `CMD-23` | Override readiness | F24, `EV-47` |
| `CMD-24` | Downgrade session | F24, `EV-46` |
| `CMD-25` | Restore downgraded session | F24, `EV-165` |
| `CMD-26` | Advise on session | F21, F24, `EV-166` |
| `CMD-27` | Refresh conditions | F23, QA3, `EV-49` |
| `CMD-28` | Propose swap | F23, `EV-50` |
| `CMD-29` | Accept swap | F35, `EV-51` |
| `CMD-30` | Expire swap proposal | F35, `EV-52` |
| `CMD-31` | Receive avalanche bulletin | F23, `EV-53` |
| `CMD-32` | Check avalanche danger | F23, `EV-54`, `EV-55`, `EV-168` |
| `CMD-33` | Replace ruled-out session | F20, F23, `EV-167` |
| `CMD-34` | Reinstate session | F23, `EV-169` |
| `POL-06` | When overnight data arrives, assess readiness | `EV-44` → `CMD-22` |
| `POL-07` | When HRV is outside the band, downgrade today, or advise on a session it can't change | `EV-45` → `CMD-24`, `CMD-26` |
| `POL-08` | When readiness is overridden, restore today's session | `EV-47` → `CMD-25` |
| `POL-09` | When a refresh is due, get the forecasts | `EV-170` → `CMD-27` |
| `POL-10` | When a forecast breaks a rule, propose a swap, or advise on a Coach run | `EV-49` → `CMD-28`, `CMD-26` |
| `POL-11` | When the session starts or the forecast improves, close the proposal | `EV-171`, `EV-49` → `CMD-30` |
| `POL-12` | When a bulletin check is due, fetch the bulletins | `EV-172` → `CMD-31` |
| `POL-13` | When a bulletin, a winter session, a new limit or the session morning arrives, check the danger | `EV-20`, `EV-53`, `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-173` → `CMD-32` |
| `POL-14` | When a session is ruled out for avalanche, replace it | `EV-55` → `CMD-33` |
| `RM-06` | HRV baseline | `EV-07`, `EV-44`, `EV-104`, `EV-105` |
| `RM-07` | Today | `EV-45`, `EV-46`, `EV-49`, `EV-50`, `EV-54`, `EV-55`, `EV-75`, `EV-166`, `EV-167` |
| `RM-08` | Outdoor sessions | `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-98`, `EV-99`, `EV-167` |
| `RM-09` | Alternatives | `EV-15`, `EV-16`, `EV-20`, `EV-49`, `EV-75` |
| `RM-10` | Winter sessions | `EV-25`, `EV-36`, `EV-53`, `EV-75` |
| `AGG-ConditionRules` | Condition rules | `CMD-21` |
| `AGG-DailyReadiness` | Daily readiness | `CMD-22`, `CMD-23` |
| `AGG-AreaForecast` | Area forecast | `CMD-27` |
| `AGG-AvalancheBulletin` | Avalanche bulletin | `CMD-31` |
| `EV-165` | Downgraded session restored | F24 |
| `EV-166` | Session advice given | F21, F23, F24 |
| `EV-167` | Replacement session planned | F20, F23 |
| `EV-168` | Danger found within the limit | F23 |
| `EV-169` | Session reinstated | F23 |
| `EV-170` | Conditions refresh due | F23, QA3 |
| `EV-171` | Session start reached | F35 |
| `EV-172` | Bulletin check due | F23 |
| `EV-173` | Session-day avalanche check due | F23 |
| `HS-26` | A newer bulletin is back within the limit. Does a ruled-out session return? (resolved) | F23 |
| `HS-30` | Does a session the athlete is told not to do turn `Missed`? (resolved) | F21, F23, F26, F35 |
| `HS-31` | Does readiness downgrade locked and fixed sessions? (resolved) | F24, F35 |
