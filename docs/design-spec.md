# CrossPeak: Design spec

**Date**: 2026-12-24
**Status**: approved by the owner (2026-12-24). **Amended 2026-12-27**: hotspots HS-03, HS-04 and HS-08 to HS-23 answered in stage 2 (PA-530); features F37–F42 added; the iCal feed dropped. **Amended 2026-12-28**: gaps HS-24 to HS-37 answered in stage 3 (PA-531), F43 (body goal) added, Maintenance volume, drift tests and the carbohydrate rule decided, and the F26, F29, F32 and F34 tables filled.
**Pipeline stage**: 1 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: Meal Math design spec (2026-11-24, draft, now [`reference/meal-math-design-spec-2026-11-24.md`](reference/meal-math-design-spec-2026-11-24.md)); meal-math ADR-0001–0005; `platform` ADR-0002, 0004, 0005, 0007; research report ([`reference/cross-training-research.md`](reference/cross-training-research.md))
**Mode**: retrofit (design pipeline §5), because the app already has Meal Math code
**Jira**: PA-528, amended in PA-530 and PA-531 (epic PA-527)

## Goal

CrossPeak plans one athlete's whole week across running, trail and sky running, hiking, mountaineering, climbing, gym strength and cycling, and it plans the meals that fuel that training. It is one app with two parts: **Training** (new) and **Nutrition** (today's Meal Math).

- **Training** decides what to do each day and why. It builds a periodized plan toward goal events (half marathon, marathon, trail races, mountain expeditions). It adapts that plan to readiness, missed sessions, conditions (season, weather, air quality, avalanche danger), injuries and a weekly session budget.
- **Nutrition** keeps every Meal Math feature and adds training-aware daily targets (F34).
- **Garmin** stays the recording device. The app reads data through the Garmin Connect Personal API and puts planned workouts on the watch through intervals.icu.
- **Starting point**: the owner follows a Garmin Coach running plan today. At first CrossPeak treats that plan as the authority for running and plans everything else around it. Later, CrossPeak's own running planner replaces it.

The app gives training advice. It does not make medical or avalanche-safety decisions.

## Users

- **Athlete**: the owner, and in practice the only user. The athlete plans, logs, checks in and reviews everything.
- The app is built as a **multi-tenant SaaS**, like every portfolio app:
  - every row is tenant-scoped;
  - sign-in uses the shared Entra External ID tenant (`platform` ADR-0002);
  - it is **free**;
  - **self-service sign-up is disabled**.
- The gym coach is not a user. Coach sessions are fixed appointments in the athlete's plan.

## Decisions and constraints

| Topic | Decision |
| --- | --- |
| Relation to Meal Math | **One app, two modules** (Training, Nutrition) in one modular monolith, with one iOS app and one web app. Meal Math's spec, ADRs and code become the Nutrition module. Everything is renamed to CrossPeak: repo, solution, namespaces, images, Azure resources, Entra registrations, GitHub variables and the Jira label. This goes through an ADR ([ADR-0006](adr/0006-merge-into-crosspeak-and-rename.md)) and Jira tasks. |
| Users | Only the owner. Built **multi-tenant**: `TenantId` on every aggregate, tenant taken from the token, shared Entra External ID tenant, self-service sign-up disabled. No coach role. |
| Planner | A **deterministic rules engine** builds and adapts the plan, and every rule is unit-tested ([ADR-0008](adr/0008-deterministic-rules-engine-for-planning.md)). An optional LLM layer could explain changes and draft race strategies (deferred, HS-02). It never decides the plan. |
| Running plan in v1 | **Garmin Coach** stays the running plan. The owner enters its weekly pattern (run days, long-run day, key sessions). CrossPeak schedules everything else around it and reconciles the pattern with completed runs. |
| Garmin tier | **Personal API only** (free, own data, read-only). No Starter or Enterprise application. |
| Workouts to the watch | **intervals.icu** acts as a bridge. Its API creates planned workouts, and its official Garmin link pushes the next ~7 days to the Garmin calendar. A FIT workout file export is the fallback (F32, [ADR-0007](adr/0007-garmin-personal-api-and-intervals-icu-bridge.md)). |
| Load metric | **Session-RPE × minutes** for every sport, plus HR-based load where Garmin provides it. Separate counters track finger-intensive sessions and leg-damaging descents. No ACWR "sweet spot" gating. |
| Medical stance | A training-support tool, not a medical device. A recorded clinician sign-off gates progress after high-risk injuries. Red-flag symptoms show a "see a clinician" alert and pause the affected sport. |
| Avalanche stance | Bulletins only **restrict** planned winter sessions, and the check fails closed if a bulletin is missing or stale. The app never shows "safe" or "go". |

## Scope

Each feature has acceptance criteria that can be verified.

- Every number in F17–F43 is a tenant setting unless it is marked *(fixed)*. *(default)* marks a value that the research report doesn't settle and that the owner may want to tune first.
- Most training thresholds are expert opinion, so all of them are adjustable.

### Conventions used by all features

**Dates and weeks.**
- All dates are local dates in the tenant's IANA time zone.
- A training week runs Monday 00:00 to Sunday 24:00 local.
- An activity belongs to the local date it starts on.
- Overnight HRV and sleep belong to the date the sleep ends.
- While a travel period is active (F39), dates follow the trip's time zone instead. Past days are never re-dated.

**Session classes.** Every planned and completed session has an intensity class:

`Rest` < `Recovery` < `Easy` (below AeT, Z1–2) < `Moderate` (tempo, Z3) < `Hard` (threshold, VO2max, max strength, limit bouldering, a weighted ME carry)

- **Key session**: a session that is priority 1 or 2 in F20.
- **Heavy lower-body**: squat, deadlift or step-up at ≥ 80% e1RM, or a weighted carry.
- **Finger-intensive**: hangboard, campus, or bouldering/lead within 2 French half-grades of the athlete's max *(default)*. For example, with a max of 6c it starts at 6b. ARC and easy top-rope don't count.
- **Mountain day**: a hike, mountaineering or ski-touring session with ≥ 1000 m ascent or ≥ 4 h *(default)*.
- **Downgrade one level**: the session moves one class down (Hard → Moderate → Easy). It keeps its sport, and its duration doesn't grow.

**Rule strength.** Rules in F19–F23, F26 and F31 are tagged **[hard]** or **[soft]**:
- the planner never breaks a hard rule. The athlete can, with a manual edit, after a warning (F35);
- soft rules are satisfied in the order they are listed;
- if no week satisfies every hard rule, sessions are dropped in reverse F20 priority until one does, and each drop records the rule that caused it;
- every planned session has a start time inside an availability window (F21).

### Nutrition features (F1–F16, from the Meal Math spec)

#### F1. Ingredient catalog (prerequisite for recipes)

- Create, edit and archive ingredients. Each one has:
  - a name;
  - a base unit (`g` or `ml`);
  - kcal, protein, carbs and fat **per 100 base units**;
  - an optional `gramsPerPiece` (or `mlPerPiece`), so you can enter “2 eggs”.
- An archived ingredient can’t be added to new recipes. Existing recipes and inventory that use it keep working.
- Names are unique per tenant, ignoring case.

#### F2. Add recipe

- Fields:
  - name and description;
  - **servings** (≥ 1);
  - ingredient lines: ingredient, quantity, and unit ∈ {base unit, `piece` if the ingredient defines a piece size}.
- The app computes and shows total and **per-serving** kcal, protein, carbs and fat.
- Recipe edits are not versioned. Instead, each meal already eaten keeps a **nutrition snapshot** (see F6), so editing a recipe never changes history.

#### F3. Remove recipe

- Removing a recipe **archives** it (soft delete). It disappears from pickers and lists.
- If future planned meals use the recipe, the user sees them and chooses to **remove those meals too** or **cancel**. Eaten or past meals stay, kept by their snapshot.

#### F4. Schedule meal

- A scheduled meal has a **date**, a **slot** and a **source**:
  - `Recipe`: a recipe plus a portion in servings (e.g. 1.5).
  - `Leftover`: a portion from an existing cooked batch (F11).
  - `Catering`: name, provider, and kcal and macros entered by hand (F7).
- Slots are configurable per tenant. The defaults are Breakfast, Second breakfast, Lunch, Snack and Dinner. One slot can hold several meals.
- Meal status: `Planned` → `Eaten` | `Skipped`.

#### F5. Remove meal schedule

- Deletes a `Planned` meal. An `Eaten` meal can be reverted to `Planned` (undo), but the app doesn’t delete it silently.
- Removing a planned `Leftover` meal frees its reserved portion back to the batch.

#### F6. Cooked / eaten tracking

- **Mark eaten**: stores a nutrition snapshot (kcal and macros for that portion) on the meal and counts it in “actual” intake.
- **Cook** (recipe meals only): you confirm the batch size, which defaults to the recipe’s servings. The app:
  1. deducts the scaled ingredient quantities from inventory, oldest expiry first (FEFO). If stock is short, you’re warned and the inventory floors at 0;
  2. creates a **cooked batch** for the servings not taken by this meal (F11).
- Cooking and eating are separate actions, because you can cook on Sunday and eat on Monday. A “cooked & eaten” shortcut does both.

#### F7. Catering meals and choice reminder

- **Catering provider**: a name, plus a **choice deadline in days**. For example, 3 means you must choose the menu at least 3 days before delivery.
- **Catering order**: provider, date range and covered slots. This is the period you paid for.
- A reminder fires for every covered day that has **no catering meal entered yet**:
  - it fires on `deliveryDate − deadlineDays`, at the tenant’s reminder time (12:00);
  - one reminder covers all days due on that date, e.g. “Choose your Maczfit menu for Thu 27 Nov”.
- A day's reminder resolves when either:
  - a catering meal is entered for each covered slot of that day; or
  - the day is marked “chosen, details later”.

#### F8. Nutrition of a scheduled meal

- Every meal card shows kcal, protein, carbs and fat for its portion.
  - Recipe and leftover meals are computed live from the current recipe until eaten, then taken from the snapshot.
  - Catering meals use the entered values.

#### F9. Daily calories and macros

- For each day the app shows three totals: **Planned** (all non-skipped meals), **Eaten** (eaten meals only) and **Target** (the F34 training-adjusted target). For kcal, protein, carbs and fat it shows the difference from target and the % of target.
- A week view shows the same numbers per day, plus a weekly average.

#### F10. Daily targets

- Targets: kcal, protein g, carbs g, fat g. Each macro is optional.
- The athlete enters them, or a body goal calculates them (F43).
- Targets are **effective-dated**. A new target applies from a chosen date onward, and each past day is compared against the target in force on that day.

#### F11. Servings and leftovers

- A **cooked batch** records:
  - the recipe;
  - the cooked date;
  - the servings remaining;
  - an expiry date (default: cooked date + 3 days, editable).
- A batch shows up in the fridge view and can be scheduled as `Leftover` meals. Scheduling reserves servings and eating consumes them.
- Batches near expiry trigger the expiry reminder (F15).

#### F12. Shopping list

- You generate the list for a **date range**, defaulting to the next 7 days.
  - Required quantity per ingredient = the sum over `Planned` recipe meals in range that **aren’t cooked yet**, scaled by portion.
  - If a recipe is scheduled for several meals, the app assumes one batch per meal.
- Net quantity = required − usable inventory. Inventory counts as usable when it doesn’t expire before the meal date that needs it (FEFO projection, see F14).
- The list holds two kinds of lines:
  - generated lines, each with a "why" (the meals that need it);
  - **manual lines** (free text or an ingredient).
- You can tick lines off. Regenerating the list keeps manual lines and ticks.
- Optional: ticking an ingredient line offers “add to fridge”, with quantity and expiry pre-filled.

#### F13. Fridge inventory

- Inventory lots: ingredient, quantity (base unit or pieces), optional expiry date, added date. One ingredient can have several lots with different expiries.
- You can add, edit, consume (manual adjustment) and discard lots.
- Cooking (F6) consumes lots automatically. Cooked batches (F11) are listed alongside the lots.

#### F14. Missing-ingredient reminder

- A daily job projects inventory forward over a **look-ahead horizon** (default 3 days, per tenant):
  - it walks planned, uncooked recipe meals in date order;
  - it consumes inventory FEFO;
  - it skips lots that expire before the meal date.
- Any shortfall produces one grouped notification, e.g. “Missing for Wed dinner (Chili): 300 g minced beef, 1 onion”. The app doesn’t repeat a reminder for the same shortfall unless the shortfall changes.

#### F15. Expiry reminder

- A daily job checks inventory lots and cooked batches that expire within a **warning window** (default 2 days, per tenant).
- It sends one grouped notification per day, which notes whether each item is already planned to be used.

#### F16. Body weight (Garmin Connect)

- The app imports daily weight from the Garmin Connect Personal API. A manual weight entry is the fallback. If both exist for the same date, the Garmin value wins.
- Body fat % is imported with the weight when Garmin has it (from a Garmin scale), or entered by hand. It is shown as an estimate.
- The weight chart sits next to daily kcal adherence (e.g. a 30/90-day view).
- It shares the Garmin connection with F32.

### Training features (F17–F33)

#### F17. Athlete profile and zones

- The profile stores:
  - max HR, resting HR, LTHR and aerobic threshold HR (AeT);
  - threshold pace, VDOT and VO2max;
  - body weight and body fat % (from F16), height, birth date and sex (F43);
  - climbing grades (boulder, lead), climbing start date, and a hang-test log (edge size, seconds).
- Profile values come from three sources, and each value keeps its source and date:
  - **Garmin**: every profile value the Personal API provides is applied automatically on import. Which ones it provides (max HR, resting HR, VO2max, LTHR, threshold pace) is settled by HS-05.
  - **Manual**: the athlete can enter or correct any value, including one copied from Garmin Connect that the API doesn't provide.
  - **Lab test**: the athlete records a professional test with its date and any of VO2max, max HR, LTHR, AeT and threshold pace.
- A newer value replaces an older one, with one exception: Garmin doesn't overwrite a lab value that is still valid. It is shown as a suggestion instead, until the athlete accepts it or removes the lab value.
- A lab value is valid for 12 months from the test date *(default)*. When it expires, the latest Garmin value is applied automatically. If Garmin provides none, the lab value stays in use and is marked as expired.
- Each automatic change is shown with its old and new value, and the athlete can revert it.
- Zones are derived from the profile (HR as a % of LTHR, and Daniels E/M/T/I/R paces). Like nutrition targets, they are effective-dated: when a profile value changes, planned sessions from tomorrow use the new zones, and past sessions keep theirs.
- An **AeT drift test** can be logged: a steady 40–60 min effort. The app compares the HR drift between the two halves and proposes:
  - drift < 3.5%: AeT +3 bpm;
  - drift > 5%: AeT −3 bpm;
  - otherwise: keep the current AeT *(default step size)*.

  While a lab AeT is valid, the lab value stays in use until the athlete accepts the proposal.
- The **AeT/LT gap test** passes when AeT HR ≥ 90% of LTHR *(default)*.
- A retest reminder is sent 5 months after the last threshold test. An AeT drift test counts, and so does a lab test that measured AeT, LTHR or threshold pace. A lab test of VO2max or max HR alone doesn't.

#### F18. Goals and events

- A goal has:
  - a type: `RoadRace`, `TrailRace`, `SkyRace`, `Expedition`, `ClimbingGrade` or `Maintenance`;
  - a date or date range;
  - a priority: **A**, B or C;
  - targets: finish time, vert, altitude, grade.
- At most one A goal per 8-week window. A second A goal inside 8 weeks is rejected with a message.
- Only A goals get a full taper. B races get a mini-taper (3 days at −30% volume) and C races get 1 easy day *(defaults)*.
- Expedition goals also store max altitude, pack weight, approach days, and an itinerary (a list of day, sleeping altitude and activity) for F31.
- Changing a goal's date or priority, or deleting the goal, re-plans from tomorrow (F35).
- After an A goal:
  - the athlete records a result;
  - the plan inserts a 1-week *(default)* recovery block (F31's longer block after an expedition);
  - then it switches to `Maintenance` until the next A goal.
- With no A goal at all, the plan is `Maintenance`: the base-phase structure, repeated in mesocycles. Its volume keeps growing under the F19 limits, bounded by the session budget, availability and the long-run cap.

#### F19. Plan generation (rules engine)

- The plan is built backwards from the A goal: base → build → peak → taper.
  - Plan length and taper per goal type come from a defaults table. Known values: marathon 18 weeks; half marathon 12 weeks (taper 7–10 days); 8000 m expedition 24 weeks. *(Default)* values:

    | Goal type | Plan | Taper |
    | --- | --- | --- |
    | Trail race, sky race | 16 weeks | 10 days |
    | Expedition below 8000 m | 16 weeks | 7 days |
    | Climbing grade | 10 weeks | the last week is a rest week |

  - If the lead time is shorter than the default, base is shortened first, then build. The taper is never shortened.
- "Race phases" means build, peak and taper. "Base phases" means base and `Maintenance`.
- Mesocycles are 3 load weeks + 1 recovery week *(default; 2:1 selectable)*. A recovery week cuts volume by 30% *(default; expert opinion)*.
- Running volume is measured in minutes:
  - [soft] the easy share is 80% ± 2 of running minutes per mesocycle;
  - [hard] weekly volume rises at most +7.5% per week *(default; research range 5–10%)*, and week n ≤ 1.30 × week n−2. Both compare load weeks only: recovery and taper weeks are skipped, so the first week after recovery is measured against the last load week. The base is the minutes actually completed, or the planned minutes for weeks not run yet. During an injury return the F26 limits replace both caps;
  - [hard] in any week, at most one of {running minutes, weekly vert, minutes at `Moderate` or harder} rises.
- [hard] Long run ≤ min(30% of weekly running minutes, 150 min). In weeks with 2 or 3 runs the share is 50% *(default)*.
- Taper: 8–14 days for a marathon, with volume cut by 41–60% *(default 50%)*, and intensity and frequency kept.
- Mountain goals add:
  - vert progression: weekly vert rises from 50% to 90–100% of the goal's biggest day, by at most +10% per week;
  - weighted carries: only after the AeT/LT gap test passes, once a week, with a pack of 5–10% of body weight rising to the goal load. Each week either weight or vert goes up, never both;
  - back-to-back long days in the last block.
- Every generated session carries a **reason**, e.g. "Long run: marathon build week 3, ≤ 30% of volume".
- The same inputs always produce the same plan.

#### F20. Weekly session budget

- The athlete sets sessions per week (and optionally hours), with overrides for specific weeks, e.g. "busy week: 3 sessions".
- When the budget is lower than the plan, sessions are kept in this fixed priority order, and the lowest-priority sessions are dropped first *(order is expert opinion; editable)*:
  1. the goal's key session (quality run, long run or ME carry);
  2. the second key session;
  3. strength once a week;
  4. climbing;
  5. easy volume.
- Fixed sessions (F21) and locked sessions (F35) always count against the budget and are never dropped. If they alone exceed the budget, the planner adds nothing and shows an over-budget warning.
- A coach session counts as one strength session for F20 and F27.
- The minimum effective dose (2 runs a week with intensity, 1 heavy strength session a week) is kept only if it fits the budget. The budget wins.
- Missed sessions are **never crammed** into later days. The week is re-planned instead (F35).

#### F21. Fixed appointments, availability and the Garmin Coach pattern

- Recurring fixed sessions each have a day, time and duration: coach gym sessions, climbing-gym slots, group runs. The planner never moves them; it plans around them.
- The athlete sets weekly availability windows for each day. [hard] Sessions are planned only inside them.
- A fixed appointment can be cancelled or moved for one date without changing its recurrence. Editing a recurrence applies from a chosen date and re-plans from then.
- **Garmin Coach pattern**: the athlete enters the current Garmin Coach plan’s run days, long-run day and quality days.
  - These become fixed running sessions until CrossPeak’s own running planner (F19) takes over.
  - Completed Coach runs are matched on import (F32).
  - CrossPeak can't change a Coach run on the watch. F23 and F24 therefore only advise on Coach runs ("Garmin Coach: intervals; CrossPeak advises: easy").
  - Injury, illness and red flags (F26) go further: the Coach run is marked "do not run" in CrossPeak, cancelled and replaced with a substitute, and the athlete skips it on the watch.
  - Ending the Coach pattern is an explicit athlete action. From its end date F19 plans running, and the app tells the athlete to stop the Garmin Coach plan.

#### F22. Sport spacing and interference rules

- [hard] No heavy lower-body strength within 48 h before a key run or mountain day *(default; expert opinion)*.
- [hard] If strength and a `Hard` run fall on the same day, they start ≥ 6 h apart. If that isn't possible, they move to separate days.
- Climbing:
  - [hard] at most 2 finger-intensive sessions a week, ≥ 48 h apart;
  - [hard] hangboarding is offered only after 1 year of climbing (F17 start date) and a logged 10 s hang on a 20 mm edge.
- [hard] Each weighted carry is followed by ≥ 3 days with nothing above `Easy` for the legs.
- [soft] `Hard` sessions are grouped on the same or adjacent days ("keep hard days hard").

#### F23. Conditions-aware scheduling

- Each activity type has condition rules:
  - a season window (e.g. ski touring Dec–Apr);
  - max AQI;
  - a temperature range and wind chill;
  - rain or thunderstorm;
  - daylight;
  - max avalanche danger level per aspect and elevation.
- Default values come from the research report's environment table (temperature, wind chill below −15 °C for hard sessions, thunderstorm, daylight).
- Each outdoor session uses its own location if one is set, otherwise the tenant's home location.
- Forecasts for the next 72 h are refreshed every 3 h (QA3). A session that breaks a rule gets a **swap proposal**:
  - an indoor alternative (treadmill, gym, climbing wall);
  - a different day;
  - or a different outdoor area.
- **Smog** (European AQI, or GIOŚ where it is worse). Smog rules are recommendations, never blocks:

  | Band | Action |
  | --- | --- |
  | Poor | Outdoor `Hard` and long sessions get an indoor proposal |
  | Very poor | All intensity indoors; outdoor easy ≤ 60 min |
  | Extremely poor | Indoor-only proposal |

- **Heat** (WBGT):

  | WBGT | Action |
  | --- | --- |
  | 23–28 °C | Targets switch from pace to HR |
  | 28–30 °C | No outdoor intervals or long runs; easy runs < 45 min |
  | ≥ 30 °C | Indoors |

  Race-day plans adjust pace targets (F30).
- **Avalanche**:
  - ski-touring and winter-mountaineering sessions carry an athlete-entered EAWS region, elevation band and aspects;
  - until a bulletin covering the session date is published, the session is `AwaitingBulletin`, shown as "avalanche danger unknown";
  - the check runs when that bulletin is published, and again on the morning of the session;
  - [hard] *(fixed)* the session is flagged "not planned", cancelled and replaced on the same day by a session without avalanche exposure, if one fits, when either:
    - the danger for its region, elevation and aspect exceeds the athlete's limit (default ≤ 2; the same limit for every session, guided or not); or
    - on the session day, no bulletin covers it, or the bulletin is older than 24 h;
  - a session that was ruled out stays ruled out when a newer bulletin is back within the limit. The app tells the athlete, who can reinstate it. That removes the replacement;
  - *(fixed)* the app never shows a slope or day as “safe”;
  - regions: Polish and Slovak Tatras, all Beskidy ranges, all Alpine countries;
  - winter trips are a future goal.

#### F24. Daily readiness and adjustment

- Each morning the app imports HRV, resting HR, sleep and Body Battery from Garmin.
- The baseline is the mean and SD of daily lnRMSSD over the previous 42 days (range 28–60).
- If the 7-day rolling lnRMSSD is outside the baseline band (mean ± 0.5 SD), in either direction (Javaloyes), that day's `Hard` and `Moderate` sessions are downgraded one level. Locked, hand-edited and fixed sessions aren't changed: they only get advice.
- [hard] *(fixed)* Readiness never adds intensity.
- There is no gating:
  - until 21 days of HRV data exist;
  - while an F31 itinerary is active, or for 7 days after it ends;
  - on a day with no HRV imported by the session's start.
- **Sleep** is shown and gives advice. It never changes the plan:
  - last night's sleep is on the Today view and in the morning brief (F40);
  - a history view shows duration, sleep score, stages, time asleep and awake with their regularity, 7-day averages, and the shortfall against the sleep goal;
  - the athlete sets a sleep goal, 8 h a night *(default)*;
  - sleep is poor when last night was at least 2 h below the goal, or the 7-day average is at least 1 h below it *(default)*. Today's `Hard` and `Moderate` sessions then get the advice to go easier;
  - there is no advice while an F31 itinerary is active, or for 7 days after it ends;
  - it comes only from Garmin. A night without data is shown as missing.
- Body Battery is shown, not used in rules.
- The athlete can always override for that day and log a reason.
- A daily subjective check-in records soreness, mood and a pain map (the pain map feeds F26).

#### F25. Load and fatigue tracking

- Every completed session gets a load: session-RPE (CR-10, 0–10) × minutes, plus HR-based load from Garmin when present.
  - The app asks for RPE after each match or import. While an injury is open, it also asks for the highest pain during the session in each injured region (F26).
  - Without RPE, load is the HR-based load only, flagged "no RPE".
- Weekly views show:
  - total load and its week-to-week change;
  - monotony and strain;
  - load per sport;
  - the easy/hard distribution (minutes below and above AeT HR).
- The acute:chronic ratio “sweet spot” is not used as an injury signal.
- A **body-region fatigue map** is fed by every sport:
  - legs, from running and descents;
  - posterior chain, from carries;
  - fingers and forearms, from climbing;
  - upper body, from gym work.
- Cycling and hiking feed the legs too. Each region has a score from 0 to 100 that decays exponentially with a 48 h half-life *(default)*, and it counts as "fatigued" at ≥ 60 *(default)*.
- F22 and F27 use the map. Its coefficients per sport and region start as expert estimates.

#### F26. Injury and illness management

- **Report an injury**:
  - body region;
  - type, from a catalogue: Achilles, plantar fascia, patellofemoral, ITB, shin, bone stress (with site), hamstring, ankle sprain, finger pulley grade I–IV, elbow, shoulder, back, other;
  - date and severity;
  - whether a clinician diagnosed it.
- Injury states: `Active` → `InReturn(stage n)` → `Resolved`. An injury can be edited, or deleted if it was entered by mistake.
- Each injury type maps to a **return protocol**: the affected sports, the allowed substitutes (cycling, deep-water running, elliptical, upper-body gym), the gated stages and the gate to advance each stage.
  - The protocol table, one row per catalogue type, is in [`injury-and-return.md`](design/eventstorming/injury-and-return.md#return-protocols-f26).
  - For "other", the athlete picks the affected sports.
  - With several injuries, the strictest restriction applies for each sport.
- **Running return**:
  1. Start gate: 30 min of pain-free walking, 20–25 single-leg calf raises, and 200–250 pain-free hop contacts.
  2. Walk/run ladder: 4:1 → 3:2 → 2:3 → 1:4 → 30 min continuous, with a rest day between runs. Each run has 6 repetitions. A step advances after 2 clean runs, the last one after 3 *(default)*.
  3. Then +10% volume per week. From the ladder until the injury is resolved, these limits replace the F19 growth caps.
  4. Hills and speed come back at 50–60% of pre-injury volume (the 4-week average before the injury date); normal training resumes at 75–80%.
- **Pain rule**: pain ≤ 3/10 during the session, settled by the next morning *(default, the stricter variant; 5/10 selectable for tendinopathy)*.
  - Pain above the limit, or a higher weekly peak pain than the week before, regresses the athlete one stage.
  - [hard] Bone stress progresses only when pain-free.
- [hard] *(fixed)* High-risk injuries need a recorded clinician clearance before the next stage unlocks: bone stress at the femoral neck, anterior tibia, medial malleolus, talus, navicular, base of the 2nd metatarsal, 5th metatarsal or sesamoids, and pulley grade III–IV.
- Check-in pain ≥ 4/10 in the same region on 2 days, with no injury reported, prompts "report an injury?".
- **Illness**:
  - [hard] *(fixed)* fever or below-neck symptoms mean no training;
  - after that, a graded return over ≥ 4 stages of at least 1 day each: 15 min easy → 30 → 45 → 60 min, capped at < 70% HRmax in stage 1 and < 80% after;
  - if symptoms come back, the athlete drops one stage and needs 24 h symptom-free before progressing.
- Substitutes keep intensity. For example, if running is off, the plan keeps the intervals on the bike to preserve fitness.
- Red flags (night pain, bone pain when walking, numbness, a finger "pop" with bowstringing, new bladder or bowel problems or saddle numbness, chest pain after illness, palpitations, fainting) show a "see a clinician" alert and pause the sport. *(fixed)* The pause ends only when a clinician clearance is recorded.

#### F27. Strength workouts

- An exercise library, with equipment profiles per gym. Each exercise tracks sets, reps, load, RIR and an estimated 1RM.
- The generator:
  - plans 2 sessions a week in base phases (4–10RM, 2–3 sets) and 1 heavy session a week in race phases;
  - avoids fatigued body regions (F25) and heavy leg work before key days (F22);
  - in any week with planned climbing, adds a 15-min antagonist and core block to the 2 nearest strength or climbing sessions *(default)*;
  - progresses load from e1RM and RIR. The method is chosen at stage 5.
- Coach sessions are fixed appointments without exercise detail.
  - Their load comes from the Garmin strength activity when one is recorded, otherwise from the RPE check-in.
  - The fatigue map treats them as full-body strength.

#### F28. Climbing log

- Log sessions as bouldering, top-rope, lead or hangboard, with grades, sends, attempts and session RPE. Hangboard sessions also log edge size, added weight and hang times.
- Finger-intensive sessions feed the finger fatigue counter (F22, F25).
- A manual log can be attached to an imported Garmin climbing activity, so the same session isn't counted twice.

#### F29. Mobility

- A mobility self-test gives each area a score from 0 to 3 *(default scale)*: shoulders, overhead, thorax, hips, posterior chain, ankles, wrists and fingers.
- There are three routine types, each lasting 8 or 12 minutes, as the athlete chooses:
  - **Daily**: offered every day, including rest days, for the 2 lowest-scoring areas.
  - **Activation**: offered before each training session, with dynamic movements for the areas that session uses.
  - **Recovery**: offered after each completed session, for the areas it loaded. It is based on what was actually done, so an unplanned activity gets one too.
- A table maps each sport and session type to its activation and recovery areas, for example a downhill run to hips, posterior chain and ankles, and bouldering to shoulders, thorax and wrists. It is in [`strength-climbing-mobility.md`](design/eventstorming/strength-climbing-mobility.md#mobility-area-table-f29).
- Routines come from a seeded library, each tagged with its type, its areas and the sessions it suits. The library is seeded from an open-licensed exercise dataset, chosen in spike PA-544 (HS-16).
- Painful movements can be excluded.
- Mobility never counts against the session budget (F20). A skipped routine is never marked as missed and never triggers a re-plan (F35).

#### F30. Race strategy

- For a race with a GPX course, the app produces:
  - segments by gradient;
  - a target effort or pace per segment, grade-adjusted for trail;
  - an even-effort default;
  - cut-off checks.
- A fuelling plan:
  - carbohydrate per hour by expected duration: < 1 h: 0 g; 1–2 h: 30 g; 2–2.5 h: 60 g; > 2.5 h: 90 g of glucose + fructose;
  - fluid = sweat rate (athlete-entered, or from a logged sweat test) minus 2% of body mass, spread over the duration;
  - sodium 500 mg per litre *(default)*;
  - carb loading: for a race with an expected finish over 90 min, 10 g/kg of carbohydrate *(default; adjustable from 10 to 12)* on each of the 2 days before it. The kcal target rises to match (F34);
  - gut training on long runs from 10 to 6 weeks before the race.
- The target pace is adjusted for heat from the race-day forecast.
- A finish-time prediction is shown with its inputs (recent races, training volume). Riegel 1.06 is shown alongside only as a reference, because it underestimates recreational marathons. The model is chosen at stage 5.

#### F31. Altitude and expedition planning

- An acclimatization itinerary check on the F18 itinerary, above 3000 m. A night is flagged if:
  - its sleeping gain is > 500 m; or
  - it ends a run of more than 4 nights without a no-gain night.
- While an itinerary is active, F24 gating is paused.
- A post-expedition return block: 2–4 weeks of reduced load *(default; weak evidence)*.
- An expedition cut short ends on the date the athlete records. The return block starts the next day at 2 weeks, and the athlete can shorten it. Cancelling before departure deletes the goal (F18) and adds no block.

#### F32. Garmin sync and workouts on the watch

- Nothing is imported until the athlete has given health-data consent (QA6).
- The app imports from the Garmin Connect Personal API:
  - activities (with FIT files) and daily summaries;
  - sleep, HRV, Body Battery and stress;
  - VO2max and weight.
- Import:
  - each import pulls a 7-day overlap and upserts by Garmin ID;
  - the first connection backfills 90 days *(default)*, enough for the F24 baseline and the F26 pre-injury volume;
  - an activity that disappears from a later overlap pull is marked removed, and its match is undone (if the API exposes deletions; HS-05).
- If the Garmin key is rejected, the connection becomes `Failed` and one push notification is sent. Manual entry and planning carry on with the data they have.
- Matching:
  - each activity is matched to a planned session on the same local date, with a sport from the [compatibility table](design/eventstorming/session-to-load.md#sport-compatibility-table-f32) and the closest planned start time;
  - otherwise it is recorded as unplanned;
  - the athlete can re-match or un-match;
  - without a Garmin activity, the athlete can log the session by hand (sport, start, duration, RPE), which completes it. A later import merges with that entry.
- Watch push:
  - planned run, bike and strength sessions with structure are pushed to intervals.icu, which puts them on the Garmin calendar (next ~7 days);
  - any change to a pushed session updates or deletes it on intervals.icu;
  - a push that fails 2 runs in a row marks the session "not on watch" and sends a push notification.
- A FIT workout file can be downloaded for any session.

#### F33. Plan explanations (deferred, HS-02; out of scope for this design pass)

- "Why did my plan change?" is answered from the rule trace.
- Race-strategy notes are drafted from the F30 output.

### Training-aware nutrition (F34)

#### F34. Training-aware daily targets

- The daily nutrition target = the base target (F10) + a training adjustment from that day's planned load. It switches to the actual load once the activity is imported.
  - **Kcal**: the session's Garmin active kcal, estimated from planned load until the activity is imported.
  - **Carbohydrate**: a g/kg table by session class and duration. The [table](design/eventstorming/daily-fuelling.md#carbohydrate-table-g-per-kg-of-body-weight-for-the-whole-day) gives an amount for the whole day, and the target is the higher of that and the base. Rest and `Recovery` days keep the base. The 2 days before a race over 90 min use the F30 carb loading.
- The day's target is frozen at 23:59 local; later imports don't change it (consistent with F10).
- Carbohydrate guidance scales with the day's duration and intensity. Race days use the F30 fuelling plan, and in-race fuelling is logged as a catering-type meal.

### Plan changes and notifications (F35–F36)

#### F35. Plan lifecycle, re-planning and manual edits

- PlannedSession states:
  - `Planned` → `Completed` (matched to an activity) | `Missed` | `Skipped` (by the athlete) | `Cancelled` (by a re-plan, or ruled out for safety by F21, F23 or F26). A session ruled out for safety never becomes `Missed`. One ruled out for avalanche returns to `Planned` when the athlete reinstates it.
  - Separate flags: `Modified` (downgraded or swapped, with the original kept), `AwaitingBulletin` and `NotPlanned-Avalanche` (F23), and `NotOnWatch` (F32).
  - A session becomes `Missed` when no activity has matched it by 12:00 the next local day *(default)*. A later import can still move it to `Completed`. While the Garmin connection is `Failed`, no session becomes `Missed`.
- Plans are versioned: every change creates a new version with a reason. Past days, and the current day after a session's start, are never changed.
- The athlete can move, resize, add, delete or lock any future planned session.
  - A locked session survives re-generation unchanged and counts as fixed for F20–F22.
  - A manual edit locks the session automatically. The athlete can unlock it.
  - A lock doesn't override safety: illness, red flags, a missing clinician clearance (F26) and avalanche flags (F23) still apply to a locked session.
- A manual edit that breaks a [hard] rule shows which rule it breaks. The athlete can keep the edit, and the override is recorded with the session. An edit that breaks one of the safety rules above is refused.
- Re-planning triggers. "Auto" means applied and shown with its reason. A proposal expires at the session start and leaves the original plan in place.

  | Trigger | Default | Horizon re-planned |
  | --- | --- | --- |
  | Avalanche (F23) | auto *(fixed)* | that session |
  | Red flag, injury, illness (F26) | auto | from today, for the affected sports |
  | Readiness (F24) | auto | today |
  | Weather, smog, heat (F23) | proposal | that session |
  | Missed session (F20) | auto | the rest of the week |
  | Goal change (F18), budget override (F20), fixed-appointment, settings or zone change (F17) | auto | from tomorrow |

  The owner confirmed these defaults on 2026-12-27 (HS-10).

#### F36. Training notifications

- Training notifications use Meal Math's channels (APNs, Web Push) and its `NotificationLog` deduplication.
- Each type has a trigger and a dedupe key, at most one per key per day:
  - swap proposal;
  - missed session;
  - readiness downgrade;
  - retest reminder;
  - red flag;
  - stage gate reached;
  - Garmin or intervals.icu sync failure;
  - avalanche "not planned", and danger back within the limit for such a session;
  - morning brief (F40).
- They go out at the tenant's reminder time, except red flags and sync failures, which go out immediately, and the morning brief, which has its own time (F40).

### Additions accepted in stage 2 (F37–F42)

The owner accepted these on 2026-12-27 (HS-03).

#### F37. Season planner view

- A 12-month timeline shows goals with their priority, plan phases, recovery blocks, travel periods, expeditions and each activity type's season window (F23).
- It is a view: goals and travel periods are edited through F18 and F39.
- Overlaps are marked, for example an A goal whose base phase was shortened because it starts too close to the previous goal.

#### F38. Gear and pack weight

- A gear item has a name, a weight in grams and an optional category. Items can be archived.
- A packing list belongs to an expedition goal or a mountain day: items with quantities, plus food and water in kg. The app shows the total pack weight.
- The expedition's packing-list total can be applied as the goal's pack weight (F18), which is the goal load of the weighted carries (F19). It is never applied silently, and applying it re-plans from tomorrow (F35).
- Each weighted carry records the pack weight actually carried.

#### F39. Travel and altitude mode

- A travel period has a start and end date, a destination, its IANA time zone, an optional sleeping altitude and the equipment available there.
- While it is active:
  - dates follow the destination's time zone (Conventions);
  - conditions (F23) use the destination's location;
  - the week's session budget (F20) drops to 50%, rounded up *(default)*, and sessions that need missing equipment are swapped or dropped;
  - [hard] nothing above `Easy` is planned on the arrival day, or on the day after when the time zone shifts by ≥ 3 h *(default)*.
- On days covered by an F31 itinerary, the itinerary sets the activity and the travel period only supplies the time zone and location.
- Adding, changing or deleting a travel period re-plans from tomorrow (F35).

#### F40. Morning brief

- One push each morning at 07:30 *(default)*, after the 07:00 import (QA3). It covers today's session and its reason, last night's sleep, the conditions, and the nutrition target (F34).
- It is sent on rest days too, and can be turned off.
- If the import failed or HRV is missing, the brief still goes out and says which data is missing.
- The push text carries no health details (QA6). For example, a readiness downgrade reads "Today: easy run (adjusted)", and the reason is shown in the app.

#### F41. Fitness-loss estimate

- While an injury or illness is active, the app shows an estimated VO2max loss as a range. It grows with the time since the last full training week, reaching about 4–14% after 4 weeks of full rest.
- Substitute training that keeps intensity (F26) lowers the estimate. The model is chosen at stage 5.
- If the estimate and the time left make an A goal's target unrealistic, the app proposes a new target or date. It never changes the goal itself.
- The estimate is labelled as an estimate, and no planning rule uses it.

#### F42. Goal retrospective

- When the athlete records an A goal's result (F18), the app creates a retrospective: target vs result, planned vs completed sessions and load per phase, missed sessions by reason, and injury and illness days.
- The athlete adds notes on what worked and what didn't.
- The figures are frozen when the retrospective is created. Notes stay editable.

### Additions accepted in stage 3 (F43)

#### F43. Body goal

- The athlete can set one active body goal: `Reduction`, `Recomposition`, `Gain` or `Maintain`, with a target weight, a target body fat %, or both.
- The app calculates the base target (F10) from it. Training kcal are still added on top (F34):
  - it estimates maintenance kcal from weight, body fat % if known, height, age and sex;
  - a reduction plans to lose 0.5% of body weight a week, and a gain to add 0.25% *(defaults)*. Recomposition and maintain stay at maintenance;
  - the protein, fat and carbohydrate rules are in [`daily-fuelling.md`](design/eventstorming/daily-fuelling.md#body-goal-f43-hs-35).
- **Weekly correction**: the app compares the weight trend with what was eaten, and corrects the maintenance estimate by at most 150 kcal *(default)*. The change is applied automatically and shown with its reason, and the athlete can revert it. Without enough weigh-ins and logged days, nothing changes.
- **The deficit pauses** in a taper, on carb-loading and race days, on an expedition, in the recovery block, and while an injury, illness or red flag is open. The target is then maintenance plus training.
- [hard] *(fixed)* Safety limits:
  - a planned loss is at most 1% of body weight a week;
  - without training kcal, a calculated target is at least 30 kcal per kg of lean mass;
  - a target weight below a BMI of 18.5 is refused.
- When the 7-day average reaches the target, the goal ends and the target moves to maintenance.
- Entering a base target by hand ends the goal, after a confirmation.

### Non-goals

- Garmin Starter/Enterprise tiers, direct Garmin Training or Courses API writes, and a Connect IQ watch app
- Coach or other user roles, sharing, and social features
- Direct GOWOD or Fitbod integration, since neither has an API; their useful features are rebuilt (F27, F29)
- Strava as a data source: its API has been paid since June 2026 and bans AI use
- Route planning, maps and 3D terrain, which Garmin Connect and the watch already do
- Any avalanche "go/no-go" decision or slope-angle analysis
- Medical diagnosis, and physio exercise prescription beyond the generic return ladders
- Swimming and triathlon, video exercise demos, badges and gamification
- Households and shared fridges or lists
- External food databases, barcode scanning, and recipe import from a URL
- Catering provider integrations (menu scraping)
- Pack-size rounding on the shopping list, prices and store sections
- Meal suggestions (“what can I cook with what’s expiring”)
- Micronutrients, fibre and sugar
- Billing and subscription plans, and public self-sign-up
- Email notifications
- An iCal feed of the plan (HS-18)

## Quality attributes

The owner confirmed the numbers in QA1, QA2 and QA7 on 2026-12-27 (HS-04).

- **QA1 Planning speed**: generating a 24-week plan, or re-planning after any F35 trigger, takes under 2 s at the 95th percentile. It is measured at the API on a warm instance.
- **QA2 Cold start**: after a scale-to-zero, the first request (container start plus database resume) gets an answer in under 60 s. Meanwhile the iOS app shows its cached plan.
- **QA3 Data freshness**:
  - a Garmin activity appears in the app within 3 h of reaching Garmin Connect;
  - a morning import runs at 07:00 local, so HRV and sleep synced before then are used that day;
  - weather and air-quality data used for a decision are at most 3 h old;
  - avalanche data used for a decision is at most 24 h old; otherwise F23 fails closed.
- **QA4 Reliability**: there is no availability SLA, because there is a single user.
  - A failed job retries at its next run, and two failed runs in a row send a push notification. A rejected Garmin key sends one immediately (F32).
  - Data can be recovered through the database’s point-in-time restore.
- **QA5 Determinism and testability**:
  - the same inputs produce the same plan (F19);
  - every planning and return-to-sport rule has at least one Given/When/Then test with its default parameters;
  - every number in F17–F43 not marked *(fixed)* is a tenant setting.
- **QA6 Privacy**: injuries, HRV, sleep, weight and body fat are special-category health data (GDPR Art. 9).
  - The athlete gives an explicit health-data consent once, at setup. It is stored with its date and version. Without it there is no Garmin import, check-in, injury report or weight entry. It is withdrawn by deleting the tenant.
  - Every endpoint has a tenant-isolation integration test.
  - A per-tenant hard delete exists.
  - No raw Garmin data leaves the app. The only data that does leave:
    - planned workouts (intervals.icu);
    - coarse location (weather and air-quality providers);
    - notification text (APNs, Web Push), with no health details.
  - A tenant hard delete also deletes that tenant's workouts on intervals.icu. That part goes through an outbox and is retried until it succeeds; the app's own data doesn't wait for it.
- **QA7 Cost**: CrossPeak adds at most €5/month to the portfolio’s Azure bill, measured as the month-over-month change in the CrossPeak resource group's cost.
  - It uses scale-to-zero compute, the free-tier database within its 100k vCore-seconds, and free data APIs.
  - QA3's 3-hourly jobs resume the database far more often than Meal Math's 2 runs a day. Whether they fit the allowance is checked at stage 5. If they don't, freshness stays and this cost cap gives way (HS-17); stage 5 then states the resulting monthly cost.
- **QA8 Offline**: the iOS app shows the plan for today and the next 7 days and accepts check-ins while offline.
  - Offline check-ins keep their local timestamp. On sync they are applied and may trigger a re-plan.
  - An offline edit to a session the server changed meanwhile is rejected with a message.

## Proposed architecture (sketch, to be refined in ADRs)

The existing Meal Math hosting stays (meal-math ADR-0001, 0005):

- one .NET modular monolith API and one Container Apps Job image on the shared platform;
- the free-tier database on the shared SQL server;
- the shared Entra External ID tenant;
- a React web app and a SwiftUI iOS app.

```mermaid
flowchart LR
  subgraph Clients
    ios[iOS app]
    web[React web]
  end
  subgraph Azure["Azure, shared platform"]
    api["CrossPeak API<br/>Training: Athlete, Planning, Activity and Load, Health, Conditions<br/>Nutrition (Meal Math)<br/>Rules engine: pure domain code"]
    jobs["Jobs (cron)<br/>Garmin import, conditions refresh,<br/>plan adjustment, workout push, notifications"]
    store[("Azure SQL, Blob, Key Vault<br/>shared by API and Jobs")]
  end
  subgraph External["External services"]
    garmin["Garmin Personal API<br/>read: FIT, HRV, sleep"]
    icu["intervals.icu<br/>bridge: planned workouts"]
    gc["Garmin Connect, watch<br/>calendar, next ~7 days"]
    meteo["Open-Meteo, GIOŚ<br/>weather, AQI, PM2.5"]
    aval["Avalanche bulletins<br/>CAAML v6 (EAWS feeds)"]
  end
  ios --> api
  web --> api
  api --> store
  jobs --> store
  jobs --> garmin
  jobs --> icu
  icu --> gc
  jobs --> meteo
  jobs --> aval
```

ADRs written with this spec (accepted 2026-12-24):

- [ADR-0006](adr/0006-merge-into-crosspeak-and-rename.md): merge Meal Math into CrossPeak and rename everything;
- [ADR-0007](adr/0007-garmin-personal-api-and-intervals-icu-bridge.md): the Garmin Personal API plus the intervals.icu bridge;
- [ADR-0008](adr/0008-deterministic-rules-engine-for-planning.md): a deterministic rules engine for planning.

Earlier domain and architecture hypotheses are in [`reference/crosspeak-design-notes.md`](reference/crosspeak-design-notes.md). They are input to stages 2–5, not decisions.

## Delivery approach

The app already has Meal Math code, so it goes through **retrofit mode** (design pipeline §5):

1. as-is extraction of the Meal Math code;
2. stages 2–5 for the whole app;
3. a gap analysis;
4. a keep/adjust/redesign ADR;
5. rework tickets.

All features are delivered; there is no pilot subset. The suggested order, to be confirmed at stage 6:

1. **Rename and merge**: rename everything to CrossPeak and restructure into modules (ADR-0006 and Jira tasks).
2. **Observe**: F32 import, F25 load and fatigue, the F17 profile, and the F21 Garmin Coach pattern.
3. **Plan around Coach**: F18, F20, F21, F22, F27, F28, F35, F36, the F19 periodization skeleton (phases, mesocycles, recovery weeks) for non-running sessions, and the F37 season planner.
4. **Adapt**: F24 readiness, F26 injuries and illness, F23 weather and air quality, F40 morning brief, F41 fitness-loss estimate.
5. **Own running planner**: the F19 running rules and the F32 workout push. The Garmin Coach plan ends here.
6. **Mountains and races**: the F19 mountain parts, the F23 avalanche rules, F29, F30, F31, F38, F39, F42.
7. **Nutrition link**: F34, F43. (F33 is deferred.)

Nutrition features F1–F16 keep their existing delivery, in parallel. The as-is extraction runs on the current `MealMath` code; ADR-0006's rename table maps the old names to the new ones.

## Resolved questions

1. Meal Math and CrossPeak are **one app** with two parts, and everything is renamed to CrossPeak.
2. **No pilot**: all features are delivered.
3. Only the owner uses the app, but it is built multi-tenant on the shared Entra tenant.
4. Garmin: **Personal API tier only**. Workouts reach the watch through intervals.icu, with a FIT file as the fallback.
5. Avalanche regions: Polish and Slovak Tatras, all Beskidy, all Alps. Winter trips are a future goal.
6. Coach sessions are not logged in detail.
7. Meal Math data is kept: the database is renamed in place.
8. The renamed repo lives in `~/Projects/crosspeak`. Research goes to `docs/reference/`.

## Hotspots

No hotspot is waiting for an owner decision. The board, with each resolution, is in [`design/eventstorming/big-picture.md`](design/eventstorming/big-picture.md).

Ticketed as spikes:

- **HS-05** (PA-541): which of these the Garmin Personal API actually exposes:
  - activities with FIT files;
  - nightly HRV with RMSSD values, not just a status;
  - sleep (duration, score, stages, time asleep and awake), Body Battery and VO2max;
  - weight and body fat %;
  - max HR, LTHR and threshold pace, for the F17 profile;
  - deleted-activity signals.
  
  It also asks what the rate limits are and whether FIT downloads lose Garmin-proprietary fields. The spike runs at the start of phase 2. Fallback for missing HRV: manual entry.
- **HS-06** (PA-542): whether a workout created through the intervals.icu API arrives on the watch as structured steps. The spike runs at the start of phase 5.
- **HS-07** (PA-543): which ranges GOPR’s three avalanche bulletins cover, and the exact EAWS region IDs. The spike runs at the start of the avalanche work in phase 6.
- **HS-16** (PA-544): which open-licensed exercise dataset seeds the mobility routines (F29). The spike runs before the F29 work in phase 6.

Deferred by the owner:

- **HS-02**: the optional LLM layer (F33), and Garmin's reported licence clause against building AI systems from its data. Revisit before phase 7.

Resolved by the owner:

| ID | Question | Decision | In |
| --- | --- | --- | --- |
| HS-01 | May intervals.icu hold planned workouts and a Garmin link? | Yes, on the free tier (2026-12-24) | ADR-0007 |
| HS-03 | Which suggested additions S1–S6 are in? | All six, as F37–F42 | F37–F42 |
| HS-04 | Are the QA1, QA2 and QA7 numbers right? | Confirmed | QA1, QA2, QA7 |
| HS-08 | Session-class thresholds? | 2 French half-grades; 1000 m ascent or 4 h | Conventions |
| HS-09 | Does a manual edit lock the session? | Yes, automatically | F35 |
| HS-10 | Which re-planning triggers apply automatically? | The F35 table as written | F35 |
| HS-11 | Are the rules advisory for Garmin Coach runs? | Yes, except injury, illness and red flags | F21 |
| HS-12 | Plan length and taper for the other goal types? | See the F19 table | F19 |
| HS-13 | Which time zone do dates follow during travel? | The trip's, while a travel period is active | Conventions, F39 |
| HS-14 | A separate avalanche limit for guided trips? | No, one limit for every session | F23 |
| HS-15 | What is the F34 adjustment based on? | Garmin active kcal, plus a carbohydrate g/kg table | F34 |
| HS-17 | If freshness breaks the free database allowance, which gives way? | Cost | QA7 |
| HS-18 | Is the iCal feed in scope? | No | Non-goals |
| HS-19 | A manual edit breaks a hard rule? | Warn and allow an override; safety rules refuse | F35 |
| HS-20 | An itinerary and a travel period overlap? | The itinerary wins | F39 |
| HS-21 | An expedition is cut short? | It ends on the recorded date; the return block starts at 2 weeks | F31 |
| HS-22 | Is explicit health-data consent recorded? | Yes, once at setup | QA6 |
| HS-23 | Are Garmin profile values suggested or applied? | Applied automatically, except over a lab value less than 12 months old; the athlete enters the rest | F17 |
| HS-24 | What do the weekly growth caps compare against? | The last load weeks; recovery weeks are skipped (2026-12-28) | F19 |
| HS-25 | Which long-run cap applies with 3 runs a week or fewer? | 50% of weekly minutes, and 150 min (2026-12-28) | F19 |
| HS-26 | Does a session ruled out for avalanche return when the danger drops? | Only when the athlete reinstates it (2026-12-28) | F23 |
| HS-27 | Can a session be completed without a Garmin activity? | Yes, logged by hand; nothing turns `Missed` while the connection is `Failed` (2026-12-28) | F32, F35 |
| HS-28 | When does a walk/run step advance? | After 2 clean runs of 6 repetitions, the last step after 3 (2026-12-28) | F26 |
| HS-29 | Does tenant deletion wait for intervals.icu? | No, an outbox deletes those workouts eventually (2026-12-28) | QA6 |
| HS-30 | Does a session the athlete is told not to do turn `Missed`? | No, it is cancelled and replaced (2026-12-28) | F21, F23, F26, F35 |
| HS-31 | Does readiness downgrade locked and fixed sessions? | No, they only get advice (2026-12-28) | F24, F35 |
| HS-32 | Do the growth caps apply during an injury return? | No, the return protocol's limits replace them until the injury is resolved (2026-12-28) | F19, F26 |
| HS-33 | Are the fixed red flags and high-risk bone sites complete? | No, more were added (2026-12-28) | F26 |
| HS-34 | What is the imported sleep data for? | It is shown, with a history and a goal; poor sleep gives advice but never changes the plan (2026-12-28) | F24, F40 |
| HS-35 | Can a body goal set the calorie target? | Yes, calculated and corrected each week automatically (2026-12-28) | F10, F16, F43 |
| HS-36 | What happens to a deficit when training or health needs the energy? | It pauses around races and expeditions, and while injured or ill; a fixed floor limits it (2026-12-28) | F43 |
| HS-37 | How are the last days before a race fuelled? | 10 g/kg of carbohydrate on each of the 2 days before a race over 90 min (2026-12-28) | F30, F34 |

Decisions without a date were made on 2026-12-27. HS-24 to HS-37 are recorded in the stage 3 files under `design/eventstorming/`.

Goals, the Garmin Coach pattern, fixed appointments, the running baseline and injuries are the athlete’s data, entered in the app (F17, F18, F21, F26). The spec doesn’t need them.
