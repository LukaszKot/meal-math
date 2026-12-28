# CrossPeak: Design-level EventStorming: Daily fuelling

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 11; pivotal event `EV-140`), design spec F9, F10, F16, F30, F34, F43
**Jira**: PA-531 (epic PA-527)

Board: [`daily-fuelling.storm`](daily-fuelling.storm), rendered to [`daily-fuelling.svg`](daily-fuelling.svg).

This is the one place where training changes nutrition. The process starts with a base target, entered by hand or calculated from a body goal, adjusts it to the day's training, and ends at 23:59, when the day's target is frozen.

## Flow

1. The athlete sets a base target from a chosen date (`CMD-100`), or a body goal (`CMD-101`). For a body goal, `POL-46` calculates the base target.
2. Whenever that day's training, the base target or the body weight changes, `POL-49` recalculates the target (`CMD-107` → `EV-140`).
3. Before a session is done, its planned load counts. Once its activity is imported, the actual values count.
4. At 23:59, `POL-50` freezes the target (`CMD-108`). Later imports don't change it.
5. On the 2 days before a race over 90 min, the target rises for carb loading. On the race day, the athlete logs in-race fuelling (`CMD-109`).
6. Once a week, `POL-47` compares the weight trend with what was eaten and corrects the maintenance calories (`CMD-104`). When the target weight is reached, `POL-48` ends the goal and the target moves to maintenance.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-100` | Set base target | Athlete | `AGG-BaseTarget` | F10. Kcal, and optionally protein, carbohydrate and fat, from a chosen date. Not from a past date. If a body goal is active, the athlete confirms that it ends. | `EV-139` Base target set, `EV-190` Body goal ended |
| `CMD-101` | Set body goal | Athlete | `AGG-BodyGoal` | F43, QA6. Consent was given. The profile has what the calculation needs, and there is a weight from the last 14 days. Replaces the active goal. Refused when the target breaks a limit below. | `EV-189` Body goal set |
| `CMD-102` | End body goal | Athlete | `AGG-BodyGoal` | F43. The base target moves to maintenance until the athlete changes it. | `EV-190` Body goal ended |
| `CMD-103` | Calculate base target | `POL-46` | `AGG-BaseTarget` | F10, F43. From tomorrow, or from today for a new goal. Never below the safety floor. Does nothing when a target entered by hand ended the goal: that target stays. | `EV-139` Base target set |
| `CMD-104` | Correct maintenance calories | `POL-47` | `AGG-BodyGoal` | F43, `HS-35`. Once a week, and only with enough data. Applied at once and shown with its reason. | `EV-192` Maintenance calories corrected |
| `CMD-105` | Revert maintenance correction | Athlete | `AGG-BodyGoal` | F43. The latest correction only. The next one comes a week later at the earliest. | `EV-193` Maintenance correction reverted |
| `CMD-106` | Complete body goal | `POL-48` | `AGG-BodyGoal` | F43. The 7-day average weight has reached the target; without a target weight, the 7-day average body fat has. | `EV-191` Body goal reached |
| `CMD-107` | Adjust daily target | `POL-49` | `AGG-DailyTarget` | F30, F34, F43. Today or later, and not frozen. Needs a base target. Drops the deficit on paused days and adds carb loading. | `EV-140` Daily target adjusted |
| `CMD-108` | Freeze daily target | `POL-50` | `AGG-DailyTarget` | F34. Once per day. | `EV-147` Daily target frozen |
| `CMD-109` | Log in-race fuelling | Athlete | `AGG-ScheduledMeal` | F30, F34. On a race day. Stored as an eaten catering-type meal with its entered values. | `EV-144` In-race fuelling logged |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-BodyGoal` | Type, target weight, target body fat %, weekly rate, start date, maintenance estimate with its corrections, state | At most one active goal. The rate is inside the limits below. The maintenance estimate changes by at most 150 kcal per correction *(default)*. |
| `AGG-BaseTarget` | One per tenant: targets with their start dates and source, entered or calculated; the deficit or surplus is kept separately | One target per start date. A past day always keeps the target that was in force on that day. |
| `AGG-DailyTarget` | One per local date: base, adjustment, result, the sessions behind it, frozen flag | A frozen target never changes. The same inputs give the same target. Protein and fat are never adjusted. A calculated target is never below the safety floor [hard] *(fixed)*. |

Defined in another file: `AGG-ScheduledMeal` ([meal-to-table](meal-to-table.md)).

### Lifecycles

`AGG-DailyTarget`:

```mermaid
stateDiagram-v2
  [*] --> Open: CMD-107 Adjust daily target / EV-140
  Open --> Open: CMD-107 Adjust daily target / EV-140
  Open --> Frozen: CMD-108 Freeze daily target / EV-147
  Frozen --> [*]
```

## Target rules (F34)

| Value | Rule |
|---|---|
| Kcal | Base + the active kcal of each session: Garmin's value once imported, an estimate from planned load until then. On paused days, without the deficit. On carb-loading days, at least what the macros add up to |
| Carbohydrate | The higher of the base and the table value × body weight (owner, 2026-12-28). On carb-loading days, at least 10 g/kg |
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
- **The 2 days before a race over 90 min** use the carb-loading rule below.
- **Race days**: the table covers the day. The F30 fuelling plan covers the race itself, and what is eaten during it counts towards the day.
- **No carbohydrate base set**: the table value alone is the target on training days. On other days there is none.

Outside carb-loading days, the kcal target isn't recalculated from the macros. When the table raises carbohydrate, the macro targets can add up to more than the kcal target. The app shows both as they are.

### Carb loading before a race (F30, `HS-37`)

| Rule | Value |
|---|---|
| Which races | Road, trail and sky races of any priority, with an expected finish over 90 min |
| When | The 2 local days before the race |
| How much | 10 g of carbohydrate per kg of body weight a day *(default; adjustable from 10 to 12)* |
| Kcal | Rises to at least what the protein, fat and loading carbohydrate add up to |

- The expected finish is the F30 prediction, otherwise the goal's target finish time. With neither, the app asks for one, and there is no loading until it has it.
- Loading comes from the joint position statement cited above: 10–12 g/kg per 24 h for 36–48 h before events over 90 min. The app uses 2 whole days, because targets are set per local day.
- Body weight usually goes up during loading, from stored carbohydrate and water. The app says so, and those days are left out of the weight trend.
- If the race is moved or deleted, the targets of days that aren't frozen are recalculated.

## Body goal (F43, `HS-35`)

| Goal | Kcal against maintenance | Protein, g/kg | Target |
|---|---|---|---|
| Reduction | A deficit for −0.5% of body weight a week *(default)*, at most −1% *(fixed)* | 2.0 | Weight, body fat %, or both |
| Recomposition | None | 2.0 | Body fat %; weight stays about the same |
| Gain | A surplus for +0.25% of body weight a week *(default)*, at most +0.5% | 1.8 | Weight, body fat % as information |
| Maintain | None | 1.6 | None |

- **Fat** is 1.0 g/kg. **Carbohydrate** is what is left of the kcal. The F34 table can still raise it. All of these are *(default)*.
- **1 kg of body weight** counts as 7700 kcal *(default)*. That is a rule of thumb, and the weekly correction makes up for its error.
- **Starting maintenance**, without training: resting kcal × 1.4 *(default)*.
  - With a body fat % from the last 30 days, resting kcal = 370 + 21.6 × lean mass in kg (Katch-McArdle).
  - Otherwise it comes from weight, height, age and sex (Mifflin-St Jeor).
- **Body weight** in these rules is the 7-day average.

### Weekly correction

- Maintenance = average (eaten kcal − active kcal) − weight trend in kg a day × 7700, over the last 14 days.
- It needs at least 8 weigh-ins and 10 fully logged days in those 14. A day is fully logged when at least one meal was eaten and none is still `Planned`. Otherwise nothing changes, and the app says what is missing.
- Carb-loading days, race days, the 3 days after them, and days with an open illness are left out. If too few days remain, there is no correction that week.
- One correction changes maintenance by at most 150 kcal. It is applied from tomorrow, shown with the old and new value, and can be reverted.

### When the deficit pauses (`HS-36`)

The target goes to maintenance plus training on these days. Only a deficit pauses, not a surplus. The goal stays active, and its expected date moves.

- The taper of an A race, the mini-taper of a B race and the easy day of a C race.
- Carb-loading days and the race day.
- An expedition, from its first to its last day.
- The recovery block after a race or an expedition.
- Every day with an open injury, illness or red flag.

### Safety limits *(fixed)*

- [hard] A planned loss is at most 1% of body weight a week.
- [hard] The target without training kcal is at least 30 kcal per kg of lean mass. At the floor, the app stops lowering the target and says so. Without a body fat %, lean mass counts as 85% of body weight.
- [hard] A target weight below a BMI of 18.5 is refused.
- A base target entered by hand is never changed. Below the floor, it only gets a warning.

Where the numbers come from: in elite athletes, [Garthe et al. 2011](https://paulogentil.com/pdf/Effect%20of%20Two%20Different%20Weight-Loss%20Rates%20on%20Body%20Composition%20and%20Strength%20and%20Power-Related%20Performance%20in%20Elite%20Athletes.pdf) found that lean mass grew when they lost 0.7% a week, but not at 1.4%, with about 1.6 g/kg of protein. The 1% limit lies between the two and is our choice. [Slater et al. 2019](https://www.frontiersin.org/articles/10.3389/fnut.2019.00131/full) suggest a surplus of about 360–480 kcal a day as a cautious starting point; the default here is usually smaller. The 30 kcal/kg floor is a simplification: the [2023 IOC consensus](https://stillmed.olympics.com/media/Documents/Athletes/Medical-Scientific/Consensus-Statements/REDs/BJSM-IOC-consensus-statement-on-Relative-Energy-Deficiency-in-Sport-REDs.pdf) says there is no universal cut-off. CrossPeak isn't a medical device.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-46` | When the body goal or maintenance changes, calculate the base target | `EV-189` Body goal set, `EV-190` Body goal ended, `EV-191` Body goal reached, `EV-192` Maintenance calories corrected, `EV-193` Maintenance correction reverted | `CMD-103` Calculate base target |
| `POL-47` | When a week has passed, correct the maintenance calories | `EV-185` Local day started | `CMD-104` Correct maintenance calories |
| `POL-48` | When the weight average reaches the target, complete the goal | `EV-145` Weight imported, `EV-146` Weight entered by hand | `CMD-106` Complete body goal |
| `POL-49` | When a day's training, race, health, base or weight changes, recalculate | `EV-22` Goal set, `EV-23` Goal changed, `EV-24` Goal deleted, `EV-81` Injury reported, `EV-82` Illness reported, `EV-83` Red flag raised, `EV-86` Clinician clearance recorded, `EV-92` Injury or illness resolved, `EV-96` Finish time predicted, `EV-104` Expedition started, `EV-105` Expedition ended, `EV-107` Recovery block inserted, `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-57` Activity imported, `EV-59` Unplanned activity recorded, `EV-60` Session completed, `EV-64` Match changed by hand, `EV-65` Activity removed, `EV-73` Session skipped, `EV-74` Session missed, `EV-75` Plan re-planned, `EV-139` Base target set, `EV-145` Weight imported, `EV-146` Weight entered by hand, `EV-165` Downgraded session restored, `EV-171` Session reinstated, `EV-169` Replacement session planned, `EV-177` Activity logged by hand, `EV-179` Session completion undone | `CMD-107` Adjust daily target |
| `POL-50` | When the local day ends, freeze its target | `EV-194` Local day ending | `CMD-108` Freeze daily target |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-25` | Body goal progress: weight and body fat trend, planned and real rate, expected date, maintenance estimate, paused days | `EV-141`, `EV-145`, `EV-146`, `EV-147`, `EV-189`, `EV-190`, `EV-191`, `EV-192`, `EV-193` | `POL-47`, `POL-48`, Athlete before `CMD-101` Set body goal |
| `RM-26` | Special days: taper, carb loading, race, expedition, recovery, open injury or illness | `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-75`, `EV-81`, `EV-82`, `EV-83`, `EV-86`, `EV-92`, `EV-96`, `EV-104`, `EV-105`, `EV-107` | `POL-49` |
| `RM-27` | Day's training: sessions with class, minutes, and planned or actual kcal | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-75`, `EV-169`, `EV-179` | `POL-49` |
| `RM-28` | Day's target: the values, with the reason for its adjustment | `EV-139`, `EV-140`, `EV-147` | Athlete, before `CMD-100` Set base target |

## External systems

None. Garmin's active kcal arrives with the activity ([session-to-load](session-to-load.md)).

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-35` | Can a body goal set the calorie target? | Yes: reduction, recomposition, gain or maintain, with a target weight or body fat %. The target is calculated and corrects itself each week; the athlete can revert it (2026-12-28). Affects F10, F16, F43. |
| `HS-36` | What happens to a deficit when training or health needs the energy? | It pauses around races and expeditions, and while injured or ill. A fixed floor limits it (2026-12-28). Affects F43. |
| `HS-37` | How are the last days before a race fuelled? | 10 g/kg of carbohydrate on each of the 2 days before a race over 90 min (2026-12-28). Affects F30, F34. |

The carbohydrate rule and table answer what `HS-15` left to this stage.

These small points weren't in the spec, and the model fills them as follows:

- The formulas, the protein and fat values, the 1.4 factor, the correction window and its 150 kcal step are our own choices.
- The BMI limit is our own safety rule.
- Recomposition keeps kcal at maintenance and relies on protein and strength training.
- A base target entered by hand ends the body goal.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-189` | Body goal set | Athlete | F43 |
| `EV-190` | Body goal ended | Athlete | F43 |
| `EV-191` | Body goal reached | `POL-48` | F43 |
| `EV-192` | Maintenance calories corrected | `POL-47` | F43 |
| `EV-193` | Maintenance correction reverted | Athlete | F43 |
| `EV-194` | Local day ending | Clock: 23:59 local | F34 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-100` | Set base target | F10, `EV-139`, `EV-190` |
| `CMD-101` | Set body goal | F43, QA6, `EV-189` |
| `CMD-102` | End body goal | F43, `EV-190` |
| `CMD-103` | Calculate base target | F10, F43, `EV-139` |
| `CMD-104` | Correct maintenance calories | F43, `EV-192` |
| `CMD-105` | Revert maintenance correction | F43, `EV-193` |
| `CMD-106` | Complete body goal | F43, `EV-191` |
| `CMD-107` | Adjust daily target | F30, F34, F43, `EV-140` |
| `CMD-108` | Freeze daily target | F34, `EV-147` |
| `CMD-109` | Log in-race fuelling | F30, F34, `EV-144` |
| `POL-46` | When the body goal or maintenance changes, calculate the base target | `EV-189`, `EV-190`, `EV-191`, `EV-192`, `EV-193` → `CMD-103` |
| `POL-47` | When a week has passed, correct the maintenance calories | `EV-185` → `CMD-104` |
| `POL-48` | When the weight average reaches the target, complete the goal | `EV-145`, `EV-146` → `CMD-106` |
| `POL-49` | When a day's training, race, health, base or weight changes, recalculate | `EV-22`, `EV-23`, `EV-24`, `EV-81`, `EV-82`, `EV-83`, `EV-86`, `EV-92`, `EV-96`, `EV-104`, `EV-105`, `EV-107`, `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-64`, `EV-65`, `EV-73`, `EV-74`, `EV-75`, `EV-139`, `EV-145`, `EV-146`, `EV-165`, `EV-171`, `EV-169`, `EV-177`, `EV-179` → `CMD-107` |
| `POL-50` | When the local day ends, freeze its target | `EV-194` → `CMD-108` |
| `RM-25` | Body goal progress | `EV-141`, `EV-145`, `EV-146`, `EV-147`, `EV-189`, `EV-190`, `EV-191`, `EV-192`, `EV-193` |
| `RM-26` | Special days | `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-75`, `EV-81`, `EV-82`, `EV-83`, `EV-86`, `EV-92`, `EV-96`, `EV-104`, `EV-105`, `EV-107` |
| `RM-27` | Day's training | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-57`, `EV-59`, `EV-60`, `EV-75`, `EV-169`, `EV-179` |
| `RM-28` | Day's target | `EV-139`, `EV-140`, `EV-147` |
| `AGG-BodyGoal` | Body goal | `CMD-101`, `CMD-102`, `CMD-104`, `CMD-105`, `CMD-106` |
| `AGG-BaseTarget` | Base target | `CMD-100`, `CMD-103` |
| `AGG-DailyTarget` | Daily target | `CMD-107`, `CMD-108` |
| `EV-189` | Body goal set | F43 |
| `EV-190` | Body goal ended | F43 |
| `EV-191` | Body goal reached | F43 |
| `EV-192` | Maintenance calories corrected | F43 |
| `EV-193` | Maintenance correction reverted | F43 |
| `EV-194` | Local day ending | F34 |
| `HS-35` | Can a body goal set the calorie target? (resolved) | F10, F16, F43 |
| `HS-36` | What happens to a deficit when training or health needs the energy? (resolved) | F43 |
| `HS-37` | How are the last days before a race fuelled? (resolved) | F30, F34 |
