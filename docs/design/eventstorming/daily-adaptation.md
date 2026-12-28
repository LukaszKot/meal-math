# CrossPeak: Design-level EventStorming: Daily adaptation

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 4; pivotal event `EV-45`), design spec F21, F23, F24, F35, F39
**Jira**: PA-531 (epic PA-527)

Board: [`daily-adaptation.storm`](daily-adaptation.storm), rendered to [`daily-adaptation.svg`](daily-adaptation.svg).

This process answers one question: is the planned session still right? It compares the session with the athlete's readiness, the forecast and the avalanche bulletin. Readiness and avalanche changes apply themselves, except that locked and fixed sessions only get advice on readiness. Weather, smog and heat only propose, and poor sleep only advises.

## Flow

1. After the overnight import (`EV-44`), `POL-06` compares the 7-day HRV with its baseline: `CMD-22` → `EV-45`. If the HRV is outside the band, `POL-07` lowers today's `Hard` and `Moderate` sessions one level (`CMD-25`). Locked, hand-edited and fixed sessions stay as they are, with advice (`CMD-27`).
2. The athlete can override readiness for the day (`CMD-24`). `POL-10` then puts the original session back.
3. The same import brings last night's sleep. `POL-08` compares it with the sleep goal (`CMD-23`). After poor sleep, `POL-09` advises going easier on today's `Hard` and `Moderate` sessions. The plan doesn't change.
4. Every 3 hours, `POL-11` gets the forecasts (`CMD-28`). If one breaks a session's condition rules, `POL-12` creates a swap proposal (`CMD-29`). The athlete accepts it, or it expires when the session starts.
5. For winter sessions, `POL-14` fetches the bulletins and `POL-15` checks them. The check fails closed: a missing or old bulletin on the session day rules the session out. It is cancelled, and `POL-16` plans a safe session on the same day (`CMD-34`).
6. Garmin Coach runs can't be changed on the watch, so CrossPeak only gives advice on them (`CMD-27`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-21` | Change condition rules | Athlete | `AGG-ConditionRules` | F23. The avalanche rules marked *(fixed)* can't be changed. The danger limit can. | `EV-20` Condition rules changed |
| `CMD-22` | Assess readiness | `POL-06` | `AGG-DailyReadiness` | F24. Needs 21 days of HRV and today's value. Skipped while an itinerary is active and for 7 days after it. | `EV-45` Readiness assessed |
| `CMD-23` | Assess sleep | `POL-08` | `AGG-DailyReadiness` | F24, `HS-34`. Needs last night's sleep duration from Garmin. Skipped while an itinerary is active and for 7 days after it. Doesn't need the 21 days of HRV. | `EV-167` Sleep assessed, `EV-168` Poor sleep found |
| `CMD-24` | Override readiness | Athlete | `AGG-DailyReadiness` | F24. Today only, with a reason. | `EV-47` Readiness overridden |
| `CMD-25` | Downgrade session | `POL-07` | `AGG-TrainingPlan` | F24. Today's `Hard` and `Moderate` sessions that haven't started, one level, once per day. Not locked, hand-edited or fixed ones (`HS-31`). Same sport, no longer duration. Never adds intensity *(fixed)*. | `EV-46` Session downgraded |
| `CMD-26` | Restore downgraded session | `POL-10` | `AGG-TrainingPlan` | F24. Only today's sessions that readiness downgraded, before they start. | `EV-165` Downgraded session restored |
| `CMD-27` | Advise on session | `POL-07`, `POL-12`, `POL-09` | `AGG-TrainingPlan` | F21, F24, `HS-31`, `HS-34`. Coach runs; for readiness also fixed, locked and hand-edited sessions; after poor sleep every `Hard` or `Moderate` session today that hasn't started, once per day. The session itself doesn't change. | `EV-166` Session advice given |
| `CMD-28` | Refresh conditions | `POL-11` | `AGG-AreaForecast` | F23, QA3. Covers the next 72 h for every area that has a planned outdoor session. A failed call keeps the old forecast with its age. | `EV-49` Conditions refreshed |
| `CMD-29` | Propose swap | `POL-12` | `AGG-TrainingPlan` | F23. The forecast is at most 3 h old. One open proposal per session: a new one replaces it. The alternative must satisfy every [hard] rule. At WBGT 23–28 °C it is the same session with HR targets instead of pace. | `EV-50` Swap proposed |
| `CMD-30` | Accept swap | Athlete | `AGG-TrainingPlan` | F35. The proposal is open, and its alternative still satisfies every [hard] rule. The original is kept with the session. | `EV-51` Swap accepted |
| `CMD-31` | Expire swap proposal | `POL-13` | `AGG-TrainingPlan` | F35. At the session's start, or earlier when a new forecast no longer breaks a rule. | `EV-52` Swap proposal expired |
| `CMD-32` | Receive avalanche bulletin | `POL-14` | `AGG-AvalancheBulletin` | F23. Upserted by region and issue time. An unreadable bulletin counts as missing. | `EV-53` Avalanche bulletin received |
| `CMD-33` | Check avalanche danger | `POL-15` | `AGG-TrainingPlan` | F23. Sessions with an EAWS region only. Applies to locked and hand-edited sessions too. A ruled-out session is `Cancelled` with its reason. | `EV-54` Session awaiting bulletin, `EV-55` Session ruled out for avalanche, `EV-170` Danger found within the limit |
| `CMD-34` | Replace ruled-out session | `POL-16` | `AGG-TrainingPlan` | F20, F23, `HS-30`. On the same day, with no avalanche exposure, inside the same availability window and satisfying every [hard] rule. If nothing fits, the day stays empty. | `EV-169` Replacement session planned |
| `CMD-35` | Reinstate session | Athlete | `AGG-TrainingPlan` | F23, `HS-26`. The latest bulletin covers the session date, is at most 24 h old on the session day, and is within the limit. The session hasn't started, and its replacement isn't completed. The replacement is removed. | `EV-171` Session reinstated |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-ConditionRules` | Per activity type: season window, air quality, temperature, wind chill, rain and storms, daylight, avalanche limit | Every activity type has a full set of rules; a missing value falls back to the default. There is one avalanche limit for all sessions (`HS-14`). |
| `AGG-DailyReadiness` | One per local date: 7-day lnRMSSD, baseline mean and SD, verdict, sleep verdict, override with its reason | The verdict is `InBand`, `OutOfBand` or `NotGated`, and it is made once per import. Sleep never changes the verdict or the plan: it has its own verdict, `Enough`, `Poor` or `Unknown`. Body Battery is only shown. An override ends with the day. |
| `AGG-AreaForecast` | Per area: hourly weather, WBGT and air quality for 72 h, with the fetch time | A forecast older than 3 h is never used for a proposal. Where GIOŚ is worse than the European AQI, GIOŚ counts. |
| `AGG-AvalancheBulletin` | Region, issue time, valid period, danger per elevation band and aspect | Never changed after it is received. A newer issue replaces an older one. An unknown danger is never read as low. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

A swap proposal inside `AGG-TrainingPlan`:

```mermaid
stateDiagram-v2
  [*] --> Open: CMD-29 Propose swap / EV-50
  Open --> Accepted: CMD-30 Accept swap / EV-51
  Open --> Expired: CMD-31 Expire swap proposal / EV-52
  Open --> Replaced: CMD-29 Propose swap / EV-50
  Accepted --> [*]
  Expired --> [*]
  Replaced --> [*]
```

The avalanche flags of a winter session. With `NotPlanned-Avalanche` the session is `Cancelled`, otherwise it stays `Planned`.

```mermaid
stateDiagram-v2
  [*] --> AwaitingBulletin: winter session planned / EV-54
  AwaitingBulletin --> NoFlag: bulletin within the limit / EV-170
  AwaitingBulletin --> NotPlannedAvalanche: over the limit, or none on the session day / EV-55
  NoFlag --> NotPlannedAvalanche: newer bulletin over the limit, or too old / EV-55
  NotPlannedAvalanche --> NoFlag: CMD-35 Reinstate session / EV-171
```

## Sleep (F24, `HS-34`)

| Shown | From |
|---|---|
| Duration and Garmin's sleep score per night, with 7-day averages | Garmin |
| Deep, light, REM and awake time per night | Garmin. Marked as an estimate, because a wrist sensor measures stages less exactly than duration |
| Time asleep and awake, and how much both vary (SD over 7 nights) | Garmin |
| Shortfall against the sleep goal over the last 7 nights | Calculated. Nights without data are left out and counted as missing |

- The **sleep goal** is a setting in hours a night, 8 h *(default)*.
- Sleep is **poor** when last night was at least 2 h below the goal, or the 7-day average is at least 1 h below it *(default)*. The average needs at least 4 nights with data.
- Sleep score, stages and regularity are shown, but they never cause advice.
- Sleep comes only from Garmin. A night without data is shown as missing, and its verdict is `Unknown`.
- Last night's sleep is also on *Today* and in the morning brief, but not in the push text (QA6).

## Avalanche check (F23)

| Situation | Result |
|---|---|
| Before the session day, no bulletin covers the session date | `AwaitingBulletin`, shown as "avalanche danger unknown" (`EV-54`) |
| A bulletin covers the date, danger within the limit for the region, elevation and aspects | No flag. The app says "within your limit" with the issue time, and never "safe" *(fixed)* |
| A bulletin covers the date, danger over the limit | Ruled out (`EV-55`) and replaced [hard] *(fixed)* |
| On the session day, no bulletin covers it, or it is older than 24 h | Ruled out (`EV-55`) and replaced [hard] *(fixed)* |
| Ruled out, then a newer bulletin is within the limit | Stays ruled out. The athlete is told and can reinstate it (`CMD-35`) |

If aspects or elevation bands have different danger levels, the highest one that the session touches counts.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-06` | When overnight data arrives, assess readiness | `EV-44` Overnight data imported | `CMD-22` Assess readiness |
| `POL-07` | When HRV is outside the band, downgrade today, or advise on a session it can't change | `EV-45` Readiness assessed | `CMD-25` Downgrade session, `CMD-27` Advise on session |
| `POL-08` | When overnight data arrives, assess last night's sleep | `EV-44` Overnight data imported | `CMD-23` Assess sleep |
| `POL-09` | When sleep was poor, advise going easier today | `EV-168` Poor sleep found | `CMD-27` Advise on session |
| `POL-10` | When readiness is overridden, restore today's session | `EV-47` Readiness overridden | `CMD-26` Restore downgraded session |
| `POL-11` | When a refresh is due, get the forecasts | `EV-172` Conditions refresh due | `CMD-28` Refresh conditions |
| `POL-12` | When a forecast breaks a rule, propose a swap, or advise on a Coach run | `EV-49` Conditions refreshed | `CMD-29` Propose swap, `CMD-27` Advise on session |
| `POL-13` | When the session starts or the forecast improves, close the proposal | `EV-173` Session start reached, `EV-49` Conditions refreshed | `CMD-31` Expire swap proposal |
| `POL-14` | When a bulletin check is due, fetch the bulletins | `EV-174` Bulletin check due | `CMD-32` Receive avalanche bulletin |
| `POL-15` | When a bulletin, a winter session, a new limit or the session morning arrives, check the danger | `EV-20` Condition rules changed, `EV-53` Avalanche bulletin received, `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-51` Swap accepted, `EV-75` Plan re-planned, `EV-175` Session-day avalanche check due | `CMD-33` Check avalanche danger |
| `POL-16` | When a session is ruled out for avalanche, replace it | `EV-55` Session ruled out for avalanche | `CMD-34` Replace ruled-out session |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-06` | HRV baseline: mean and SD of daily lnRMSSD over 42 days, and the 7-day mean | `EV-07`, `EV-44`, `EV-104`, `EV-105` | `POL-06` |
| `RM-07` | Sleep history: duration, score, stages, sleep times, regularity and shortfall against the goal | `EV-02`, `EV-07`, `EV-44`, `EV-167` | `POL-08`, Athlete before `CMD-24` Override readiness |
| `RM-08` | Today: session, readiness verdict, last night's sleep, conditions and open proposal | `EV-44`, `EV-45`, `EV-46`, `EV-49`, `EV-50`, `EV-54`, `EV-55`, `EV-75`, `EV-166`, `EV-169`, `EV-167`, `EV-168` | Athlete, before `CMD-24` Override readiness |
| `RM-09` | Outdoor sessions: the next 72 h, by area (session location, travel destination or home) | `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-98`, `EV-99`, `EV-169` | `POL-11`, `POL-12` |
| `RM-10` | Alternatives: indoor option, other day or other area, checked against the hard rules | `EV-15`, `EV-16`, `EV-20`, `EV-49`, `EV-75` | `POL-12`, `POL-16` |
| `RM-11` | Winter sessions: region, elevation band, aspects and latest bulletin | `EV-25`, `EV-36`, `EV-53`, `EV-75` | `POL-15`, Athlete before `CMD-35` Reinstate session |

## External systems

| System | Called by | For |
|---|---|---|
| Open-Meteo and GIOŚ | `CMD-28` Refresh conditions | Weather, heat and air quality. If a call fails, the last forecast stays with its age, and no proposal is made from data older than 3 h. |
| Avalanche bulletins | `CMD-32` Receive avalanche bulletin | One adapter per source. If a source fails, the danger is unknown and the check fails closed. Region IDs wait for `HS-07` (PA-543). |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-26` | A newer bulletin is back within the limit. Does a ruled-out session return? | Only when the athlete reinstates it (2026-12-28). Affects F23. |
| `HS-30` | Does a session the athlete is told not to do turn `Missed`? | No, it is cancelled and replaced (2026-12-28). Affects F21, F23, F26, F35. |
| `HS-31` | Does readiness downgrade locked and fixed sessions? | No, they only get advice (2026-12-28). Affects F24, F35. |
| `HS-34` | Sleep is imported, but nothing used it. What is it for? | Shown with a history view and a sleep goal. Poor sleep gives advice but never changes the plan. Garmin only, no entry by hand (2026-12-28). Affects F24, F40. |

These small points weren't in the spec, and the model fills them as follows:

- The replacement comes at once, on the same day. Reinstating the original removes it.
- The limits for poor sleep and the 8 h goal are our own starting values. Like the HRV check, sleep advice pauses at altitude.
- The switch from pace to HR targets in the heat is a proposal, like every other weather change (F35).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-165` | Downgraded session restored | `POL-10` | F24 |
| `EV-166` | Session advice given | `POL-07`, `POL-12`, `POL-09` | F21, F23, F24 |
| `EV-167` | Sleep assessed | `POL-08` | F24 |
| `EV-168` | Poor sleep found | `POL-08` | F24 |
| `EV-169` | Replacement session planned | `POL-16` | F20, F23 |
| `EV-170` | Danger found within the limit | `POL-15` | F23 |
| `EV-171` | Session reinstated | Athlete | F23 |
| `EV-172` | Conditions refresh due | Clock: every 3 hours | F23, QA3 |
| `EV-173` | Session start reached | Clock: the planned start | F35 |
| `EV-174` | Bulletin check due | Clock: around each service's publication times | F23 |
| `EV-175` | Session-day avalanche check due | Clock: the morning of a winter session | F23 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-21` | Change condition rules | F23, `EV-20` |
| `CMD-22` | Assess readiness | F24, `EV-45` |
| `CMD-23` | Assess sleep | F24, `EV-167`, `EV-168` |
| `CMD-24` | Override readiness | F24, `EV-47` |
| `CMD-25` | Downgrade session | F24, `EV-46` |
| `CMD-26` | Restore downgraded session | F24, `EV-165` |
| `CMD-27` | Advise on session | F21, F24, `EV-166` |
| `CMD-28` | Refresh conditions | F23, QA3, `EV-49` |
| `CMD-29` | Propose swap | F23, `EV-50` |
| `CMD-30` | Accept swap | F35, `EV-51` |
| `CMD-31` | Expire swap proposal | F35, `EV-52` |
| `CMD-32` | Receive avalanche bulletin | F23, `EV-53` |
| `CMD-33` | Check avalanche danger | F23, `EV-54`, `EV-55`, `EV-170` |
| `CMD-34` | Replace ruled-out session | F20, F23, `EV-169` |
| `CMD-35` | Reinstate session | F23, `EV-171` |
| `POL-06` | When overnight data arrives, assess readiness | `EV-44` → `CMD-22` |
| `POL-07` | When HRV is outside the band, downgrade today, or advise on a session it can't change | `EV-45` → `CMD-25`, `CMD-27` |
| `POL-08` | When overnight data arrives, assess last night's sleep | `EV-44` → `CMD-23` |
| `POL-09` | When sleep was poor, advise going easier today | `EV-168` → `CMD-27` |
| `POL-10` | When readiness is overridden, restore today's session | `EV-47` → `CMD-26` |
| `POL-11` | When a refresh is due, get the forecasts | `EV-172` → `CMD-28` |
| `POL-12` | When a forecast breaks a rule, propose a swap, or advise on a Coach run | `EV-49` → `CMD-29`, `CMD-27` |
| `POL-13` | When the session starts or the forecast improves, close the proposal | `EV-173`, `EV-49` → `CMD-31` |
| `POL-14` | When a bulletin check is due, fetch the bulletins | `EV-174` → `CMD-32` |
| `POL-15` | When a bulletin, a winter session, a new limit or the session morning arrives, check the danger | `EV-20`, `EV-53`, `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-175` → `CMD-33` |
| `POL-16` | When a session is ruled out for avalanche, replace it | `EV-55` → `CMD-34` |
| `RM-06` | HRV baseline | `EV-07`, `EV-44`, `EV-104`, `EV-105` |
| `RM-07` | Sleep history | `EV-02`, `EV-07`, `EV-44`, `EV-167` |
| `RM-08` | Today | `EV-44`, `EV-45`, `EV-46`, `EV-49`, `EV-50`, `EV-54`, `EV-55`, `EV-75`, `EV-166`, `EV-169`, `EV-167`, `EV-168` |
| `RM-09` | Outdoor sessions | `EV-25`, `EV-36`, `EV-51`, `EV-75`, `EV-98`, `EV-99`, `EV-169` |
| `RM-10` | Alternatives | `EV-15`, `EV-16`, `EV-20`, `EV-49`, `EV-75` |
| `RM-11` | Winter sessions | `EV-25`, `EV-36`, `EV-53`, `EV-75` |
| `AGG-ConditionRules` | Condition rules | `CMD-21` |
| `AGG-DailyReadiness` | Daily readiness | `CMD-22`, `CMD-23`, `CMD-24` |
| `AGG-AreaForecast` | Area forecast | `CMD-28` |
| `AGG-AvalancheBulletin` | Avalanche bulletin | `CMD-32` |
| `EV-165` | Downgraded session restored | F24 |
| `EV-166` | Session advice given | F21, F23, F24 |
| `EV-167` | Sleep assessed | F24 |
| `EV-168` | Poor sleep found | F24 |
| `EV-169` | Replacement session planned | F20, F23 |
| `EV-170` | Danger found within the limit | F23 |
| `EV-171` | Session reinstated | F23 |
| `EV-172` | Conditions refresh due | F23, QA3 |
| `EV-173` | Session start reached | F35 |
| `EV-174` | Bulletin check due | F23 |
| `EV-175` | Session-day avalanche check due | F23 |
| `HS-26` | A newer bulletin is back within the limit. Does a ruled-out session return? (resolved) | F23 |
| `HS-30` | Does a session the athlete is told not to do turn `Missed`? (resolved) | F21, F23, F26, F35 |
| `HS-31` | Does readiness downgrade locked and fixed sessions? (resolved) | F24, F35 |
| `HS-34` | Sleep is imported, but nothing used it. What is it for? (resolved) | F24, F40 |
