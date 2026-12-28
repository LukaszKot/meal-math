# CrossPeak: Design-level EventStorming: Plan generation

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 2, 3 and 6; pivotal events `EV-25`, `EV-30`, `EV-75`), design spec F18–F22, F35, F37; ADR-0008
**Jira**: PA-531 (epic PA-527)

Board: [`plan-generation.storm`](plan-generation.storm), rendered to [`plan-generation.svg`](plan-generation.svg).

This process turns goals, availability and a session budget into a periodized plan, and keeps that plan valid when something changes. It starts when the athlete sets a goal or their availability, and it never really ends: with no A goal ahead, the plan runs in Maintenance.

Every rule below comes from the spec. Its [hard], [soft], *(fixed)* and *(default)* tags keep their meaning.

## Flow

1. The athlete describes the week: availability (`CMD-05`), fixed appointments (`CMD-06`), the Garmin Coach pattern (`CMD-08`) and the session budget (`CMD-10`).
2. The athlete sets a goal (`CMD-01`). `POL-01` has the rules engine build the plan: `CMD-11` → `EV-25`.
3. The athlete adjusts the plan by hand (`CMD-15`). An edit locks the session, and an edit that breaks a hard rule is recorded as an override.
4. When an input changes, `POL-02` re-plans from tomorrow. When a session is missed, `POL-03` re-plans the rest of the week. Both use `CMD-12` → `EV-75`.
5. After an A goal, `POL-05` inserts a recovery block, and the plan continues in Maintenance.

Readiness, conditions and avalanche changes are in [daily-adaptation](daily-adaptation.md). Changes caused by injury and illness are in [injury-and-return](injury-and-return.md). They use the same aggregate, `AGG-TrainingPlan`.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-01` | Set goal | Athlete | `AGG-Goal` | F18. No other A goal within 8 weeks, otherwise refused. | `EV-22` Goal set |
| `CMD-02` | Change goal | Athlete | `AGG-Goal` | F18. The same check as for a new goal. A finished goal can't be changed. | `EV-23` Goal changed |
| `CMD-03` | Delete goal | Athlete | `AGG-Goal` | F18, F31. Before departure this is also how an expedition is cancelled. It adds no recovery block. | `EV-24` Goal deleted |
| `CMD-04` | Apply pack weight to goal | Athlete | `AGG-Goal` | F18, F38. Expedition goals only. The weight comes from the packing list total and is never applied silently. | `EV-29` Goal pack weight updated |
| `CMD-05` | Set availability | Athlete | `AGG-Availability` | F21. Windows per weekday don't overlap. | `EV-15` Availability set |
| `CMD-06` | Add fixed appointment | Athlete | `AGG-FixedAppointment` | F21. It has a day, a time and a duration. | `EV-16` Fixed appointment added |
| `CMD-07` | Change fixed appointment | Athlete | `AGG-FixedAppointment` | F21. For one date, or for the recurrence from a chosen date. Past dates don't change. | `EV-17` Fixed appointment changed |
| `CMD-08` | Enter Garmin Coach pattern | Athlete | `AGG-CoachPattern` | F21. Run days, long-run day and quality days. At most one active pattern. | `EV-18` Garmin Coach pattern entered |
| `CMD-09` | End Garmin Coach pattern | Athlete | `AGG-CoachPattern` | F21. Needs an end date. The app tells the athlete to stop the plan in Garmin too. | `EV-30` Garmin Coach pattern ended |
| `CMD-10` | Set session budget | Athlete | `AGG-SessionBudget` | F20. Sessions per week, optionally hours. A default, or an override for one week. | `EV-31` Session budget set |
| `CMD-11` | Generate plan | `POL-01` | `AGG-TrainingPlan` | F19–F22. Replaces future sessions from tomorrow and keeps locked and fixed ones. The same inputs give the same plan. Every session has a reason. | `EV-25` Plan generated, `EV-26` Base phase shortened, `EV-27` Maintenance started, `EV-32` Session dropped, `EV-33` Over-budget warning raised |
| `CMD-12` | Re-plan | `POL-02`, `POL-03`, `POL-29` | `AGG-TrainingPlan` | F35. Changes only the horizon its trigger allows. Never touches past days, or today after a session's start. Missed work is never crammed in (F20). Sessions a restriction forbids are cancelled, also locked, fixed and Coach ones, and get a substitute (`HS-30`). | `EV-75` Plan re-planned, `EV-76` Session cancelled by re-plan, `EV-26` Base phase shortened, `EV-27` Maintenance started, `EV-32` Session dropped, `EV-33` Over-budget warning raised |
| `CMD-13` | Insert recovery block | `POL-05` | `AGG-TrainingPlan` | F18, F31. One block per goal: 1 week after an A goal, 2 to 4 weeks after an expedition, 2 weeks when it was cut short. | `EV-107` Recovery block inserted |
| `CMD-14` | Shorten recovery block | Athlete | `AGG-TrainingPlan` | F31. Only the block after an expedition, and only its remaining days. | `EV-164` Recovery block shortened |
| `CMD-15` | Edit session by hand | Athlete | `AGG-TrainingPlan` | F35. Move, resize, add or delete a future session. Breaking a [hard] rule needs a confirmation. Breaking a safety rule is refused. Not for fixed appointments or Coach runs, which change at their source. | `EV-36` Session edited by hand, `EV-37` Hard rule overridden, `EV-38` Session locked |
| `CMD-16` | Apply offline edit | iOS app, back online | `AGG-TrainingPlan` | F35, QA8. Applied like `CMD-15`, unless the session changed on the server after the app last read it. | `EV-36` Session edited by hand, `EV-37` Hard rule overridden, `EV-38` Session locked, `EV-154` Offline edit rejected |
| `CMD-17` | Lock session | Athlete | `AGG-TrainingPlan` | F35. Future sessions only. | `EV-38` Session locked |
| `CMD-18` | Unlock session | Athlete | `AGG-TrainingPlan` | F35. The session may change at the next re-plan, not at once. | `EV-39` Session unlocked |
| `CMD-19` | Skip session | Athlete | `AGG-TrainingPlan` | F35. The session is `Planned`. Skipping doesn't re-plan the week. | `EV-73` Session skipped |
| `CMD-20` | Mark session missed | `POL-04` | `AGG-TrainingPlan` | F35. The session is still `Planned`, and the Garmin connection isn't `Failed` (`HS-27`). | `EV-74` Session missed |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-Goal` | Type, date or range, priority, targets, pack weight, itinerary days, result | At most one A goal in any 8-week window. Only an expedition has a pack weight and approach days. A result is recorded once and closes the goal. |
| `AGG-Availability` | One per athlete: windows per weekday, effective-dated | Windows on one day don't overlap. |
| `AGG-FixedAppointment` | Sport, recurrence, time, duration, location, one-date exceptions | An exception never changes the recurrence. A change applies from its date onward. A coach gym session counts as one strength session (F20). |
| `AGG-CoachPattern` | Run days, long-run day, quality days, start and end date | At most one active pattern. While it is active, F19 plans no runs of its own. |
| `AGG-SessionBudget` | One per athlete: default sessions and hours per week, overrides per week | At least 1 session a week. One override per week at most. |
| `AGG-TrainingPlan` | One per athlete: phases, mesocycles, planned sessions with their reason and flags, swap proposals, versions | Every change makes a new version with a reason. Past days never change. Every session lies in an availability window, unless it is fixed or edited by hand. Fixed and locked sessions are never dropped or moved by the planner, except by a safety rule (F23, F26). The [hard] rules below hold for everything the planner places. |

### Lifecycles

A planned session inside `AGG-TrainingPlan`. `Modified`, `AwaitingBulletin`, `NotPlanned-Avalanche`, `NotOnWatch` and `Locked` are flags, not states. A cancelled session keeps its reason, and only one ruled out for avalanche can come back.

```mermaid
stateDiagram-v2
  [*] --> Planned: CMD-11 Generate plan, CMD-12 Re-plan or CMD-15 Edit session by hand
  Planned --> Completed: CMD-46 Complete session / EV-60
  Planned --> Missed: CMD-20 Mark session missed / EV-74
  Planned --> Skipped: CMD-19 Skip session / EV-73
  Planned --> Cancelled: CMD-12 Re-plan / EV-76 or CMD-33 Check avalanche danger / EV-55
  Cancelled --> Planned: CMD-35 Reinstate session / EV-171
  Missed --> Completed: CMD-46 Complete session / EV-60
  Skipped --> Completed: CMD-46 Complete session / EV-60
  Completed --> Planned: CMD-47 Undo session completion / EV-179
```

## Planning rules

The engine is pure domain code (ADR-0008). It works in this order:

1. **Phases.** Count back from the A goal with the F19 plan and taper lengths. If time is short, shorten base first, then build, never the taper (`EV-26`). With no A goal ahead, use Maintenance (`EV-27`).
2. **Weekly volume.** Apply the growth caps below, then the recovery-week cut and the taper cut.
3. **Fixed points.** Place fixed appointments, Coach runs and locked sessions. If these alone exceed the budget, add nothing and warn (`EV-33`).
4. **Sessions in F20 order.** Place each one in an availability window that satisfies every [hard] rule. Between valid windows, prefer the one that satisfies the [soft] rules in their listed order. If windows still tie, take the earliest, so the result is always the same.
5. **Drops.** If no week satisfies every [hard] rule, drop sessions in reverse F20 order and record the rule that caused each drop (`EV-32`).

### Rules for every plan

The volume and long-run rules follow in their own sections.

| Rule | Tag | Source |
|---|---|---|
| Every session lies in an availability window | [hard] | F21 |
| In any week, at most one of running minutes, weekly vert and minutes at `Moderate` or harder rises | [hard] | F19 |
| No heavy lower-body strength within 48 h before a key run or mountain day | [hard] *(default)* | F22 |
| Strength and a `Hard` run on one day start at least 6 h apart, otherwise they go on separate days | [hard] | F22 |
| At most 2 finger-intensive sessions a week, at least 48 h apart | [hard] | F22 |
| Hangboarding only after 1 year of climbing and a logged 10 s hang on a 20 mm edge | [hard] | F22 |
| After a weighted carry, at least 3 days with nothing above `Easy` for the legs | [hard] | F22 |
| Weighted carries only after the AeT/LT gap test passed (`EV-14`), at most once a week | [hard] | F19 |
| The carry pack starts at 5–10% of body weight and rises to the goal load. In one week either weight or vert rises, never both | [hard] | F19 |
| Mountain goals: weekly vert rises from 50% to 90–100% of the goal's biggest day, with back-to-back long days in the last block | | F19 |
| The easy share is 80% ± 2 of running minutes per mesocycle | [soft] | F19 |
| `Hard` sessions are grouped on the same or adjacent days | [soft] | F22 |
| Taper before an A goal: length from the F19 table, volume cut by 50%, intensity and frequency kept | *(default)* | F19 |
| B race: a mini-taper of 3 days at −30% volume. C race: 1 easy day | *(default)* | F18 |
| 3 load weeks and 1 recovery week at −30% volume | *(default)* | F19 |

What a strength session contains is in [strength-climbing-mobility](strength-climbing-mobility.md).

### Volume growth (F19, `HS-24`, `HS-32`)

- [hard] A load week's running minutes are at most 7.5% above the **reference week** *(default)*. The reference is the last load week with completed running. Recovery and taper weeks are skipped, so the first week after recovery may exceed the last load week.
- [hard] They are also at most 1.30 × the load week before the reference week.
- Both caps use minutes actually **completed**, so a missed week lowers the next cap instead of being caught up. For weeks that haven't been run yet, the planned minutes stand in. Each re-plan replaces them with completed ones.
- Weekly vert growth (+10%) uses the same reference week.
- With no completed running, not even in the 90-day backfill, the athlete enters their usual weekly running minutes as a baseline (`CMD-111`).
- **During an injury return**, the return protocol's limits replace both caps for running (`HS-32`). Once the injury is resolved, the caps apply again, and the last completed week is the reference.
- **Maintenance keeps growing** under these caps (owner, 2026-12-28). Only the session budget, availability and the long-run cap stop it. The recovery week still applies.

### Long run (F19, `HS-25`)

| Runs in the week | [hard] The long run is at most |
|---|---|
| 4 or more | 30% of weekly running minutes, and 150 min |
| 2 or 3 | 50% of weekly running minutes *(default)*, and 150 min |
| 1 | 150 min, because a single run is always 100% of the week; it counts as an easy or quality run, not as a long run |

### Re-planning horizons (F35)

| Trigger | Policy | Horizon |
|---|---|---|
| Goal, itinerary, budget, appointment, availability, setting, condition rules, zone, travel, Coach pattern | `POL-02` | from tomorrow |
| Missed session | `POL-03` | the rest of the week |
| Injury, illness, red flag, stage change | `POL-29` | from today, for the affected sports |

Readiness and avalanche change single sessions directly, without a re-plan. A session ruled out for avalanche gets its replacement from `CMD-34`. Several triggers on one day are handled one after another, and each makes its own version.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-01` | When a goal or the first availability is set, generate the plan | `EV-22` Goal set, `EV-15` Availability set | `CMD-11` Generate plan |
| `POL-02` | When a planning input changes, re-plan from tomorrow | `EV-02` Settings changed, `EV-10` Zones recalculated, `EV-15` Availability set, `EV-16` Fixed appointment added, `EV-17` Fixed appointment changed, `EV-18` Garmin Coach pattern entered, `EV-20` Condition rules changed, `EV-23` Goal changed, `EV-24` Goal deleted, `EV-29` Goal pack weight updated, `EV-30` Garmin Coach pattern ended, `EV-31` Session budget set, `EV-98` Travel period added, `EV-99` Travel period changed or deleted, `EV-102` Itinerary entered, `EV-107` Recovery block inserted, `EV-164` Recovery block shortened | `CMD-12` Re-plan |
| `POL-03` | When a session is missed, re-plan the rest of the week | `EV-74` Session missed | `CMD-12` Re-plan |
| `POL-04` | When the match deadline has passed, mark the session missed | `EV-163` Match deadline passed, `EV-176` Garmin sync restored | `CMD-20` Mark session missed |
| `POL-05` | When an A goal or an expedition is over, insert recovery | `EV-106` Goal result recorded, `EV-105` Expedition ended | `CMD-13` Insert recovery block |

`EV-02` re-plans only when the changed setting is a training setting. Meal settings and the sleep goal don't.

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-01` | Planning inputs: a snapshot of goals, availability, appointments, budget, zones, restrictions, season windows, travel, itinerary, last carries and completed load | `EV-09`, `EV-10`, `EV-14`, `EV-15`, `EV-16`, `EV-17`, `EV-18`, `EV-20`, `EV-22`, `EV-31`, `EV-62`, `EV-68`, `EV-69`, `EV-84`, `EV-98`, `EV-102` | `POL-01`, `POL-02` |
| `RM-02` | Plan calendar: sessions per day with reason, state and flags | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-60`, `EV-73`, `EV-74`, `EV-75` | Athlete, before `CMD-15` Edit session by hand |
| `RM-03` | Rule check: which hard and safety rules an edit would break | `EV-25`, `EV-75`, `EV-84`, `EV-55` | Athlete, while editing with `CMD-15` Edit session by hand |
| `RM-04` | Season timeline: goals, phases, recovery blocks, travel, season windows and overlaps | `EV-20`, `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-26`, `EV-98`, `EV-99`, `EV-107` | Athlete, before `CMD-01` Set goal |
| `RM-05` | Plan versions: what changed and why | `EV-25`, `EV-36`, `EV-75`, `EV-76` | Athlete, before `CMD-18` Unlock session |

## External systems

None. The rules engine has no I/O. Garmin Coach stays outside: the athlete copies its pattern in.

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-24` | The growth caps would shrink volume after every recovery week. What do they compare against? | The last load weeks; recovery weeks are skipped (2026-12-28). Affects F19. |
| `HS-25` | A long run of at most 30% is impossible with 3 runs a week or fewer. Which cap applies? | 50% with 3 runs or fewer, plus the 150 min cap (2026-12-28). Affects F19. |
| `HS-32` | The walk/run ladder and the +10% stage of an injury return break the growth caps. Which wins? | The return protocol, until the injury is resolved (2026-12-28). Affects F19, F26. |

Also decided on 2026-12-28: Maintenance volume keeps growing (F18).

These small points weren't in the spec, and the model fills them as follows:

- Skipping a session doesn't re-plan the week. Only a missed one does.
- With a single run in a week, only the 150 min cap applies.
- Weeks that haven't been run yet count with their planned minutes.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-163` | Match deadline passed | Clock: 12:00 on the day after the session *(default)* | F35 |
| `EV-164` | Recovery block shortened | Athlete | F31 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-01` | Set goal | F18, `EV-22` |
| `CMD-02` | Change goal | F18, `EV-23` |
| `CMD-03` | Delete goal | F18, F31, `EV-24` |
| `CMD-04` | Apply pack weight to goal | F18, F38, `EV-29` |
| `CMD-05` | Set availability | F21, `EV-15` |
| `CMD-06` | Add fixed appointment | F21, `EV-16` |
| `CMD-07` | Change fixed appointment | F21, `EV-17` |
| `CMD-08` | Enter Garmin Coach pattern | F21, `EV-18` |
| `CMD-09` | End Garmin Coach pattern | F21, `EV-30` |
| `CMD-10` | Set session budget | F20, `EV-31` |
| `CMD-11` | Generate plan | F19, F22, `EV-25`, `EV-26`, `EV-27`, `EV-32`, `EV-33` |
| `CMD-12` | Re-plan | F35, F20, `EV-75`, `EV-76`, `EV-26`, `EV-27`, `EV-32`, `EV-33` |
| `CMD-13` | Insert recovery block | F18, F31, `EV-107` |
| `CMD-14` | Shorten recovery block | F31, `EV-164` |
| `CMD-15` | Edit session by hand | F35, `EV-36`, `EV-37`, `EV-38` |
| `CMD-16` | Apply offline edit | F35, QA8, `EV-36`, `EV-37`, `EV-38`, `EV-154` |
| `CMD-17` | Lock session | F35, `EV-38` |
| `CMD-18` | Unlock session | F35, `EV-39` |
| `CMD-19` | Skip session | F35, `EV-73` |
| `CMD-20` | Mark session missed | F35, `EV-74` |
| `POL-01` | When a goal or the first availability is set, generate the plan | `EV-22`, `EV-15` → `CMD-11` |
| `POL-02` | When a planning input changes, re-plan from tomorrow | `EV-02`, `EV-10`, `EV-15`, `EV-16`, `EV-17`, `EV-18`, `EV-20`, `EV-23`, `EV-24`, `EV-29`, `EV-30`, `EV-31`, `EV-98`, `EV-99`, `EV-102`, `EV-107`, `EV-164` → `CMD-12` |
| `POL-03` | When a session is missed, re-plan the rest of the week | `EV-74` → `CMD-12` |
| `POL-04` | When the match deadline has passed, mark the session missed | `EV-163`, `EV-176` → `CMD-20` |
| `POL-05` | When an A goal or an expedition is over, insert recovery | `EV-106`, `EV-105` → `CMD-13` |
| `RM-01` | Planning inputs | `EV-09`, `EV-10`, `EV-14`, `EV-15`, `EV-16`, `EV-17`, `EV-18`, `EV-20`, `EV-22`, `EV-31`, `EV-62`, `EV-68`, `EV-69`, `EV-84`, `EV-98`, `EV-102` |
| `RM-02` | Plan calendar | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-60`, `EV-73`, `EV-74`, `EV-75` |
| `RM-03` | Rule check | `EV-25`, `EV-75`, `EV-84`, `EV-55` |
| `RM-04` | Season timeline | `EV-20`, `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-26`, `EV-98`, `EV-99`, `EV-107` |
| `RM-05` | Plan versions | `EV-25`, `EV-36`, `EV-75`, `EV-76` |
| `AGG-Goal` | Goal | `CMD-01`, `CMD-02`, `CMD-03`, `CMD-04`, `CMD-152` |
| `AGG-Availability` | Availability | `CMD-05` |
| `AGG-FixedAppointment` | Fixed appointment | `CMD-06`, `CMD-07` |
| `AGG-CoachPattern` | Coach pattern | `CMD-08`, `CMD-09` |
| `AGG-SessionBudget` | Session budget | `CMD-10` |
| `AGG-TrainingPlan` | Training plan | `CMD-11`, `CMD-12`, `CMD-13`, `CMD-14`, `CMD-15`, `CMD-16`, `CMD-17`, `CMD-18`, `CMD-19`, `CMD-20`, `CMD-25`, `CMD-26`, `CMD-27`, `CMD-29`, `CMD-30`, `CMD-31`, `CMD-33`, `CMD-34`, `CMD-35`, `CMD-46`, `CMD-47`, `CMD-168` |
| `EV-163` | Match deadline passed | F35 |
| `EV-164` | Recovery block shortened | F31 |
| `HS-24` | The growth caps would shrink volume after every recovery week. What do they compare against? (resolved) | F19 |
| `HS-25` | A long run of at most 30% is impossible with 3 runs a week or fewer. Which cap applies? (resolved) | F19 |
| `HS-32` | The walk/run ladder and the +10% stage of an injury return break the growth caps. Which wins? (resolved) | F19, F26 |
