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

1. The athlete connects Garmin (`CMD-36`). `POL-17` imports the last 90 days.
2. Every 3 hours, and at 07:00, `POL-18` imports overnight data and activities.
3. `POL-21` matches each new activity to a planned session (`CMD-44`). A match completes the session (`POL-22`). Without a match, the activity is recorded as unplanned.
4. The athlete adds the RPE, and the pain while an injury is open (`CMD-48`). `POL-24` calculates the load, and `POL-25` updates the fatigue map.
5. Without a Garmin activity, the athlete logs the session by hand (`CMD-42`). From there it follows the same path.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-36` | Connect Garmin | Athlete | `AGG-GarminConnection` | F16, F32, QA6. Health-data consent was given. The key works in a test call. Also used to replace a rejected key: the connection then stays `Failed` until an import run succeeds. | `EV-06` Garmin connected |
| `CMD-37` | Disconnect Garmin | Athlete | `AGG-GarminConnection` | F32. The stored key is deleted. Imported data stays. | `EV-149` Garmin disconnected |
| `CMD-38` | Backfill Garmin history | `POL-17` | `AGG-GarminConnection` | F32. 90 days *(default)*, once per tenant. A backfilled activity is never matched and asks for no RPE. | `EV-07` Garmin history backfilled |
| `CMD-39` | Import overnight data | `POL-18` | `AGG-OvernightData` | F24, F32. Belongs to the date the sleep ended. Upserted by date. | `EV-44` Overnight data imported |
| `CMD-40` | Import activities | `POL-18` | `AGG-Activity` | F32. Pulls a 7-day overlap and upserts by Garmin ID. An activity missing from a later pull is marked removed. | `EV-57` Activity imported, `EV-65` Activity removed |
| `CMD-41` | Record Garmin import result | `POL-19` | `AGG-GarminConnection` | F32, QA4. A rejected key fails at once. Other errors fail at the second run in a row. A successful run resets the count. | `EV-148` Garmin sync failed, `EV-176` Garmin sync restored |
| `CMD-42` | Log activity by hand | Athlete, or `POL-57` | `AGG-Activity` | F32, `HS-27`. Sport, start, duration, RPE and pain. Can name the planned session it completes. If that session already has an activity, no second one is made. | `EV-177` Activity logged by hand |
| `CMD-43` | Merge manual activity | `POL-20`, `POL-58` | `AGG-Activity` | F28, F32, `HS-27`. Same date, compatible sport and overlapping time, or attached by the athlete. Garmin's measurements win; the RPE and match stay. | `EV-178` Manual activity merged |
| `CMD-44` | Match activity | `POL-21` | `AGG-Activity` | F32. Same local date, compatible sport (table below), closest planned start. One activity per session. | `EV-58` Activity matched, `EV-59` Unplanned activity recorded |
| `CMD-45` | Change match by hand | Athlete | `AGG-Activity` | F32. Re-match to any session on the same date, or un-match. The table doesn't limit the athlete. | `EV-64` Match changed by hand |
| `CMD-46` | Complete session | `POL-22` | `AGG-TrainingPlan` | F35. From `Planned`, `Missed` or `Skipped`. | `EV-60` Session completed |
| `CMD-47` | Undo session completion | `POL-23` | `AGG-TrainingPlan` | F32, F35. The session goes back to `Planned`, or to `Missed` when its match deadline has passed. | `EV-179` Session completion undone |
| `CMD-48` | Record session RPE | Athlete | `AGG-Activity` | F25, F26, QA6. CR-10, 0 to 10. While an injury is open, also the highest pain during the session per injured region. Can be corrected. | `EV-61` Session RPE recorded |
| `CMD-49` | Record session load | `POL-24` | `AGG-Activity` | F25. RPE × minutes, plus the HR load when Garmin has one. Without RPE, the HR load only, flagged "no RPE". | `EV-62` Session load recorded |
| `CMD-50` | Update fatigue map | `POL-25` | `AGG-FatigueMap` | F25. Recalculated from the activities, never edited. | `EV-63` Fatigue map updated |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-GarminConnection` | Status, reference to the stored key, last run, failed runs in a row | One per tenant. No connection without consent. The key itself is never stored in the aggregate or logged. |
| `AGG-OvernightData` | One per local date: HRV, resting HR, sleep (duration, score, stages, time asleep and awake), Body Battery, stress | One record per date. Past dates are never re-dated by travel. |
| `AGG-Activity` | Source (Garmin or manual), Garmin ID, sport, start, duration, distance, ascent, descent, HR, FIT file, match, RPE, pain, load | One activity per Garmin ID. At most one matched session, and at most one activity per session. A removed activity has no match and no load. |
| `AGG-FatigueMap` | One per athlete: a score from 0 to 100 per region (legs, posterior chain, fingers and forearms, upper body) | Scores decay with a 48 h half-life *(default)* and count as fatigued at ≥ 60 *(default)*. The same activities always give the same map. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

`AGG-GarminConnection`:

```mermaid
stateDiagram-v2
  [*] --> Connected: CMD-36 Connect Garmin / EV-06
  Connected --> Failed: CMD-41 Record Garmin import result / EV-148
  Failed --> Failed: CMD-36 Connect Garmin with a new key / EV-06
  Failed --> Connected: CMD-41 Record Garmin import result / EV-176
  Connected --> Disconnected: CMD-37 Disconnect Garmin / EV-149
  Failed --> Disconnected: CMD-37 Disconnect Garmin / EV-149
  Disconnected --> Connected: CMD-36 Connect Garmin / EV-06
```

While the connection is `Failed`, no session turns `Missed` (`HS-27`). A new key starts an import at once. Only when that run succeeds is the connection restored, so `POL-04` catches up after the overlap was imported.

## Sport compatibility table (F32)

Used by `CMD-44`. The planned sport is the session's current one, so a swapped or substituted session matches its new sport.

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
| `POL-17` | When Garmin is connected, backfill 90 days | `EV-06` Garmin connected | `CMD-38` Backfill Garmin history |
| `POL-18` | When an import is due or the key is new, import from Garmin | `EV-180` Garmin import due, `EV-06` Garmin connected | `CMD-39` Import overnight data, `CMD-40` Import activities |
| `POL-19` | When a Garmin import finishes, record its result | `EV-181` Garmin import finished | `CMD-41` Record Garmin import result |
| `POL-20` | When an activity is imported, merge the manual one it duplicates | `EV-57` Activity imported | `CMD-43` Merge manual activity |
| `POL-21` | When an activity is new and has no match, match it | `EV-57` Activity imported, `EV-177` Activity logged by hand | `CMD-44` Match activity |
| `POL-22` | When an activity is matched, complete the session | `EV-58` Activity matched, `EV-64` Match changed by hand | `CMD-46` Complete session |
| `POL-23` | When a match is gone, undo the completion | `EV-64` Match changed by hand, `EV-65` Activity removed | `CMD-47` Undo session completion |
| `POL-24` | When an activity or its RPE changes, record the load | `EV-59` Unplanned activity recorded, `EV-60` Session completed, `EV-61` Session RPE recorded, `EV-178` Manual activity merged | `CMD-49` Record session load |
| `POL-25` | When load changes, update the fatigue map | `EV-62` Session load recorded, `EV-65` Activity removed | `CMD-50` Update fatigue map |

On a first connection, the backfill runs before the import. `POL-20` runs before `POL-21`. A merged activity keeps the match of the manual entry.

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-12` | Open sessions: the day's sport, planned start and state | `EV-25`, `EV-36`, `EV-51`, `EV-60`, `EV-74`, `EV-75` | `POL-21`, Athlete before `CMD-45` Change match by hand |
| `RM-13` | RPE queue: activities waiting for an RPE | `EV-57`, `EV-61` | Athlete, before `CMD-48` Record session RPE |
| `RM-14` | Load and fatigue: weekly load and change, monotony, strain, load per sport, easy/hard split, region scores | `EV-62`, `EV-63` | Athlete, after `CMD-48` Record session RPE |
| `RM-15` | Connection status: last run and what is missing | `EV-06`, `EV-148`, `EV-149`, `EV-176` | Athlete, before `CMD-36` Connect Garmin |

`RM-14` shows no acute:chronic ratio as an injury signal (F25).

## External systems

| System | Called by | For |
|---|---|---|
| Garmin Personal API | `CMD-36` Connect Garmin, `CMD-39` Import overnight data, `CMD-40` Import activities | Read-only import, including profile values. If a call fails, the run is retried at the next slot. What the API exposes is `HS-05` (PA-541). |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-27` | Without a Garmin activity, does a completed session turn into a missed one? | The athlete can log it by hand. While the connection is `Failed`, nothing turns `Missed` (2026-12-28). Affects F32, F35. |

The fatigue coefficients per sport and region (F25) have no evidence base in the research. Their starting values are set at stage 5 (PA-533).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-176` | Garmin sync restored | `POL-19` | F32, QA4 |
| `EV-177` | Activity logged by hand | Athlete | F32 |
| `EV-178` | Manual activity merged | `POL-20` | F28, F32 |
| `EV-179` | Session completion undone | `POL-23` | F32, F35 |
| `EV-180` | Garmin import due | Clock: every 3 hours, and at 07:00 | F32, QA3 |
| `EV-181` | Garmin import finished | External: the import job, with success or an error | F32, QA4 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-36` | Connect Garmin | F16, F32, QA6, `EV-06` |
| `CMD-37` | Disconnect Garmin | F32, `EV-149` |
| `CMD-38` | Backfill Garmin history | F32, `EV-07` |
| `CMD-39` | Import overnight data | F24, F32, `EV-44` |
| `CMD-40` | Import activities | F32, `EV-57`, `EV-65` |
| `CMD-41` | Record Garmin import result | F32, QA4, `EV-148`, `EV-176` |
| `CMD-42` | Log activity by hand | F32, `EV-177` |
| `CMD-43` | Merge manual activity | F28, F32, `EV-178` |
| `CMD-44` | Match activity | F32, `EV-58`, `EV-59` |
| `CMD-45` | Change match by hand | F32, `EV-64` |
| `CMD-46` | Complete session | F35, `EV-60` |
| `CMD-47` | Undo session completion | F32, F35, `EV-179` |
| `CMD-48` | Record session RPE | F25, F26, QA6, `EV-61` |
| `CMD-49` | Record session load | F25, `EV-62` |
| `CMD-50` | Update fatigue map | F25, `EV-63` |
| `POL-17` | When Garmin is connected, backfill 90 days | `EV-06` → `CMD-38` |
| `POL-18` | When an import is due or the key is new, import from Garmin | `EV-180`, `EV-06` → `CMD-39`, `CMD-40` |
| `POL-19` | When a Garmin import finishes, record its result | `EV-181` → `CMD-41` |
| `POL-20` | When an activity is imported, merge the manual one it duplicates | `EV-57` → `CMD-43` |
| `POL-21` | When an activity is new and has no match, match it | `EV-57`, `EV-177` → `CMD-44` |
| `POL-22` | When an activity is matched, complete the session | `EV-58`, `EV-64` → `CMD-46` |
| `POL-23` | When a match is gone, undo the completion | `EV-64`, `EV-65` → `CMD-47` |
| `POL-24` | When an activity or its RPE changes, record the load | `EV-59`, `EV-60`, `EV-61`, `EV-178` → `CMD-49` |
| `POL-25` | When load changes, update the fatigue map | `EV-62`, `EV-65` → `CMD-50` |
| `RM-12` | Open sessions | `EV-25`, `EV-36`, `EV-51`, `EV-60`, `EV-74`, `EV-75` |
| `RM-13` | RPE queue | `EV-57`, `EV-61` |
| `RM-14` | Load and fatigue | `EV-62`, `EV-63` |
| `RM-15` | Connection status | `EV-06`, `EV-148`, `EV-149`, `EV-176` |
| `AGG-GarminConnection` | Garmin connection | `CMD-36`, `CMD-37`, `CMD-38`, `CMD-41` |
| `AGG-OvernightData` | Overnight data | `CMD-39` |
| `AGG-Activity` | Activity | `CMD-40`, `CMD-42`, `CMD-43`, `CMD-44`, `CMD-45`, `CMD-48`, `CMD-49` |
| `AGG-FatigueMap` | Fatigue map | `CMD-50` |
| `EV-176` | Garmin sync restored | F32, QA4 |
| `EV-177` | Activity logged by hand | F32 |
| `EV-178` | Manual activity merged | F28, F32 |
| `EV-179` | Session completion undone | F32, F35 |
| `EV-180` | Garmin import due | F32, QA3 |
| `EV-181` | Garmin import finished | F32, QA4 |
| `HS-27` | Without a Garmin activity, does a completed session turn into a missed one? (resolved) | F32, F35 |
