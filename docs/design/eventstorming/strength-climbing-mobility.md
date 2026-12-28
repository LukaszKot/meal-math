# CrossPeak: Design-level EventStorming: Strength, climbing and mobility

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 3 and 5), design spec F19, F22, F25, F27–F29
**Jira**: PA-531 (epic PA-527)

Board: [`strength-climbing-mobility.storm`](strength-climbing-mobility.storm), rendered to [`strength-climbing-mobility.svg`](strength-climbing-mobility.svg).

This supporting process fills sessions with content and logs what was done: strength workouts, weighted carries, climbing and mobility routines. The planner decides when a session happens. This process decides what is in it.

## Flow

1. When the plan changes, `POL-54` generates the content of each strength session, and `POL-58` offers an activation routine for each training session.
2. After training, the athlete logs sets (`CMD-119`), a carry (`CMD-121`) or a climb (`CMD-122`). `POL-57` updates the estimated 1RM.
3. After every completed or unplanned session, `POL-59` offers a recovery routine for the areas it loaded.
4. Every day, also on rest days, `POL-60` offers a routine for the 2 weakest areas.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-117` | Define equipment profile | Athlete | `AGG-EquipmentProfile` | F27. One per gym. | `EV-19` Equipment profile defined |
| `CMD-118` | Generate strength workout | `POL-54` | `AGG-StrengthWorkout` | F22, F27. Not for coach sessions. Only equipment in the profile. No fatigued regions. No heavy legs within 48 h before a key run or mountain day. | `EV-34` Strength workout generated |
| `CMD-119` | Log strength workout | Athlete | `AGG-StrengthWorkout` | F27. Sets, reps, load and RIR per exercise, with start, duration and RPE. Not for coach sessions. | `EV-66` Strength workout logged |
| `CMD-120` | Update estimated 1RM | `POL-57` | `AGG-ExerciseRecord` | F27. From logged sets only. | `EV-67` Estimated 1RM updated |
| `CMD-121` | Log weighted carry | Athlete | `AGG-WeightedCarry` | F19, F38. With the pack weight actually carried, start, duration and RPE. | `EV-68` Weighted carry logged |
| `CMD-122` | Log climbing session | Athlete | `AGG-ClimbingLog` | F28. Style, grades, sends, attempts, start, duration and RPE. A hangboard session also has edge, added weight and hang times. | `EV-69` Climbing session logged |
| `CMD-123` | Attach climbing log to activity | Athlete | `AGG-ClimbingLog` | F28. One log per activity, on the same date. The activity's duration then counts, not the log's. | `EV-70` Climbing log attached to activity |
| `CMD-124` | Complete mobility self-test | Athlete | `AGG-MobilityProfile` | F29. A score from 0 to 3 per area. "Can't get into the position" counts as 0. | `EV-71` Mobility self-test completed |
| `CMD-125` | Exclude movement | Athlete | `AGG-MobilityProfile` | F29. Applies to routines offered from then on. Can be undone. | `EV-189` Movement excluded |
| `CMD-126` | Offer daily routine | `POL-60` | `AGG-MobilityRoutine` | F29. One per day, for the 2 lowest-scoring areas. | `EV-162` Daily routine offered |
| `CMD-127` | Offer activation routine | `POL-58` | `AGG-MobilityRoutine` | F29. One per planned session. Replaced when the session changes. | `EV-35` Activation routine offered |
| `CMD-128` | Offer recovery routine | `POL-59` | `AGG-MobilityRoutine` | F29. One per activity, for what was actually done. | `EV-161` Recovery routine offered |
| `CMD-129` | Complete mobility routine | Athlete | `AGG-MobilityRoutine` | F29. 8 or 12 minutes. | `EV-72` Mobility routine completed |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-EquipmentProfile` | Gym name and its equipment | The name is unique per tenant. |
| `AGG-StrengthWorkout` | One per strength session: exercises with target and logged sets, reps, load and RIR | Every exercise exists in the library and fits the equipment profile. A coach session never has one. |
| `AGG-ExerciseRecord` | One per exercise: e1RM with its history | Always calculated, never typed in. |
| `AGG-WeightedCarry` | Session, pack weight, ascent, duration | Pack weight above 0. A carry that was done can always be logged: when a carry may be planned is a rule of `AGG-TrainingPlan`. |
| `AGG-ClimbingLog` | Style, routes with grade, sends and attempts, hangboard sets, attached activity | Attached to at most one activity. It is finger-intensive when it meets the spec's definition, and then counts towards the limit of 2 a week. |
| `AGG-MobilityProfile` | One per athlete: scores per area with their date, excluded movements | A score is 0 to 3. |
| `AGG-MobilityRoutine` | Type (daily, activation, recovery), areas, movements, length, done or not | Contains no excluded movement. Never counts against the session budget, and is never marked as missed. |

A strength, carry or climbing log without an activity also counts as an activity logged by hand (`POL-55`), so it completes its session and has a load. If Garmin already recorded the session, the log belongs to that activity. Attaching a climbing log to a Garmin activity merges the two (`POL-56`).

## Workout rules (F22, F27)

| Rule | Tag |
|---|---|
| Base phases and Maintenance: 2 sessions a week, 2–3 sets of 4–10RM | F27 |
| Build, peak and taper: 1 heavy session a week | F27 |
| In a week with planned climbing, the 2 strength or climbing sessions nearest to it get a 15-min antagonist and core block | F27 *(default)* |
| No exercise for a region at a fatigue score of 60 or more | F25, F27 *(default)* |
| No heavy leg exercises within 48 h before a key run or mountain day | F22 [hard] |
| A coach session counts as one strength session and gets no exercises | F20, F27 |

The session budget (F20) wins over the number of sessions. The planner places the sessions, and `CMD-118` fills them. It sees the whole week, so it can place the antagonist block.

## Mobility area table (F29)

The areas are the eight from the spec: shoulders, overhead, thorax, hips, posterior chain, ankles, wrists and fingers. *Quads* isn't one of them, so descents map to hips, posterior chain and ankles.

| Session | Activation areas | Recovery areas |
|---|---|---|
| Easy or long run | Hips, ankles | Hips, posterior chain, ankles |
| Quality run | Hips, posterior chain, ankles | Hips, posterior chain, ankles |
| Trail or sky run, downhill | Hips, ankles | Hips, posterior chain, ankles |
| Hike, mountaineering | Hips, ankles | Hips, posterior chain, ankles |
| Weighted carry | Hips, thorax, ankles | Hips, posterior chain, shoulders |
| Ski touring | Hips, ankles | Hips, posterior chain, ankles |
| Cycling, elliptical, deep-water running | Hips | Hips, thorax, posterior chain |
| Strength, lower body | Hips, ankles | Hips, posterior chain |
| Strength, upper body | Shoulders, overhead, thorax | Shoulders, thorax |
| Strength, full body or coach session | Hips, shoulders, thorax | Hips, posterior chain, shoulders |
| Bouldering | Shoulders, wrists, fingers | Shoulders, thorax, wrists |
| Top-rope, lead | Shoulders, hips, fingers | Shoulders, thorax, fingers |
| Hangboard | Shoulders, wrists, fingers | Wrists, fingers |

All rows are *(default)*. The research names areas only for descents, trail running and bouldering; the rest is our own estimate. An area covered by an open injury is left out of every routine.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-54` | When strength sessions are planned or moved, generate their workouts | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-75` Plan re-planned, `EV-165` Downgraded session restored, `EV-167` Replacement session planned | `CMD-118` Generate strength workout |
| `POL-55` | When a workout, carry or climb is logged, log its activity | `EV-66` Strength workout logged, `EV-68` Weighted carry logged, `EV-69` Climbing session logged | `CMD-41` Log activity by hand |
| `POL-56` | When a climbing log is attached, merge the activities | `EV-70` Climbing log attached to activity | `CMD-42` Merge manual activity |
| `POL-57` | When a strength workout is logged, update the e1RM | `EV-66` Strength workout logged | `CMD-120` Update estimated 1RM |
| `POL-58` | When a session is planned or changed, offer an activation routine | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-75` Plan re-planned, `EV-165` Downgraded session restored, `EV-169` Session reinstated, `EV-167` Replacement session planned | `CMD-127` Offer activation routine |
| `POL-59` | When a session is done, offer a recovery routine | `EV-59` Unplanned activity recorded, `EV-60` Session completed | `CMD-128` Offer recovery routine |
| `POL-60` | When a day starts, offer the daily routine | `EV-183` Local day started | `CMD-126` Offer daily routine |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-29` | Strength context: phase, fatigued regions, next key days, equipment, e1RM | `EV-19`, `EV-25`, `EV-63`, `EV-67`, `EV-75` | `POL-54` |
| `RM-30` | Finger counter: finger-intensive sessions in the last 7 days and the last one's date | `EV-69`, `EV-70` | Athlete, before `CMD-122` Log climbing session |
| `RM-31` | Climbing statistics: sends and attempts per grade and style | `EV-69` | Athlete, after `CMD-122` Log climbing session |
| `RM-32` | Mobility status: scores, weakest areas, exclusions, open injuries | `EV-71`, `EV-72`, `EV-81`, `EV-92`, `EV-189` | `POL-60`, `POL-58`, `POL-59` |

The planner reads `RM-30` and the last carry through `RM-01`.

## External systems

None. The movement library is seeded once from an open dataset (`HS-16`, PA-544).

## Hotspots

None new. Areas with an open injury are left out of mobility routines. The spec doesn't say so, and the model adds it.

How load progresses from e1RM and RIR (F27) is chosen at stage 5 (PA-533).

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-189` | Movement excluded | Athlete | F29 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-117` | Define equipment profile | F27, `EV-19` |
| `CMD-118` | Generate strength workout | F22, F27, `EV-34` |
| `CMD-119` | Log strength workout | F27, `EV-66` |
| `CMD-120` | Update estimated 1RM | F27, `EV-67` |
| `CMD-121` | Log weighted carry | F19, F38, `EV-68` |
| `CMD-122` | Log climbing session | F28, `EV-69` |
| `CMD-123` | Attach climbing log to activity | F28, `EV-70` |
| `CMD-124` | Complete mobility self-test | F29, `EV-71` |
| `CMD-125` | Exclude movement | F29, `EV-189` |
| `CMD-126` | Offer daily routine | F29, `EV-162` |
| `CMD-127` | Offer activation routine | F29, `EV-35` |
| `CMD-128` | Offer recovery routine | F29, `EV-161` |
| `CMD-129` | Complete mobility routine | F29, `EV-72` |
| `POL-54` | When strength sessions are planned or moved, generate their workouts | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-75`, `EV-165`, `EV-167` → `CMD-118` |
| `POL-55` | When a workout, carry or climb is logged, log its activity | `EV-66`, `EV-68`, `EV-69` → `CMD-41` |
| `POL-56` | When a climbing log is attached, merge the activities | `EV-70` → `CMD-42` |
| `POL-57` | When a strength workout is logged, update the e1RM | `EV-66` → `CMD-120` |
| `POL-58` | When a session is planned or changed, offer an activation routine | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-75`, `EV-165`, `EV-169`, `EV-167` → `CMD-127` |
| `POL-59` | When a session is done, offer a recovery routine | `EV-59`, `EV-60` → `CMD-128` |
| `POL-60` | When a day starts, offer the daily routine | `EV-183` → `CMD-126` |
| `RM-29` | Strength context | `EV-19`, `EV-25`, `EV-63`, `EV-67`, `EV-75` |
| `RM-30` | Finger counter | `EV-69`, `EV-70` |
| `RM-31` | Climbing statistics | `EV-69` |
| `RM-32` | Mobility status | `EV-71`, `EV-72`, `EV-81`, `EV-92`, `EV-189` |
| `AGG-EquipmentProfile` | Equipment profile | `CMD-117` |
| `AGG-StrengthWorkout` | Strength workout | `CMD-118`, `CMD-119` |
| `AGG-ExerciseRecord` | Exercise record | `CMD-120` |
| `AGG-WeightedCarry` | Weighted carry | `CMD-121` |
| `AGG-ClimbingLog` | Climbing log | `CMD-122`, `CMD-123` |
| `AGG-MobilityProfile` | Mobility profile | `CMD-124`, `CMD-125` |
| `AGG-MobilityRoutine` | Mobility routine | `CMD-126`, `CMD-127`, `CMD-128`, `CMD-129` |
| `EV-189` | Movement excluded | F29 |
