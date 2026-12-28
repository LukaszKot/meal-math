# CrossPeak: Design-level EventStorming: Session to load

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 1 and 5; pivotal event `EV-60`), design spec F25, F32, F35, QA3, QA4, QA6; ADR-0007
**Jira**: PA-531 (epic PA-527)

Board: [`session-to-load.storm`](session-to-load.storm), rendered to [`session-to-load.svg`](session-to-load.svg).

This process turns what the watch recorded into completed sessions, load and fatigue. It starts with the Garmin connection and ends with an updated fatigue map.

*Session* means planned or completed training. *Activity* means what was recorded, by Garmin or by hand.

## Flow

1. The athlete connects Garmin (`CMD-35`). `POL-15` imports the last 90 days.
2. Every 3 hours, and at 07:00, `POL-16` imports overnight data and activities.
3. `POL-19` matches each new activity to a planned session (`CMD-43`). A match completes the session (`POL-20`). Without a match, the activity is recorded as unplanned.
4. The athlete adds the RPE, and the pain while an injury is open (`CMD-47`). `POL-22` calculates the load, and `POL-23` updates the fatigue map.
5. Without a Garmin activity, the athlete logs the session by hand (`CMD-41`). From there it follows the same path.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-35` | Connect Garmin | Athlete | `AGG-GarminConnection` | F16, F32, QA6. Health-data consent was given. The key works in a test call. Also used to replace a rejected key: the connection then stays `Failed` until an import run succeeds. | `EV-06` Garmin connected |
| `CMD-36` | Disconnect Garmin | Athlete | `AGG-GarminConnection` | F32. The stored key is deleted. Imported data stays. | `EV-149` Garmin disconnected |
| `CMD-37` | Backfill Garmin history | `POL-15` | `AGG-GarminConnection` | F32. 90 days *(default)*, once per tenant. A backfilled activity is never matched and asks for no RPE. | `EV-07` Garmin history backfilled |
| `CMD-38` | Import overnight data | `POL-16` | `AGG-OvernightData` | F24, F32. Belongs to the date the sleep ended. Upserted by date. | `EV-44` Overnight data imported |
| `CMD-39` | Import activities | `POL-16` | `AGG-Activity` | F32. Pulls a 7-day overlap and upserts by Garmin ID. An activity missing from a later pull is marked removed. | `EV-57` Activity imported, `EV-65` Activity removed |
| `CMD-40` | Close import run | `POL-17` | `AGG-GarminConnection` | F32, QA4. A rejected key fails at once. Other errors fail at the second run in a row. A successful run resets the count. | `EV-148` Garmin sync failed, `EV-174` Garmin sync restored |
| `CMD-41` | Log activity by hand | Athlete, or `POL-55` | `AGG-Activity` | F32, `HS-27`. Sport, start, duration, RPE and pain. Can name the planned session it completes. If that session already has an activity, no second one is made. | `EV-175` Activity logged by hand |
| `CMD-42` | Merge manual activity | `POL-18`, `POL-56` | `AGG-Activity` | F28, F32, `HS-27`. Same date, compatible sport and overlapping time, or attached by the athlete. Garmin's measurements win; the RPE and match stay. | `EV-176` Manual activity merged |
| `CMD-43` | Match activity | `POL-19` | `AGG-Activity` | F32. Same local date, compatible sport (table below), closest planned start. One activity per session. | `EV-58` Activity matched, `EV-59` Unplanned activity recorded |
| `CMD-44` | Change match by hand | Athlete | `AGG-Activity` | F32. Re-match to any session on the same date, or un-match. The table doesn't limit the athlete. | `EV-64` Match changed by hand |
| `CMD-45` | Complete session | `POL-20` | `AGG-TrainingPlan` | F35. From `Planned`, `Missed` or `Skipped`. | `EV-60` Session completed |
| `CMD-46` | Undo session completion | `POL-21` | `AGG-TrainingPlan` | F32, F35. The session goes back to `Planned`, or to `Missed` when its match deadline has passed. | `EV-177` Session completion undone |
| `CMD-47` | Record session RPE | Athlete | `AGG-Activity` | F25, F26, QA6. CR-10, 0 to 10. While an injury is open, also the highest pain during the session per injured region. Can be corrected. | `EV-61` Session RPE recorded |
| `CMD-48` | Record session load | `POL-22` | `AGG-Activity` | F25. RPE × minutes, plus the HR load when Garmin has one. Without RPE, the HR load only, flagged "no RPE". | `EV-62` Session load recorded |
| `CMD-49` | Update fatigue map | `POL-23` | `AGG-FatigueMap` | F25. Recalculated from the activities, never edited. | `EV-63` Fatigue map updated |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-GarminConnection` | Status, reference to the stored key, last run, failed runs in a row | One per tenant. No connection without consent. The key itself is never stored in the aggregate or logged. |
| `AGG-OvernightData` | One per local date: HRV, resting HR, sleep, Body Battery, stress | One record per date. Past dates are never re-dated by travel. |
| `AGG-Activity` | Source (Garmin or manual), Garmin ID, sport, start, duration, distance, ascent, descent, HR, FIT file, match, RPE, pain, load | One activity per Garmin ID. At most one matched session, and at most one activity per session. A removed activity has no match and no load. |
| `AGG-FatigueMap` | One per athlete: a score from 0 to 100 per region (legs, posterior chain, fingers and forearms, upper body) | Scores decay with a 48 h half-life *(default)* and count as fatigued at ≥ 60 *(default)*. The same activities always give the same map. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

`AGG-GarminConnection`:

```mermaid
stateDiagram-v2
  [*] --> Connected: CMD-35 Connect Garmin / EV-06
  Connected --> Failed: CMD-40 Close import run / EV-148
  Failed --> Failed: CMD-35 Connect Garmin with a new key / EV-06
  Failed --> Connected: CMD-40 Close import run / EV-174
  Connected --> Disconnected: CMD-36 Disconnect Garmin / EV-149
  Failed --> Disconnected: CMD-36 Disconnect Garmin / EV-149
  Disconnected --> Connected: CMD-35 Connect Garmin / EV-06
```

While the connection is `Failed`, no session turns `Missed` (`HS-27`). A new key starts an import at once. Only when that run succeeds is the connection restored, so `POL-04` catches up after the overlap was imported.

## Sport compatibility table (F32)

Used by `CMD-43`. The planned sport is the session's current one, so a swapped or substituted session matches its new sport.

| Planned session | Accepted activity |
|---|---|
| Road, trail or sky run, including Coach runs and walk/run ladders | Any run: road, trail, track, treadmill, indoor |
| Deep-water running | Pool or open-water activity |
| Cycling | Any ride: road, gravel, mountain, indoor |
| Elliptical | Elliptical |
| Hike, mountaineering or weighted carry outdoors | Hiking, mountaineering |
| Weighted carry indoors | Stair climber, incline treadmill walk, strength training |
| Ski touring | Backcountry skiing or ski touring |
| Strength, including coach sessions | Strength training |
| Climbing (bouldering, top-rope, lead) | Bouldering, indoor climbing, outdoor climbing |
| Hangboard | Strength training, indoor climbing |

- A run and a hike never match each other automatically. The athlete can still match them by hand.
- Mobility isn't matched: it is logged in the app (F29).
- The table names sports, not API values. Garmin's exact activity types are mapped to it after spike PA-541 (`HS-05`).
- Everything in the table is *(default)*.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-15` | When Garmin is connected, backfill 90 days | `EV-06` Garmin connected | `CMD-37` Backfill Garmin history |
| `POL-16` | When an import is due or the key is new, import from Garmin | `EV-178` Garmin import due, `EV-06` Garmin connected | `CMD-38` Import overnight data, `CMD-39` Import activities |
| `POL-17` | When an import run ends, record its result | `EV-179` Garmin import run ended | `CMD-40` Close import run |
| `POL-18` | When an activity is imported, merge the manual one it duplicates | `EV-57` Activity imported | `CMD-42` Merge manual activity |
| `POL-19` | When an activity is new and has no match, match it | `EV-57` Activity imported, `EV-175` Activity logged by hand | `CMD-43` Match activity |
| `POL-20` | When an activity is matched, complete the session | `EV-58` Activity matched, `EV-64` Match changed by hand | `CMD-45` Complete session |
| `POL-21` | When a match is gone, undo the completion | `EV-64` Match changed by hand, `EV-65` Activity removed | `CMD-46` Undo session completion |
| `POL-22` | When an activity or its RPE changes, record the load | `EV-59` Unplanned activity recorded, `EV-60` Session completed, `EV-61` Session RPE recorded, `EV-176` Manual activity merged | `CMD-48` Record session load |
| `POL-23` | When load changes, update the fatigue map | `EV-62` Session load recorded, `EV-65` Activity removed | `CMD-49` Update fatigue map |

On a first connection, the backfill runs before the import. `POL-18` runs before `POL-19`. A merged activity keeps the match of the manual entry.

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-11` | Open sessions: the day's sport, planned start and state | `EV-25`, `EV-36`, `EV-51`, `EV-60`, `EV-74`, `EV-75` | `POL-19`, Athlete before `CMD-44` Change match by hand |
| `RM-12` | RPE queue: activities waiting for an RPE | `EV-57`, `EV-61` | Athlete, before `CMD-47` Record session RPE |
| `RM-13` | Load and fatigue: weekly load and change, monotony, strain, load per sport, easy/hard split, region scores | `EV-62`, `EV-63` | Athlete, after `CMD-47` Record session RPE |
| `RM-14` | Connection status: last run and what is missing | `EV-06`, `EV-148`, `EV-149`, `EV-174` | Athlete, before `CMD-35` Connect Garmin |

`RM-13` shows no acute:chronic ratio as an injury signal (F25).

## External systems

| System | Called by | For |
|---|---|---|
| Garmin Personal API | `CMD-35` Connect Garmin, `CMD-38` Import overnight data, `CMD-39` Import activities | Read-only import, including profile values. If a call fails, the run is retried at the next slot. What the API exposes is `HS-05` (PA-541). |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-27` | Without a Garmin activity, does a completed session turn into a missed one? | The athlete can log it by hand. While the connection is `Failed`, nothing turns `Missed` (2026-12-28). Affects F32, F35. |

The fatigue coefficients per sport and region (F25) have no evidence base in the research. Their starting values are set at stage 5 (PA-533).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-174` | Garmin sync restored | `POL-17` | F32, QA4 |
| `EV-175` | Activity logged by hand | Athlete | F32 |
| `EV-176` | Manual activity merged | `POL-18` | F28, F32 |
| `EV-177` | Session completion undone | `POL-21` | F32, F35 |
| `EV-178` | Garmin import due | Clock: every 3 hours, and at 07:00 | F32, QA3 |
| `EV-179` | Garmin import run ended | External: the import job, with success or an error | F32, QA4 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-35` | Connect Garmin | F16, F32, QA6, `EV-06` |
| `CMD-36` | Disconnect Garmin | F32, `EV-149` |
| `CMD-37` | Backfill Garmin history | F32, `EV-07` |
| `CMD-38` | Import overnight data | F24, F32, `EV-44` |
| `CMD-39` | Import activities | F32, `EV-57`, `EV-65` |
| `CMD-40` | Close import run | F32, QA4, `EV-148`, `EV-174` |
| `CMD-41` | Log activity by hand | F32, `EV-175` |
| `CMD-42` | Merge manual activity | F28, F32, `EV-176` |
| `CMD-43` | Match activity | F32, `EV-58`, `EV-59` |
| `CMD-44` | Change match by hand | F32, `EV-64` |
| `CMD-45` | Complete session | F35, `EV-60` |
| `CMD-46` | Undo session completion | F32, F35, `EV-177` |
| `CMD-47` | Record session RPE | F25, F26, QA6, `EV-61` |
| `CMD-48` | Record session load | F25, `EV-62` |
| `CMD-49` | Update fatigue map | F25, `EV-63` |
| `POL-15` | When Garmin is connected, backfill 90 days | `EV-06` → `CMD-37` |
| `POL-16` | When an import is due or the key is new, import from Garmin | `EV-178`, `EV-06` → `CMD-38`, `CMD-39` |
| `POL-17` | When an import run ends, record its result | `EV-179` → `CMD-40` |
| `POL-18` | When an activity is imported, merge the manual one it duplicates | `EV-57` → `CMD-42` |
| `POL-19` | When an activity is new and has no match, match it | `EV-57`, `EV-175` → `CMD-43` |
| `POL-20` | When an activity is matched, complete the session | `EV-58`, `EV-64` → `CMD-45` |
| `POL-21` | When a match is gone, undo the completion | `EV-64`, `EV-65` → `CMD-46` |
| `POL-22` | When an activity or its RPE changes, record the load | `EV-59`, `EV-60`, `EV-61`, `EV-176` → `CMD-48` |
| `POL-23` | When load changes, update the fatigue map | `EV-62`, `EV-65` → `CMD-49` |
| `RM-11` | Open sessions | `EV-25`, `EV-36`, `EV-51`, `EV-60`, `EV-74`, `EV-75` |
| `RM-12` | RPE queue | `EV-57`, `EV-61` |
| `RM-13` | Load and fatigue | `EV-62`, `EV-63` |
| `RM-14` | Connection status | `EV-06`, `EV-148`, `EV-149`, `EV-174` |
| `AGG-GarminConnection` | Garmin connection | `CMD-35`, `CMD-36`, `CMD-37`, `CMD-40` |
| `AGG-OvernightData` | Overnight data | `CMD-38` |
| `AGG-Activity` | Activity | `CMD-39`, `CMD-41`, `CMD-42`, `CMD-43`, `CMD-44`, `CMD-47`, `CMD-48` |
| `AGG-FatigueMap` | Fatigue map | `CMD-49` |
| `EV-174` | Garmin sync restored | F32, QA4 |
| `EV-175` | Activity logged by hand | F32 |
| `EV-176` | Manual activity merged | F28, F32 |
| `EV-177` | Session completion undone | F32, F35 |
| `EV-178` | Garmin import due | F32, QA3 |
| `EV-179` | Garmin import run ended | F32, QA4 |
| `HS-27` | Without a Garmin activity, does a completed session turn into a missed one? (resolved) | F32, F35 |
