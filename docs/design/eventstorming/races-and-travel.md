# CrossPeak: Design-level EventStorming: Races, expeditions and travel

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 8; pivotal event `EV-106`), design spec F18, F23, F30, F31, F38, F39, F42
**Jira**: PA-531 (epic PA-527)

Board: [`races-and-travel.storm`](races-and-travel.storm), rendered to [`races-and-travel.svg`](races-and-travel.svg).

This supporting process covers the events the plan aims at, and what surrounds them: race strategy, itineraries, packing, travel and looking back afterwards.

## Flow

1. For a race, the athlete uploads the course (`CMD-132`). `POL-61` prepares the strategy and `POL-62` predicts the finish time. On forecast changes for race day, `POL-63` adjusts the targets.
2. For an expedition, the athlete enters the itinerary (`CMD-141`), and `POL-65` flags risky nights. The packing list gives the pack weight, which the athlete can apply to the goal (`CMD-04`).
3. A travel period (`CMD-137`) changes the time zone, location, budget and equipment while it lasts.
4. Afterwards the athlete records the result (`CMD-145`). For an A goal, `POL-67` creates the retrospective.

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-130` | Save gear item | Athlete | `AGG-GearItem` | F38. Name and weight in grams. Also archives an item. | `EV-21` Gear item saved |
| `CMD-131` | Change packing list | Athlete | `AGG-PackingList` | F38. For an expedition goal or a mountain day. No archived items are added. | `EV-28` Packing list changed |
| `CMD-132` | Upload race course | Athlete | `AGG-RaceStrategy` | F30. A GPX file with elevation, for a race goal. | `EV-93` Race course uploaded |
| `CMD-133` | Log sweat test | Athlete | `AGG-SweatProfile` | F30, QA6. Weight before and after, fluid drunk, duration; or a known sweat rate entered directly. | `EV-94` Sweat test logged |
| `CMD-134` | Prepare race strategy | `POL-61` | `AGG-RaceStrategy` | F30. Needs a course and zones. | `EV-95` Race strategy prepared |
| `CMD-135` | Predict finish time | `POL-62` | `AGG-RaceStrategy` | F30. Shown with its inputs. Riegel 1.06 only as a reference. | `EV-96` Finish time predicted |
| `CMD-136` | Adjust race targets for heat | `POL-63` | `AGG-RaceStrategy` | F23, F30. Only when race day is inside the forecast. Starts from the original targets, so changes don't add up. | `EV-97` Race targets adjusted for heat |
| `CMD-137` | Add travel period | Athlete | `AGG-TravelPeriod` | F39. Start before end. Travel periods don't overlap. | `EV-98` Travel period added |
| `CMD-138` | Change or delete travel period | Athlete | `AGG-TravelPeriod` | F39. Days that have passed don't change. | `EV-99` Travel period changed or deleted |
| `CMD-139` | Start travel mode | `POL-64` | `AGG-TravelPeriod` | F39. On its first day. | `EV-100` Travel mode started |
| `CMD-140` | End travel mode | `POL-64` | `AGG-TravelPeriod` | F39. After its last day. | `EV-101` Travel mode ended |
| `CMD-141` | Enter itinerary | Athlete | `AGG-Itinerary` | F18, F31. Expedition goals only. One row per day: sleeping altitude and activity. | `EV-102` Itinerary entered |
| `CMD-142` | Flag itinerary nights | `POL-65` | `AGG-Itinerary` | F31. Above 3000 m: a sleeping gain over 500 m, or more than 4 nights without a no-gain night. | `EV-103` Night flagged |
| `CMD-143` | Start expedition | `POL-66` | `AGG-Itinerary` | F31. On the first itinerary day. | `EV-104` Expedition started |
| `CMD-144` | End expedition | Athlete, or `POL-66` | `AGG-Itinerary` | F31. After the last day, or on the date the athlete records when it is cut short. | `EV-105` Expedition ended |
| `CMD-145` | Record goal result | Athlete | `AGG-Goal` | F18. The goal's date has passed or its expedition has ended. Once per goal. | `EV-106` Goal result recorded |
| `CMD-146` | Create retrospective | `POL-67` | `AGG-Retrospective` | F42. A goals only. Its figures are frozen. | `EV-108` Retrospective created |
| `CMD-147` | Add retrospective note | Athlete | `AGG-Retrospective` | F42. Notes stay editable. | `EV-109` Retrospective note added |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-GearItem` | Name, weight in grams, category, archived flag | Weight above 0. |
| `AGG-PackingList` | Goal or session, items with quantities, food and water in kg | The total is always the sum of its lines. It never changes the goal's pack weight by itself. |
| `AGG-RaceStrategy` | One per race goal: course, segments, targets, cut-offs, fuelling, prediction, heat adjustment | Segments cover the whole course without gaps. A cut-off that the targets miss is marked. |
| `AGG-SweatProfile` | One per athlete: sweat rate, entered or from tests | The latest value counts. |
| `AGG-TravelPeriod` | Start, end, destination, time zone, sleeping altitude, equipment | At most one active period. Past days are never re-dated (`HS-13`). |
| `AGG-Itinerary` | One per expedition goal: days, flagged nights, actual end | Days are consecutive. It wins over a travel period on the same days (`HS-20`). |
| `AGG-Retrospective` | One per A goal: figures and notes | The figures never change after it is created. |

Defined in another file: `AGG-Goal` ([plan-generation](plan-generation.md)).

## Travel and expedition effects

| While active | Effect |
|---|---|
| Travel period (F39) | Dates follow the destination's time zone. Conditions use its location. The week's budget drops to 50%, rounded up *(default)*. Sessions that need missing equipment are swapped or dropped. [hard] Nothing above `Easy` on the arrival day, or on the day after when the time zone shifts by ≥ 3 h *(default)*. |
| Itinerary (F31) | The itinerary sets each day's activity. Readiness gating pauses, and for 7 days after. The travel period only supplies the time zone and location. |

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-61` | When a course, sweat rate, zone or race goal changes, prepare the strategy | `EV-10` Zones recalculated, `EV-23` Goal changed, `EV-93` Race course uploaded, `EV-94` Sweat test logged | `CMD-134` Prepare race strategy |
| `POL-62` | When there is a new strategy or result, predict the finish time | `EV-95` Race strategy prepared, `EV-106` Goal result recorded | `CMD-135` Predict finish time |
| `POL-63` | When the race-day forecast changes, adjust the targets | `EV-49` Conditions refreshed | `CMD-136` Adjust race targets for heat |
| `POL-64` | When a travel period begins or ends, switch travel mode | `EV-183` Local day started | `CMD-139` Start travel mode, `CMD-140` End travel mode |
| `POL-65` | When an itinerary changes, check its nights | `EV-102` Itinerary entered | `CMD-142` Flag itinerary nights |
| `POL-66` | When an itinerary begins or ends, start or end the expedition | `EV-183` Local day started | `CMD-143` Start expedition, `CMD-144` End expedition |
| `POL-67` | When an A goal has a result, create its retrospective | `EV-106` Goal result recorded | `CMD-146` Create retrospective |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-33` | Packing list: its total, next to the goal's pack weight | `EV-21`, `EV-28`, `EV-29` | Athlete, before `CMD-131` Change packing list |
| `RM-34` | Race plan: segments, targets, cut-offs, fuelling, prediction with its inputs, gut-training weeks | `EV-95`, `EV-96`, `EV-97` | Athlete, after `CMD-132` Upload race course |
| `RM-35` | Itinerary: days with flagged nights | `EV-102`, `EV-103`, `EV-104`, `EV-105` | Athlete, before `CMD-141` Enter itinerary |
| `RM-36` | Goal history: planned and completed sessions and load per phase, missed sessions by reason, injury and illness days | `EV-25`, `EV-60`, `EV-62`, `EV-73`, `EV-74`, `EV-81`, `EV-82`, `EV-92`, `EV-106` | `POL-67` |

## External systems

None. The race-day forecast arrives through [daily-adaptation](daily-adaptation.md).

## Hotspots

None new. The finish-time model (F30) is chosen at stage 5 (PA-533).

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-130` | Save gear item | F38, `EV-21` |
| `CMD-131` | Change packing list | F38, `EV-28` |
| `CMD-132` | Upload race course | F30, `EV-93` |
| `CMD-133` | Log sweat test | F30, QA6, `EV-94` |
| `CMD-134` | Prepare race strategy | F30, `EV-95` |
| `CMD-135` | Predict finish time | F30, `EV-96` |
| `CMD-136` | Adjust race targets for heat | F23, F30, `EV-97` |
| `CMD-137` | Add travel period | F39, `EV-98` |
| `CMD-138` | Change or delete travel period | F39, `EV-99` |
| `CMD-139` | Start travel mode | F39, `EV-100` |
| `CMD-140` | End travel mode | F39, `EV-101` |
| `CMD-141` | Enter itinerary | F18, F31, `EV-102` |
| `CMD-142` | Flag itinerary nights | F31, `EV-103` |
| `CMD-143` | Start expedition | F31, `EV-104` |
| `CMD-144` | End expedition | F31, `EV-105` |
| `CMD-145` | Record goal result | F18, `EV-106` |
| `CMD-146` | Create retrospective | F42, `EV-108` |
| `CMD-147` | Add retrospective note | F42, `EV-109` |
| `POL-61` | When a course, sweat rate, zone or race goal changes, prepare the strategy | `EV-10`, `EV-23`, `EV-93`, `EV-94` → `CMD-134` |
| `POL-62` | When there is a new strategy or result, predict the finish time | `EV-95`, `EV-106` → `CMD-135` |
| `POL-63` | When the race-day forecast changes, adjust the targets | `EV-49` → `CMD-136` |
| `POL-64` | When a travel period begins or ends, switch travel mode | `EV-183` → `CMD-139`, `CMD-140` |
| `POL-65` | When an itinerary changes, check its nights | `EV-102` → `CMD-142` |
| `POL-66` | When an itinerary begins or ends, start or end the expedition | `EV-183` → `CMD-143`, `CMD-144` |
| `POL-67` | When an A goal has a result, create its retrospective | `EV-106` → `CMD-146` |
| `RM-33` | Packing list | `EV-21`, `EV-28`, `EV-29` |
| `RM-34` | Race plan | `EV-95`, `EV-96`, `EV-97` |
| `RM-35` | Itinerary | `EV-102`, `EV-103`, `EV-104`, `EV-105` |
| `RM-36` | Goal history | `EV-25`, `EV-60`, `EV-62`, `EV-73`, `EV-74`, `EV-81`, `EV-82`, `EV-92`, `EV-106` |
| `AGG-GearItem` | Gear item | `CMD-130` |
| `AGG-PackingList` | Packing list | `CMD-131` |
| `AGG-RaceStrategy` | Race strategy | `CMD-132`, `CMD-134`, `CMD-135`, `CMD-136` |
| `AGG-SweatProfile` | Sweat profile | `CMD-133` |
| `AGG-TravelPeriod` | Travel period | `CMD-137`, `CMD-138`, `CMD-139`, `CMD-140` |
| `AGG-Itinerary` | Itinerary | `CMD-141`, `CMD-142`, `CMD-143`, `CMD-144` |
| `AGG-Retrospective` | Retrospective | `CMD-146`, `CMD-147` |
