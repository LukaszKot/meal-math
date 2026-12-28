# CrossPeak: Design-level EventStorming: Daily fuelling

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 11; pivotal event `EV-140`), design spec F9, F10, F30, F34
**Jira**: PA-531 (epic PA-527)

Board: [`daily-fuelling.storm`](daily-fuelling.storm), rendered to [`daily-fuelling.svg`](daily-fuelling.svg).

This is the one place where training changes nutrition. The process starts with a base target, adjusts it to the day's training, and ends at 23:59, when the day's target is frozen.

## Flow

1. The athlete sets a base target from a chosen date (`CMD-100`).
2. Whenever that day's training, the base target or the body weight changes, `POL-46` recalculates the target (`CMD-101` → `EV-140`).
3. Before a session is done, its planned load counts. Once its activity is imported, the actual values count.
4. At 23:59, `POL-47` freezes the target (`CMD-102`). Later imports don't change it.
5. On a race day, the athlete logs in-race fuelling (`CMD-103`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-100` | Set base target | Athlete | `AGG-BaseTarget` | F10. Kcal, and optionally protein, carbohydrate and fat, from a chosen date. Not from a past date. | `EV-139` Base target set |
| `CMD-101` | Adjust daily target | `POL-46` | `AGG-DailyTarget` | F34. Today or later, and not frozen. Needs a base target. | `EV-140` Daily target adjusted |
| `CMD-102` | Freeze daily target | `POL-47` | `AGG-DailyTarget` | F34. Once per day. | `EV-147` Daily target frozen |
| `CMD-103` | Log in-race fuelling | Athlete | `AGG-ScheduledMeal` | F30, F34. On a race day. Stored as an eaten catering-type meal with its entered values. | `EV-144` In-race fuelling logged |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-BaseTarget` | One per tenant: targets with their start dates | One target per start date. A past day always keeps the target that was in force on that day. |
| `AGG-DailyTarget` | One per local date: base, adjustment, result, the sessions behind it, frozen flag | A frozen target never changes. The same inputs give the same target. Protein and fat are never adjusted. |

Defined in another file: `AGG-ScheduledMeal` ([meal-to-table](meal-to-table.md)).

### Lifecycles

`AGG-DailyTarget`:

```mermaid
stateDiagram-v2
  [*] --> Open: CMD-101 Adjust daily target / EV-140
  Open --> Open: CMD-101 Adjust daily target / EV-140
  Open --> Frozen: CMD-102 Freeze daily target / EV-147
  Frozen --> [*]
```

## Target rules (F34)

| Value | Rule |
|---|---|
| Kcal | Base + the active kcal of each session: Garmin's value once imported, an estimate from planned load until then |
| Carbohydrate | The higher of the base and the table value × body weight (owner, 2026-12-28) |
| Protein, fat | Base |

### Carbohydrate table, g per kg of body weight for the whole day

| Training time that day | Highest class `Easy` | Highest class `Moderate` or `Hard` |
|---|---|---|
| < 60 min | 4 | 5 |
| 60 to 120 min | 5 | 6 |
| over 120 to 240 min | 7 | 8 |
| over 240 min | 8 | 10 |

All values are *(default)*. Each one lies inside the matching range of the joint position statement of the Academy of Nutrition and Dietetics, Dietitians of Canada and the American College of Sports Medicine ([Thomas, Erdman and Burke 2016](https://www.dietitians.ca/DietitiansOfCanada/media/Documents/Resources/noap-position-paper.pdf?ext=.pdf)): 3–5 g/kg for light training, 5–7 for about 1 h a day, 6–10 for 1–3 h, and 8–12 for more than 4–5 h. The split by session class is our own.

- **Several sessions**: add up their minutes and use the highest class.
- **Strength and climbing** count as `Easy` here, whatever their class. Their high intensity comes in short bursts.
- **Rest and `Recovery` days** keep the base.
- **Skipped, missed, cancelled and ruled-out sessions** don't count.
- **Body weight** is the latest value. With no body weight, the base applies and the app says why.
- **Race days**: the table covers the day. The F30 fuelling plan covers the race itself, and what is eaten during it counts towards the day.
- **No carbohydrate base set**: the table value alone is the target on training days. On other days there is none.

The kcal target isn't recalculated from the macros. When the table raises carbohydrate, the macro targets can add up to more than the kcal target. The app shows both as they are.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-46` | When a day's training, base or weight changes, recalculate | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-57` Activity imported, `EV-59` Unplanned activity recorded, `EV-60` Session completed, `EV-64` Match changed by hand, `EV-65` Activity removed, `EV-73` Session skipped, `EV-74` Session missed, `EV-75` Plan re-planned, `EV-139` Base target set, `EV-145` Weight imported, `EV-146` Weight entered by hand, `EV-165` Downgraded session restored, `EV-171` Session reinstated, `EV-169` Replacement session planned, `EV-177` Activity logged by hand, `EV-179` Session completion undone | `CMD-101` Adjust daily target |
| `POL-47` | When the local day ends, freeze its target | `EV-189` Local day ending | `CMD-102` Freeze daily target |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-25` | Day's training: sessions with class, minutes, and planned or actual kcal | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-75`, `EV-169`, `EV-179` | `POL-46` |
| `RM-26` | Day's target: the values, with the reason for its adjustment | `EV-139`, `EV-140`, `EV-147` | Athlete, before `CMD-100` Set base target |

## External systems

None. Garmin's active kcal arrives with the activity ([session-to-load](session-to-load.md)).

## Hotspots

None. The carbohydrate rule and table answer what `HS-15` left to this stage.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-189` | Local day ending | Clock: 23:59 local | F34 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-100` | Set base target | F10, `EV-139` |
| `CMD-101` | Adjust daily target | F34, `EV-140` |
| `CMD-102` | Freeze daily target | F34, `EV-147` |
| `CMD-103` | Log in-race fuelling | F30, F34, `EV-144` |
| `POL-46` | When a day's training, base or weight changes, recalculate | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-64`, `EV-65`, `EV-73`, `EV-74`, `EV-75`, `EV-139`, `EV-145`, `EV-146`, `EV-165`, `EV-171`, `EV-169`, `EV-177`, `EV-179` → `CMD-101` |
| `POL-47` | When the local day ends, freeze its target | `EV-189` → `CMD-102` |
| `RM-25` | Day's training | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-75`, `EV-169`, `EV-179` |
| `RM-26` | Day's target | `EV-139`, `EV-140`, `EV-147` |
| `AGG-BaseTarget` | Base target | `CMD-100` |
| `AGG-DailyTarget` | Daily target | `CMD-101`, `CMD-102` |
| `EV-189` | Local day ending | F34 |
