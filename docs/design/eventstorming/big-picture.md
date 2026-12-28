# CrossPeak: Big-picture EventStorming

**Date**: 2026-12-27
**Status**: approved by the owner (2026-12-27). **Amended 2026-12-28**: tenant data deletion no longer waits for intervals.icu (`HS-29`, PA-531), and F43 (body goal) is listed.
**Pipeline stage**: 2 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`docs/design-spec.md`](../../design-spec.md) (2026-12-24, amended 2026-12-27); ADR-0001 to ADR-0008
**Jira**: PA-530 (epic PA-527)

Board: [`big-picture.storm`](big-picture.storm), rendered to [`big-picture.svg`](big-picture.svg). Open the `.storm` file in the Miragon VS Code extension or web app.

This is the to-be design for the whole app. The [as-is model](../retrofit/as-is.md) is not a constraint, and its `ASIS-` IDs aren't used here.

- **Scope of an event**: every event happens inside one athlete's tenant.
- **Clients**: the iOS and web apps are part of CrossPeak, so the athlete acts directly on the board.
- **Working word: session.** A *session* is planned or completed training. An *activity* is what Garmin recorded. Matching connects the two.

## Legend

| Sticky | Colour | Meaning |
|---|---|---|
| Domain event | orange | Something that happened, in the past tense |
| Actor | pale yellow | A person who makes something happen |
| External system | pink | Something outside CrossPeak that we call or that calls us |
| Policy | lilac | "Whenever X, then Y". Only the ones that shape the big picture. |
| Hotspot | red | An open question, conflict or risk. Once answered, its label carries the answer. |
| Note | grey | A phase name. A dashed line separates phases. |

"Clock" in a *Triggered by* column means time: a scheduled job or a deadline.

## Actors

| Actor | Role |
|---|---|
| Athlete | The only user. Sets goals, trains, checks in, cooks, eats and decides on proposals. |
| Clinician | Not a user. Their clearance, recorded by the athlete, unlocks a high-risk injury's next stage or ends a red-flag pause. |

The gym coach is not on the board: coach sessions are fixed appointments.

## External systems

| System | Direction | Used for |
|---|---|---|
| Entra External ID | inbound | Sign-in, through the shared tenant |
| Garmin Personal API | outbound, read-only | Activities, HRV, sleep, Body Battery, weight |
| Garmin Coach | outside, by hand | The running plan until CrossPeak takes over. The athlete copies its pattern in. |
| intervals.icu | outbound | Carries planned workouts to the Garmin calendar and the watch |
| Open-Meteo and GIOŚ | outbound | Weather, heat and air quality |
| Avalanche bulletins | outbound | Danger levels for the Tatras, Beskidy and Alps, from several services |
| APNs and Web Push | outbound | Notifications |
| Catering provider | outside, by hand | Delivers meals. The athlete enters its menu; there is no integration. |

## Timeline

There are two heartbeats:

- **Training**: plan the week, check each morning, train, adapt. Phases 2 to 6, with injury (7) and races and travel (8) interrupting it.
- **Kitchen**: plan meals, shop, cook, eat. Phases 9 to 11.

They meet at one point, the daily nutrition target (phase 11). Phase 12 runs beside the timeline.

### Phase 1: Setup

Mostly once, then whenever something changes. Ordered by what has to exist first, not by time.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-01` | Tenant provisioned | Athlete's first sign-in, through Entra External ID | Creates default settings and meal slots. Self-service sign-up is off. |
| `EV-02` | Settings changed | Athlete | Training thresholds, meal slots, look-ahead, expiry warning, reminder times. |
| `EV-03` | Health-data consent given ⭐ | Athlete, at setup | Stored with its date and version. No health data is imported or entered before it. |
| `EV-04` | Device registered | iOS app or browser | APNs or Web Push. |
| `EV-05` | Device removed | Athlete, or the push service rejecting the token |  |
| `EV-06` | Garmin connected | Athlete, after `EV-03` Health-data consent given | One connection for training and weight. |
| `EV-07` | Garmin history backfilled | `EV-06` Garmin connected | 90 days: enough for the HRV baseline and the pre-injury volume. |
| `EV-08` | intervals.icu connected | Athlete | The bridge that puts workouts on the watch (ADR-0007). |
| `EV-158` | Garmin profile value applied | `EV-07` Garmin history backfilled, a later import, or `EV-160` Lab value expired | Automatic, for every value the API provides. Can be reverted. |
| `EV-09` | Athlete profile updated | Athlete, `EV-158` Garmin profile value applied or `EV-159` Lab test recorded | Thresholds, paces, VO2max, climbing grades and start date, hang tests. Each value keeps its source and date. |
| `EV-10` | Zones recalculated | `EV-09` Athlete profile updated | Effective-dated. Planned sessions use them from tomorrow. |
| `EV-159` | Lab test recorded | Athlete | A professional test: VO2max, max HR, thresholds. |
| `EV-160` | Lab value expired | Clock: 12 months after the test | Garmin's latest value takes over. Without one, the lab value stays, marked as expired. |
| `EV-11` | Profile value suggested | `EV-07` Garmin history backfilled or a later import, while a lab value is valid | Garmin doesn't overwrite a valid lab value. |
| `EV-12` | AeT drift test logged | Athlete |  |
| `EV-13` | AeT change proposed | `EV-12` AeT drift test logged | +3 or −3 bpm, or keep. |
| `EV-14` | AeT/LT gap test passed | `EV-09` Athlete profile updated: AeT is at least 90% of LTHR | Unlocks weighted carries. |
| `EV-15` | Availability set | Athlete | Windows per weekday. |
| `EV-16` | Fixed appointment added | Athlete | Coach gym sessions, climbing slots, group runs. |
| `EV-17` | Fixed appointment changed | Athlete | One date or the whole recurrence. Includes cancelling. |
| `EV-18` | Garmin Coach pattern entered | Athlete, copying it from Garmin Coach | The API doesn't expose the Coach calendar. Its runs become fixed sessions. |
| `EV-19` | Equipment profile defined | Athlete | Per gym. |
| `EV-20` | Condition rules changed | Athlete | Per activity type: season, air quality, temperature, daylight, avalanche limit. |
| `EV-21` | Gear item saved | Athlete | Name, weight, category. |

### Phase 2: Goals and plan

From a goal to a full periodized plan.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-22` | Goal set | Athlete | Race, expedition, climbing grade or maintenance; priority A, B or C. A second A goal within 8 weeks is refused. |
| `EV-23` | Goal changed | Athlete |  |
| `EV-24` | Goal deleted | Athlete | Also how an expedition is cancelled before departure. |
| `EV-25` | Plan generated ⭐ | `EV-22` Goal set | By the rules engine (ADR-0008): phases, mesocycles and sessions, each with its reason. |
| `EV-26` | Base phase shortened | `EV-25` Plan generated, when the lead time is too short | Then the build phase; never the taper. |
| `EV-27` | Maintenance started | No A goal ahead | The base-phase structure, repeated. |
| `EV-28` | Packing list changed | Athlete | Total pack weight for an expedition or mountain day. |
| `EV-29` | Goal pack weight updated | Athlete, from `EV-28` Packing list changed | Sets the goal load of the weighted carries, then re-plans. |
| `EV-30` | Garmin Coach pattern ended ⭐ | Athlete | From this date CrossPeak plans the running too. |

### Phase 3: Planning the week

Fitting the plan into a real week, and onto the watch.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-31` | Session budget set | Athlete | The default week, or an override for a busy one. |
| `EV-32` | Session dropped | `EV-31` Session budget set, or no week satisfies every hard rule | Lowest priority first. The rule that caused it is recorded. |
| `EV-33` | Over-budget warning raised | Fixed and locked sessions alone exceed the budget |  |
| `EV-34` | Strength workout generated | `EV-25` Plan generated, or a re-plan | Exercises and loads that avoid fatigued regions and key days. |
| `EV-35` | Activation routine offered | A session is planned | Before the session: dynamic movements for the areas it uses. |
| `EV-36` | Session edited by hand | Athlete | Move, resize, add or delete. |
| `EV-37` | Hard rule overridden | `EV-36` Session edited by hand, after the warning | Recorded with the session. Safety rules can't be overridden. |
| `EV-38` | Session locked | `EV-36` Session edited by hand, or the athlete | Survives re-planning, except for safety rules. |
| `EV-39` | Session unlocked | Athlete |  |
| `EV-40` | Workout pushed | Policy, for the next 7 days or so | intervals.icu hands it to the Garmin calendar. |
| `EV-41` | Pushed workout changed or deleted | Policy, after a change to a pushed session |  |
| `EV-42` | Session marked not on watch | The push failed 2 runs in a row | The athlete is notified. |
| `EV-43` | FIT workout downloaded | Athlete | The fallback for the bridge. |

### Phase 4: Morning

Every day, before training: is today's session still right?

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-44` | Overnight data imported | Clock: 07:00 | HRV, resting HR, sleep, Body Battery. |
| `EV-45` | Readiness assessed ⭐ | `EV-44` Overnight data imported | Against the 42-day HRV baseline. Skipped without 21 days of data and around an itinerary. |
| `EV-46` | Session downgraded | Policy, after `EV-45` Readiness assessed | Garmin Coach runs only get advice. |
| `EV-47` | Readiness overridden | Athlete, with a reason | For that day only. |
| `EV-48` | Check-in recorded | Athlete, also offline | Soreness, mood, pain map. |
| `EV-49` | Conditions refreshed | Clock: every 3 hours | Weather, heat and air quality for the next 72 h. |
| `EV-50` | Swap proposed | Policy, after `EV-49` Conditions refreshed | Indoors, another day or another area. |
| `EV-51` | Swap accepted | Athlete | The original is kept with the session. |
| `EV-52` | Swap proposal expired | Clock: the session's start | The original plan stays. |
| `EV-53` | Avalanche bulletin received | Bulletin services (CAAML and others) | Checked on publication, and again on the morning of the session. |
| `EV-54` | Session awaiting bulletin | A winter session has no bulletin for its date yet | Shown as "avalanche danger unknown". |
| `EV-55` | Session ruled out for avalanche | Policy, after `EV-53` Avalanche bulletin received, or none by the session day | The app never says a day is safe. |
| `EV-56` | Morning brief sent | Clock: 07:30 | Session, reason, conditions, target. Goes out even if data is missing. |
| `EV-162` | Daily routine offered | Clock: every day | For the 2 weakest areas, also on rest days. |

### Phase 5: Session done

From the watch to load and fatigue.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-57` | Activity imported | Clock: every 3 hours | With its FIT file. Upserted by Garmin ID. |
| `EV-58` | Activity matched | Policy, after `EV-57` Activity imported | Same date, compatible sport, closest start. |
| `EV-59` | Unplanned activity recorded | Policy, when nothing matches |  |
| `EV-60` | Session completed ⭐ | `EV-58` Activity matched | Also when a missed session turns up late. |
| `EV-161` | Recovery routine offered | `EV-60` Session completed or `EV-59` Unplanned activity recorded | After the session, for the areas it actually loaded. |
| `EV-61` | Session RPE recorded | Athlete, asked after `EV-57` Activity imported |  |
| `EV-62` | Session load recorded | `EV-60` Session completed, `EV-59` Unplanned activity recorded or `EV-61` Session RPE recorded | RPE × minutes, plus HR load. Flagged when there is no RPE. |
| `EV-63` | Fatigue map updated | `EV-62` Session load recorded | Per body region, with a 48 h half-life. |
| `EV-64` | Match changed by hand | Athlete |  |
| `EV-65` | Activity removed | It disappears from a later Garmin import | The match is undone. |
| `EV-66` | Strength workout logged | Athlete | Sets, reps, load, RIR. Not for coach sessions. |
| `EV-67` | Estimated 1RM updated | `EV-66` Strength workout logged | Drives load progression. |
| `EV-68` | Weighted carry logged | Athlete | With the pack weight actually carried. |
| `EV-69` | Climbing session logged | Athlete | Grades, sends, attempts, hang times. Feeds the finger counter. |
| `EV-70` | Climbing log attached to activity | Athlete | So the session isn't counted twice. |
| `EV-71` | Mobility self-test completed | Athlete | A score per area. |
| `EV-72` | Mobility routine completed | Athlete | Daily, activation or recovery. Skipping one has no effect on the plan. |

### Phase 6: Adapting the plan

What really happened, against the plan.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-73` | Session skipped | Athlete |  |
| `EV-74` | Session missed | Clock: no match by 12:00 the next day | A later import can still complete it. |
| `EV-75` | Plan re-planned ⭐ | Policy | A new plan version with its reason. Past days never change, and missed work is never crammed in. |
| `EV-76` | Session cancelled by re-plan | `EV-75` Plan re-planned |  |
| `EV-77` | Retest reminder sent | Clock: 5 months after the last threshold test | `EV-12` AeT drift test logged or `EV-159` Lab test recorded restarts the 5 months. A lab test counts only if it measured AeT, LTHR or threshold pace. |

### Phase 7: Injury and illness

Beside the week, taking priority over it.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-78` | Injury corrected or deleted | Athlete |  |
| `EV-79` | Symptoms returned | Athlete | One stage back, then 24 h symptom-free. |
| `EV-80` | Injury report suggested | `EV-48` Check-in recorded: pain of 4/10 or more in one region on 2 days |  |
| `EV-81` | Injury reported ⭐ | Athlete | Region, type, date, severity, and whether a clinician diagnosed it. |
| `EV-82` | Illness reported | Athlete | Fever or below-neck symptoms mean no training. |
| `EV-83` | Red flag raised | `EV-48` Check-in recorded or `EV-81` Injury reported | Shows "see a clinician". Sent at once. |
| `EV-84` | Sport paused | Policy | Coach runs are marked "do not run". |
| `EV-85` | Graded return started | `EV-81` Injury reported or `EV-82` Illness reported | From the return protocol: gates, stages, substitutes. |
| `EV-86` | Clinician clearance recorded | Athlete, after seeing a clinician | The only way past a red flag or a high-risk injury's next stage. |
| `EV-87` | Stage gate reached | `EV-48` Check-in recorded and `EV-60` Session completed |  |
| `EV-88` | Return stage advanced | `EV-87` Stage gate reached, and `EV-86` Clinician clearance recorded where required |  |
| `EV-89` | Return stage regressed | Pain over the limit, or a higher weekly peak |  |
| `EV-90` | Fitness loss estimated | `EV-81` Injury reported or `EV-82` Illness reported, updated daily | A range. No planning rule uses it. |
| `EV-91` | Goal change proposed | `EV-90` Fitness loss estimated, when the A goal's target is unrealistic | The athlete decides. |
| `EV-92` | Injury or illness resolved | The last stage is completed | Normal training resumes. |

### Phase 8: Races, expeditions and travel

The events the plan aims at.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-93` | Race course uploaded | Athlete | GPX. |
| `EV-94` | Sweat test logged | Athlete |  |
| `EV-95` | Race strategy prepared | `EV-93` Race course uploaded | Segments, effort, cut-offs and fuelling. |
| `EV-96` | Finish time predicted | `EV-95` Race strategy prepared, or a recent race result | Shown with its inputs. |
| `EV-97` | Race targets adjusted for heat | `EV-49` Conditions refreshed for race day |  |
| `EV-98` | Travel period added | Athlete | Destination, time zone, equipment. |
| `EV-99` | Travel period changed or deleted | Athlete |  |
| `EV-100` | Travel mode started | Clock: the first travel day | Dates now follow the destination's time zone. |
| `EV-101` | Travel mode ended | Clock: the last travel day has passed |  |
| `EV-102` | Itinerary entered | Athlete | Day, sleeping altitude, activity. |
| `EV-103` | Night flagged | `EV-102` Itinerary entered | Too much sleeping gain above 3000 m, or no rest night. |
| `EV-104` | Expedition started | Clock: the itinerary's first day | Readiness gating pauses. The itinerary sets each day. |
| `EV-105` | Expedition ended | Clock, or the athlete when it is cut short |  |
| `EV-106` | Goal result recorded ⭐ | Athlete |  |
| `EV-107` | Recovery block inserted | `EV-106` Goal result recorded or `EV-105` Expedition ended | 1 week after a race, 2 to 4 after an expedition. |
| `EV-108` | Retrospective created | `EV-106` Goal result recorded, for an A goal | Its figures are frozen. |
| `EV-109` | Retrospective note added | Athlete |  |

### Phase 9: Recipes and meal planning

The second heartbeat: the kitchen.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-110` | Ingredient added | Athlete |  |
| `EV-111` | Ingredient updated | Athlete |  |
| `EV-112` | Ingredient archived | Athlete | Existing recipes keep working. |
| `EV-113` | Recipe added | Athlete |  |
| `EV-114` | Recipe edited | Athlete | Never changes meals already eaten. |
| `EV-115` | Recipe archived | Athlete | Future meals that use it are removed too, or the archiving is cancelled. |
| `EV-116` | Catering provider saved | Athlete | With its choice deadline. |
| `EV-117` | Catering order saved | Athlete | Dates and slots. |
| `EV-118` | Catering day marked chosen | Athlete | Details can follow later. |
| `EV-119` | Catering choice reminder sent | Clock: the choice deadline, at the reminder time |  |
| `EV-120` | Meal scheduled ⭐ | Athlete | From a recipe, a leftover or catering. |
| `EV-121` | Leftover portion reserved | `EV-120` Meal scheduled, from a leftover |  |
| `EV-122` | Scheduled meal changed | Athlete |  |
| `EV-123` | Meal skipped | Athlete |  |
| `EV-124` | Scheduled meal removed | Athlete, or `EV-115` Recipe archived |  |
| `EV-125` | Leftover portion released | `EV-124` Scheduled meal removed, from a leftover |  |

### Phase 10: Kitchen

Shopping, stock and cooking.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-126` | Shopping list generated | Athlete, for a date range | What planned meals need, minus usable stock. |
| `EV-127` | Shopping list item added | Athlete |  |
| `EV-128` | Shopping list item ticked | Athlete | Offers to add it to the fridge. |
| `EV-129` | Inventory lot added | Athlete |  |
| `EV-130` | Inventory lot adjusted | Athlete |  |
| `EV-131` | Inventory lot discarded | Athlete |  |
| `EV-132` | Shortfall projected | Clock: daily, over the look-ahead |  |
| `EV-133` | Shortfall reminder sent | `EV-132` Shortfall projected, if it is new or changed |  |
| `EV-134` | Expiry reminder sent | Clock: daily | Lots and batches in one notification. |
| `EV-135` | Meal cooked ⭐ | Athlete |  |
| `EV-136` | Ingredients deducted | Policy, after `EV-135` Meal cooked | Earliest expiry first. |
| `EV-137` | Stock ran short | `EV-136` Ingredients deducted, when there isn't enough | A warning. Stock stops at 0. |
| `EV-138` | Leftover batch created | Policy, after `EV-135` Meal cooked, if servings are left | Expires after 3 days by default. |

### Phase 11: Fuelling the day

Where training and nutrition meet.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-139` | Base target set | Athlete, from a chosen date |  |
| `EV-140` | Daily target adjusted ⭐ | Policy | Planned load first, actual load after the import. |
| `EV-141` | Meal eaten | Athlete | Stores a nutrition snapshot. |
| `EV-142` | Leftover portion consumed | `EV-141` Meal eaten, from a leftover |  |
| `EV-143` | Meal reverted to planned | Athlete |  |
| `EV-144` | In-race fuelling logged | Athlete | As a catering-type meal. |
| `EV-145` | Weight imported | Clock: every 3 hours | Wins over a manual entry. |
| `EV-146` | Weight entered by hand | Athlete |  |
| `EV-147` | Daily target frozen | Clock: 23:59 local | Later imports don't change it. |

### Phase 12: Beside the timeline

Connections, offline use and leaving.

| ID | Event | Triggered by | Notes |
|---|---|---|---|
| `EV-148` | Garmin sync failed | Garmin rejects the key, or 2 runs fail in a row | Planning carries on with the data it has. |
| `EV-149` | Garmin disconnected | Athlete |  |
| `EV-150` | intervals.icu sync failed | 2 runs fail in a row |  |
| `EV-151` | intervals.icu disconnected | Athlete |  |
| `EV-152` | Notification sent | Any event that F36 lists | At most one per key and day. No health details. |
| `EV-153` | Offline check-in applied | iOS app, back online | Keeps its local timestamp. |
| `EV-154` | Offline edit rejected | iOS app, back online | The session changed on the server meanwhile. |
| `EV-155` | Tenant deletion requested | Athlete | Also withdraws the health-data consent. |
| `EV-156` | Bridge workouts deleted | Policy, after `EV-155` Tenant deletion requested | On intervals.icu, through an outbox that retries until it succeeds. |
| `EV-157` | Tenant data deleted ⭐ | Policy, after `EV-155` Tenant deletion requested | Doesn't wait for `EV-156`. |

⭐ marks a pivotal event. "Policy" means one of the policies below.

### Big-picture policies

Only the ones that shape the big picture. Stage 3 assigns `POL-` IDs.

| Policy | Triggers | Results |
|---|---|---|
| Whenever a session within the next 7 days or so is planned or changed, push, update or delete its workout on intervals.icu | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-75` Plan re-planned | `EV-40` Workout pushed, `EV-41` Pushed workout changed or deleted |
| Whenever the 7-day HRV is outside the baseline band, downgrade today's Hard and Moderate sessions one level; never upgrade | `EV-45` Readiness assessed | `EV-46` Session downgraded |
| Whenever a forecast breaks a session's condition rules, propose a swap and leave the choice to the athlete | `EV-49` Conditions refreshed | `EV-50` Swap proposed |
| Whenever the danger is over the limit, or no current bulletin covers the session day, mark the session not planned (fails closed) | `EV-54` Session awaiting bulletin, `EV-53` Avalanche bulletin received | `EV-55` Session ruled out for avalanche |
| Whenever an activity is imported, match it to the closest planned session of a compatible sport on that date, or record it as unplanned | `EV-57` Activity imported | `EV-58` Activity matched, `EV-59` Unplanned activity recorded |
| Whenever a goal, budget, appointment, availability, setting, zone, travel period or the Garmin Coach pattern changes, or a session is missed, re-plan over the F35 horizon | `EV-02` Settings changed, `EV-10` Zones recalculated, `EV-15` Availability set, `EV-16` Fixed appointment added, `EV-17` Fixed appointment changed, `EV-18` Garmin Coach pattern entered, `EV-23` Goal changed, `EV-24` Goal deleted, `EV-29` Goal pack weight updated, `EV-30` Garmin Coach pattern ended, `EV-31` Session budget set, `EV-74` Session missed, `EV-98` Travel period added, `EV-99` Travel period changed or deleted | `EV-75` Plan re-planned, `EV-76` Session cancelled by re-plan |
| Whenever an injury, illness or red flag is recorded, pause the affected sports and re-plan with substitutes from today. Re-plan again whenever a return stage changes | `EV-81` Injury reported, `EV-82` Illness reported, `EV-83` Red flag raised, `EV-88` Return stage advanced, `EV-89` Return stage regressed, `EV-92` Injury or illness resolved | `EV-84` Sport paused, `EV-75` Plan re-planned |
| Whenever a meal is cooked, deduct its ingredients (earliest expiry first) and create a batch for the servings left over | `EV-135` Meal cooked | `EV-136` Ingredients deducted, `EV-138` Leftover batch created |
| Whenever the day's sessions change, an activity is imported or the base target changes, recalculate that day's nutrition target until it is frozen | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-57` Activity imported, `EV-75` Plan re-planned, `EV-139` Base target set | `EV-140` Daily target adjusted |
| Whenever a tenant is deleted, delete its workouts on intervals.icu and its data in every module | `EV-155` Tenant deletion requested | `EV-156` Bridge workouts deleted, `EV-157` Tenant data deleted |

## Pivotal events

| Event | Why it is pivotal |
|---|---|
| `EV-03` Health-data consent given | Before it, CrossPeak holds no health data. After it, import and check-ins can start. |
| `EV-25` Plan generated | The athlete's inputs become a plan. Everything after it runs against that plan. |
| `EV-30` Garmin Coach pattern ended | CrossPeak takes over the running plan. Its rules bind runs instead of only advising. |
| `EV-45` Readiness assessed | Decides whether today's session goes ahead as planned. |
| `EV-60` Session completed | Plan turns into fact. Load, fatigue and nutrition switch to actual values. |
| `EV-75` Plan re-planned | The plan gets a new version. Watch, week and nutrition targets follow. |
| `EV-81` Injury reported | Health takes over: safety rules outrank goals, budget and locks. |
| `EV-106` Goal result recorded | Closes a goal. Recovery and the next cycle begin. |
| `EV-120` Meal scheduled | A recipe becomes demand on stock, and part of a day's nutrition. |
| `EV-135` Meal cooked | Raw stock becomes servings. Inventory and leftovers change. |
| `EV-140` Daily target adjusted | The one point where training changes nutrition. |
| `EV-157` Tenant data deleted | The tenant is gone. |

## Hotspots

`HS-01` to `HS-18` come from the spec. `HS-19` to `HS-23` were raised here. None is waiting for a decision: 18 are resolved, 4 are ticketed as spikes and 1 is deferred.

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-01` | May intervals.icu hold planned workouts and a Garmin link? | Yes, on the free tier (2026-12-24, ADR-0007). |
| `HS-02` | Is the optional LLM layer in, given Garmin's reported licence clause on AI? | Deferred by the owner (2026-12-24). F33 has no events. Revisit before phase 7. |
| `HS-03` | Which suggested additions are in? | All six (2026-12-27): F37 season planner, F38 gear and pack weight, F39 travel mode, F40 morning brief, F41 fitness-loss estimate, F42 retrospective. |
| `HS-04` | Are the numbers in QA1, QA2 and QA7 right? | Confirmed (2026-12-27): under 2 s to plan, under 60 s from cold, at most €5/month. |
| `HS-05` | What does the Garmin Personal API expose: FIT files, HRV as RMSSD, sleep, Body Battery, VO2max, max HR, LTHR, threshold pace, deletions, rate limits? | Spike PA-541, at the start of delivery phase 2. |
| `HS-06` | Does a workout created through intervals.icu reach the watch as structured steps? | Spike PA-542, at the start of delivery phase 5. |
| `HS-07` | Which ranges do GOPR's three bulletins cover, and what are the EAWS region IDs? | Spike PA-543, at the start of the avalanche work in delivery phase 6. |
| `HS-08` | What are the default thresholds for finger-intensive sessions and mountain days? | Within 2 French half-grades of max; at least 1000 m of ascent or 4 h (2026-12-27). |
| `HS-09` | Does a manual edit lock the session? | Yes, automatically. Safety rules still apply to it (2026-12-27). |
| `HS-10` | Which re-planning triggers apply automatically? | The F35 table as written: weather, smog and heat ask, everything else applies itself (2026-12-27). |
| `HS-11` | Are the rules only advisory for Garmin Coach runs? | Readiness and conditions advise. Injury, illness and red flags mark the run "do not run" (2026-12-27). |
| `HS-12` | What plan length and taper do the other goal types get? | Trail and sky race 16 weeks with a 10-day taper; expedition below 8000 m 16 weeks with 7 days; climbing grade 10 weeks, the last one rest (2026-12-27). |
| `HS-13` | Which time zone do dates follow during travel? | The trip's while a travel period is active, otherwise the home zone. Past days are never re-dated (2026-12-27). |
| `HS-14` | Do guided trips get a separate avalanche limit? | No, one limit for every session (2026-12-27). |
| `HS-15` | What is the training adjustment to the nutrition target based on? | Garmin active kcal, plus a carbohydrate g/kg table by session class. The table's values are set at stage 3 (2026-12-27). |
| `HS-16` | Where do the seeded mobility routines come from? | An open-licensed exercise dataset (2026-12-27). Spike PA-544 picks one and checks its licence. |
| `HS-17` | If 3-hourly jobs break the free database allowance, which gives way? | Cost. Stage 5 states the resulting monthly cost against QA7 (2026-12-27). |
| `HS-18` | Is the iCal feed in scope? | No (2026-12-27). |
| `HS-19` | What happens when a manual edit breaks a hard rule? | The app warns and allows an override, which is recorded. Safety rules refuse (2026-12-27). |
| `HS-20` | Which controls the plan when a travel period and an itinerary overlap? | The itinerary. Travel only supplies the time zone and location (2026-12-27). |
| `HS-21` | What happens when an expedition is cut short? | It ends on the recorded date, and the return block starts the next day at 2 weeks. Cancelling before departure deletes the goal (2026-12-27). |
| `HS-22` | Is an explicit health-data consent recorded? | Yes, once at setup, with its date. Deleting the tenant withdraws it (2026-12-27). |
| `HS-23` | Are Garmin's profile values suggested or applied? | Applied automatically where the API provides them, except over a lab value less than 12 months old. The athlete enters the rest, and can record a professional lab test (2026-12-27). |

## Candidate subdomains

Candidates only. Stage 4 decides the bounded contexts and modules. The pattern names are hypotheses from Fowler's *Analysis Patterns*.

| Subdomain | Type | Contents | Pattern hypothesis |
|---|---|---|---|
| Training planning | core | Goals, plan generation, week planning, manual edits, re-planning, plan versions: `EV-22`, `EV-25`, `EV-31`, `EV-36`, `EV-75` | *Plan*; *Proposed and implemented action*; *Protocol* |
| Readiness and adaptation | core | Readiness, downgrades, swaps and avalanche flags: `EV-45`, `EV-46`, `EV-50`, `EV-55`. May turn out to be part of planning. | *Observation*; *Range* |
| Injury and return to sport | core | Injuries, illness, red flags, stage gates, clearance, fitness loss: `EV-81`, `EV-83`, `EV-86`, `EV-88`, `EV-90` | *Protocol*; *Suspension* |
| Fuelling | core | The training-adjusted target, and its freeze: `EV-140`, `EV-147` | *Temporal property*; *Quantity* |
| Activity and load | supporting | Imported activities, matching, RPE, load, fatigue map: `EV-57`, `EV-58`, `EV-62`, `EV-63` | *Observation*; *Account and entry* |
| Athlete profile | supporting | Thresholds, zones, tests, consent: `EV-03`, `EV-09`, `EV-10` | *Temporal property*; *Measurement* |
| Strength, climbing and mobility | supporting | Workout content, logs and self-tests: `EV-34`, `EV-66`, `EV-69`, `EV-71` | *Measurement* |
| Races and expeditions | supporting | Race strategy, itineraries, travel, gear, retrospectives: `EV-95`, `EV-102`, `EV-98`, `EV-28`, `EV-108` | *Plan*; *Range* |
| Conditions | supporting | Forecasts, air quality and bulletins, one adapter per source: `EV-49`, `EV-53` | *Observation*; *Range* |
| Recipes and meal planning | supporting | Ingredients, recipes, scheduled meals, catering: `EV-113`, `EV-120`, `EV-117` | *Plan*; *Quantity* |
| Kitchen stock | supporting | Inventory, leftovers, shopping: `EV-129`, `EV-135`, `EV-138`, `EV-126` | *Account and entry* |
| Garmin and bridge gateways | generic | Connections, import, workout push (anti-corruption layers): `EV-06`, `EV-08`, `EV-40`, `EV-148` | — |
| Notifications | generic | Devices, deduplication, sending: `EV-04`, `EV-152` | — |
| Identity and tenancy | generic | Sign-in, tenant, deletion: `EV-01`, `EV-157` | — |

## Spec coverage

| Feature | Events |
|---|---|
| F1 Ingredient catalog | `EV-110`, `EV-111`, `EV-112` |
| F2 Add recipe | `EV-113`, `EV-114` |
| F3 Remove recipe | `EV-115`, `EV-124` |
| F4 Schedule meal | `EV-02`, `EV-120`, `EV-122`, `EV-123` |
| F5 Remove meal schedule | `EV-124`, `EV-125`, `EV-143` |
| F6 Cooked / eaten tracking | `EV-135`, `EV-136`, `EV-137`, `EV-138`, `EV-141` |
| F7 Catering meals and choice reminder | `EV-04`, `EV-05`, `EV-116`, `EV-117`, `EV-118`, `EV-119`, `EV-120` |
| F8 Nutrition of a scheduled meal | View, fed by `EV-113`, `EV-114`, `EV-120`, `EV-122`, `EV-141` |
| F9 Daily calories and macros | View, fed by `EV-120`, `EV-122`, `EV-123`, `EV-124`, `EV-139`, `EV-140`, `EV-141`, `EV-143`, `EV-147` |
| F10 Daily targets | `EV-139` |
| F11 Servings and leftovers | `EV-02`, `EV-120`, `EV-121`, `EV-125`, `EV-134`, `EV-138`, `EV-142` |
| F12 Shopping list | `EV-126`, `EV-127`, `EV-128`, `EV-129` |
| F13 Fridge inventory | `EV-129`, `EV-130`, `EV-131`, `EV-136`, `EV-137`, `EV-138` |
| F14 Missing-ingredient reminder | `EV-02`, `EV-04`, `EV-05`, `EV-132`, `EV-133` |
| F15 Expiry reminder | `EV-02`, `EV-04`, `EV-05`, `EV-134` |
| F16 Body weight | `EV-03`, `EV-06`, `EV-145`, `EV-146`, `EV-148`, `EV-149` |
| F17 Athlete profile and zones | `EV-09`, `EV-10`, `EV-11`, `EV-12`, `EV-13`, `EV-14`, `EV-77`, `EV-145`, `EV-146`, `EV-158`, `EV-159`, `EV-160` |
| F18 Goals and events | `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-27`, `EV-29`, `EV-75`, `EV-91`, `EV-102`, `EV-106`, `EV-107` |
| F19 Plan generation | `EV-14`, `EV-25`, `EV-26`, `EV-27`, `EV-29`, `EV-30`, `EV-68` |
| F20 Weekly session budget | `EV-31`, `EV-32`, `EV-33`, `EV-38`, `EV-74`, `EV-75` |
| F21 Fixed appointments, availability and the Garmin Coach pattern | `EV-15`, `EV-16`, `EV-17`, `EV-18`, `EV-30`, `EV-46`, `EV-58`, `EV-84` |
| F22 Sport spacing and interference rules | `EV-09`, `EV-25`, `EV-32`, `EV-34`, `EV-37`, `EV-69` |
| F23 Conditions-aware scheduling | `EV-20`, `EV-49`, `EV-50`, `EV-51`, `EV-53`, `EV-54`, `EV-55`, `EV-97` |
| F24 Daily readiness and adjustment | `EV-03`, `EV-07`, `EV-44`, `EV-45`, `EV-46`, `EV-47`, `EV-48`, `EV-104`, `EV-153` |
| F25 Load and fatigue tracking | `EV-34`, `EV-57`, `EV-61`, `EV-62`, `EV-63`, `EV-69` |
| F26 Injury and illness management | `EV-03`, `EV-07`, `EV-48`, `EV-75`, `EV-78`, `EV-79`, `EV-80`, `EV-81`, `EV-82`, `EV-83`, `EV-84`, `EV-85`, `EV-86`, `EV-87`, `EV-88`, `EV-89`, `EV-92` |
| F27 Strength workouts | `EV-19`, `EV-25`, `EV-34`, `EV-63`, `EV-66`, `EV-67` |
| F28 Climbing log | `EV-69`, `EV-70` |
| F29 Mobility | `EV-25`, `EV-35`, `EV-71`, `EV-72`, `EV-161`, `EV-162` |
| F30 Race strategy | `EV-93`, `EV-94`, `EV-95`, `EV-96`, `EV-97`, `EV-144` |
| F31 Altitude and expedition planning | `EV-24`, `EV-102`, `EV-103`, `EV-104`, `EV-105`, `EV-107` |
| F32 Garmin sync and workouts on the watch | `EV-03`, `EV-06`, `EV-07`, `EV-08`, `EV-40`, `EV-41`, `EV-42`, `EV-43`, `EV-44`, `EV-57`, `EV-58`, `EV-59`, `EV-64`, `EV-65`, `EV-70`, `EV-145`, `EV-148`, `EV-149`, `EV-150`, `EV-151`, `EV-156`, `EV-158` |
| F33 Plan explanations | None: deferred by the owner (`HS-02`) |
| F34 Training-aware daily targets | `EV-139`, `EV-140`, `EV-144`, `EV-147` |
| F35 Plan lifecycle, re-planning and manual edits | `EV-02`, `EV-10`, `EV-17`, `EV-23`, `EV-24`, `EV-31`, `EV-36`, `EV-37`, `EV-38`, `EV-39`, `EV-42`, `EV-46`, `EV-50`, `EV-51`, `EV-52`, `EV-54`, `EV-55`, `EV-60`, `EV-73`, `EV-74`, `EV-75`, `EV-76`, `EV-99`, `EV-154` |
| F36 Training notifications | `EV-04`, `EV-05`, `EV-42`, `EV-46`, `EV-50`, `EV-55`, `EV-56`, `EV-74`, `EV-77`, `EV-83`, `EV-87`, `EV-148`, `EV-150`, `EV-152` |
| F37 Season planner view | View, fed by `EV-22`, `EV-23`, `EV-24`, `EV-25`, `EV-26`, `EV-98`, `EV-99`, `EV-107` |
| F38 Gear and pack weight | `EV-21`, `EV-28`, `EV-29`, `EV-68` |
| F39 Travel and altitude mode | `EV-98`, `EV-99`, `EV-100`, `EV-101` |
| F40 Morning brief | `EV-56` |
| F41 Fitness-loss estimate | `EV-90`, `EV-91` |
| F42 Goal retrospective | `EV-60`, `EV-62`, `EV-73`, `EV-74`, `EV-81`, `EV-82`, `EV-106`, `EV-108`, `EV-109` |
| F43 Body goal (added in stage 3) | `EV-139`, `EV-140`, `EV-145`, `EV-146`; its own events are in [`daily-fuelling.md`](daily-fuelling.md#new-events) |

Events outside the numbered features come from the spec's *Users* section (tenancy) and from QA4, QA6 and QA8.

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `EV-01` | Tenant provisioned | Users |
| `EV-02` | Settings changed | F4, F11, F14, F15, F35 |
| `EV-03` | Health-data consent given | F16, F24, F26, F32, QA6 |
| `EV-04` | Device registered | F7, F14, F15, F36 |
| `EV-05` | Device removed | F7, F14, F15, F36 |
| `EV-06` | Garmin connected | F16, F32 |
| `EV-07` | Garmin history backfilled | F24, F26, F32 |
| `EV-08` | intervals.icu connected | F32 |
| `EV-09` | Athlete profile updated | F17, F22 |
| `EV-10` | Zones recalculated | F17, F35 |
| `EV-11` | Profile value suggested | F17 |
| `EV-12` | AeT drift test logged | F17 |
| `EV-13` | AeT change proposed | F17 |
| `EV-14` | AeT/LT gap test passed | F17, F19 |
| `EV-15` | Availability set | F21 |
| `EV-16` | Fixed appointment added | F21 |
| `EV-17` | Fixed appointment changed | F21, F35 |
| `EV-18` | Garmin Coach pattern entered | F21 |
| `EV-19` | Equipment profile defined | F27 |
| `EV-20` | Condition rules changed | F23 |
| `EV-21` | Gear item saved | F38 |
| `EV-22` | Goal set | F18, F37 |
| `EV-23` | Goal changed | F18, F35, F37 |
| `EV-24` | Goal deleted | F18, F31, F35, F37 |
| `EV-25` | Plan generated | F18, F19, F22, F27, F29, F37 |
| `EV-26` | Base phase shortened | F19, F37 |
| `EV-27` | Maintenance started | F18, F19 |
| `EV-28` | Packing list changed | F38 |
| `EV-29` | Goal pack weight updated | F18, F19, F38 |
| `EV-30` | Garmin Coach pattern ended | F19, F21 |
| `EV-31` | Session budget set | F20, F35 |
| `EV-32` | Session dropped | F20, F22 |
| `EV-33` | Over-budget warning raised | F20 |
| `EV-34` | Strength workout generated | F22, F25, F27 |
| `EV-35` | Activation routine offered | F29 |
| `EV-36` | Session edited by hand | F35 |
| `EV-37` | Hard rule overridden | F22, F35 |
| `EV-38` | Session locked | F20, F35 |
| `EV-39` | Session unlocked | F35 |
| `EV-40` | Workout pushed | F32 |
| `EV-41` | Pushed workout changed or deleted | F32 |
| `EV-42` | Session marked not on watch | F32, F35, F36 |
| `EV-43` | FIT workout downloaded | F32 |
| `EV-44` | Overnight data imported | F24, F32 |
| `EV-45` | Readiness assessed | F24 |
| `EV-46` | Session downgraded | F21, F24, F35, F36 |
| `EV-47` | Readiness overridden | F24 |
| `EV-48` | Check-in recorded | F24, F26 |
| `EV-49` | Conditions refreshed | F23 |
| `EV-50` | Swap proposed | F23, F35, F36 |
| `EV-51` | Swap accepted | F23, F35 |
| `EV-52` | Swap proposal expired | F35 |
| `EV-53` | Avalanche bulletin received | F23 |
| `EV-54` | Session awaiting bulletin | F23, F35 |
| `EV-55` | Session ruled out for avalanche | F23, F35, F36 |
| `EV-56` | Morning brief sent | F36, F40 |
| `EV-57` | Activity imported | F25, F32 |
| `EV-58` | Activity matched | F21, F32 |
| `EV-59` | Unplanned activity recorded | F32 |
| `EV-60` | Session completed | F35, F42 |
| `EV-61` | Session RPE recorded | F25 |
| `EV-62` | Session load recorded | F25, F42 |
| `EV-63` | Fatigue map updated | F25, F27 |
| `EV-64` | Match changed by hand | F32 |
| `EV-65` | Activity removed | F32 |
| `EV-66` | Strength workout logged | F27 |
| `EV-67` | Estimated 1RM updated | F27 |
| `EV-68` | Weighted carry logged | F19, F38 |
| `EV-69` | Climbing session logged | F22, F25, F28 |
| `EV-70` | Climbing log attached to activity | F28, F32 |
| `EV-71` | Mobility self-test completed | F29 |
| `EV-72` | Mobility routine completed | F29 |
| `EV-73` | Session skipped | F35, F42 |
| `EV-74` | Session missed | F20, F35, F36, F42 |
| `EV-75` | Plan re-planned | F18, F20, F26, F35 |
| `EV-76` | Session cancelled by re-plan | F35 |
| `EV-77` | Retest reminder sent | F17, F36 |
| `EV-78` | Injury corrected or deleted | F26 |
| `EV-79` | Symptoms returned | F26 |
| `EV-80` | Injury report suggested | F26 |
| `EV-81` | Injury reported | F26, F42 |
| `EV-82` | Illness reported | F26, F42 |
| `EV-83` | Red flag raised | F26, F36 |
| `EV-84` | Sport paused | F21, F26 |
| `EV-85` | Graded return started | F26 |
| `EV-86` | Clinician clearance recorded | F26 |
| `EV-87` | Stage gate reached | F26, F36 |
| `EV-88` | Return stage advanced | F26 |
| `EV-89` | Return stage regressed | F26 |
| `EV-90` | Fitness loss estimated | F41 |
| `EV-91` | Goal change proposed | F18, F41 |
| `EV-92` | Injury or illness resolved | F26 |
| `EV-93` | Race course uploaded | F30 |
| `EV-94` | Sweat test logged | F30 |
| `EV-95` | Race strategy prepared | F30 |
| `EV-96` | Finish time predicted | F30 |
| `EV-97` | Race targets adjusted for heat | F23, F30 |
| `EV-98` | Travel period added | F37, F39 |
| `EV-99` | Travel period changed or deleted | F35, F37, F39 |
| `EV-100` | Travel mode started | F39 |
| `EV-101` | Travel mode ended | F39 |
| `EV-102` | Itinerary entered | F18, F31 |
| `EV-103` | Night flagged | F31 |
| `EV-104` | Expedition started | F24, F31 |
| `EV-105` | Expedition ended | F31 |
| `EV-106` | Goal result recorded | F18, F42 |
| `EV-107` | Recovery block inserted | F18, F31, F37 |
| `EV-108` | Retrospective created | F42 |
| `EV-109` | Retrospective note added | F42 |
| `EV-110` | Ingredient added | F1 |
| `EV-111` | Ingredient updated | F1 |
| `EV-112` | Ingredient archived | F1 |
| `EV-113` | Recipe added | F2, F8 |
| `EV-114` | Recipe edited | F2, F8 |
| `EV-115` | Recipe archived | F3 |
| `EV-116` | Catering provider saved | F7 |
| `EV-117` | Catering order saved | F7 |
| `EV-118` | Catering day marked chosen | F7 |
| `EV-119` | Catering choice reminder sent | F7 |
| `EV-120` | Meal scheduled | F4, F7, F8, F9, F11 |
| `EV-121` | Leftover portion reserved | F11 |
| `EV-122` | Scheduled meal changed | F4, F8, F9 |
| `EV-123` | Meal skipped | F4, F9 |
| `EV-124` | Scheduled meal removed | F3, F5, F9 |
| `EV-125` | Leftover portion released | F5, F11 |
| `EV-126` | Shopping list generated | F12 |
| `EV-127` | Shopping list item added | F12 |
| `EV-128` | Shopping list item ticked | F12 |
| `EV-129` | Inventory lot added | F12, F13 |
| `EV-130` | Inventory lot adjusted | F13 |
| `EV-131` | Inventory lot discarded | F13 |
| `EV-132` | Shortfall projected | F14 |
| `EV-133` | Shortfall reminder sent | F14 |
| `EV-134` | Expiry reminder sent | F11, F15 |
| `EV-135` | Meal cooked | F6 |
| `EV-136` | Ingredients deducted | F6, F13 |
| `EV-137` | Stock ran short | F6, F13 |
| `EV-138` | Leftover batch created | F6, F11, F13 |
| `EV-139` | Base target set | F9, F10, F34 |
| `EV-140` | Daily target adjusted | F9, F34 |
| `EV-141` | Meal eaten | F6, F8, F9 |
| `EV-142` | Leftover portion consumed | F11 |
| `EV-143` | Meal reverted to planned | F5, F9 |
| `EV-144` | In-race fuelling logged | F30, F34 |
| `EV-145` | Weight imported | F16, F17, F32 |
| `EV-146` | Weight entered by hand | F16, F17 |
| `EV-147` | Daily target frozen | F9, F34 |
| `EV-148` | Garmin sync failed | F16, F32, F36, QA4 |
| `EV-149` | Garmin disconnected | F16, F32 |
| `EV-150` | intervals.icu sync failed | F32, F36, QA4 |
| `EV-151` | intervals.icu disconnected | F32 |
| `EV-152` | Notification sent | F36 |
| `EV-153` | Offline check-in applied | F24, QA8 |
| `EV-154` | Offline edit rejected | F35, QA8 |
| `EV-155` | Tenant deletion requested | QA6 |
| `EV-156` | Bridge workouts deleted | F32, QA6 |
| `EV-157` | Tenant data deleted | QA6 |
| `EV-158` | Garmin profile value applied | F17, F32 |
| `EV-159` | Lab test recorded | F17 |
| `EV-160` | Lab value expired | F17 |
| `EV-161` | Recovery routine offered | F29 |
| `EV-162` | Daily routine offered | F29 |
| `HS-01` | May intervals.icu hold planned workouts and a Garmin link? (resolved) | F32 |
| `HS-02` | Is the optional LLM layer in, given Garmin's reported licence clause on AI? (deferred) | F33 |
| `HS-03` | Which suggested additions are in? (resolved) | F37, F38, F39, F40, F41, F42 |
| `HS-04` | Are the numbers in QA1, QA2 and QA7 right? (resolved) | QA1, QA2, QA7 |
| `HS-05` | What does the Garmin Personal API expose: FIT files, HRV as RMSSD, sleep, Body Battery, VO2max, max HR, LTHR, threshold pace, deletions, rate limits? (ticketed: PA-541) | F17, F24, F26, F32 |
| `HS-06` | Does a workout created through intervals.icu reach the watch as structured steps? (ticketed: PA-542) | F32 |
| `HS-07` | Which ranges do GOPR's three bulletins cover, and what are the EAWS region IDs? (ticketed: PA-543) | F23 |
| `HS-08` | What are the default thresholds for finger-intensive sessions and mountain days? (resolved) | F22, F28 |
| `HS-09` | Does a manual edit lock the session? (resolved) | F35 |
| `HS-10` | Which re-planning triggers apply automatically? (resolved) | F35 |
| `HS-11` | Are the rules only advisory for Garmin Coach runs? (resolved) | F21, F23, F24, F26 |
| `HS-12` | What plan length and taper do the other goal types get? (resolved) | F19 |
| `HS-13` | Which time zone do dates follow during travel? (resolved) | F39 |
| `HS-14` | Do guided trips get a separate avalanche limit? (resolved) | F23 |
| `HS-15` | What is the training adjustment to the nutrition target based on? (resolved) | F34 |
| `HS-16` | Where do the seeded mobility routines come from? (ticketed: PA-544) | F29 |
| `HS-17` | If 3-hourly jobs break the free database allowance, which gives way? (resolved) | F23, F32, QA3, QA7 |
| `HS-18` | Is the iCal feed in scope? (resolved) | F21 |
| `HS-19` | What happens when a manual edit breaks a hard rule? (resolved) | F22, F35 |
| `HS-20` | Which controls the plan when a travel period and an itinerary overlap? (resolved) | F31, F39 |
| `HS-21` | What happens when an expedition is cut short? (resolved) | F18, F31 |
| `HS-22` | Is an explicit health-data consent recorded? (resolved) | F32, QA6 |
| `HS-23` | Are Garmin's profile values suggested or applied? (resolved) | F17 |

## Next stage

Stage 3 (PA-531) models the core processes in detail. Suggested files:

1. `plan-generation.md`: from a goal to a plan, including budget, spacing, manual edits and re-planning
2. `daily-adaptation.md`: readiness, conditions, avalanche and swaps
3. `session-to-load.md`: import, matching, RPE, load and the fatigue map
4. `injury-and-return.md`: injuries, illness, red flags, stage gates and clearance
5. `meal-to-table.md`: scheduling, cooking, leftovers and stock
6. `daily-fuelling.md`: the training-adjusted target

Stage 3 also has to supply what the spec leaves to it: the return-protocol table (F26), the sport compatibility table (F32), the mobility area table (F29) and the carbohydrate g/kg values (F34).
