# CrossPeak: Design-level EventStorming: Catering

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phase 9), design spec F7
**Jira**: PA-531 (epic PA-527)

Board: [`catering.storm`](catering.storm), rendered to [`catering.svg`](catering.svg).

This small supporting process makes sure the athlete chooses a catering menu in time. The catering meals themselves are scheduled with `CMD-77` in [meal-to-table](meal-to-table.md).

## Flow

1. The athlete saves a provider with its choice deadline (`CMD-155`) and an order with its dates and slots (`CMD-156`).
2. On the deadline of a covered day that has no menu yet, `POL-73` sends one reminder for all the days due.
3. The day is settled when every covered slot has a catering meal, or when the athlete marks it as chosen (`CMD-157`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-155` | Save catering provider | Athlete | `AGG-CateringProvider` | F7. A name, and a deadline of 0 or more days. | `EV-116` Catering provider saved |
| `CMD-156` | Save catering order | Athlete | `AGG-CateringOrder` | F7. Provider, date range and at least one slot. | `EV-117` Catering order saved |
| `CMD-157` | Mark catering day chosen | Athlete | `AGG-CateringOrder` | F7. A day the order covers. | `EV-118` Catering day marked chosen |
| `CMD-158` | Send catering choice reminder | `POL-73` | `AGG-CateringOrder` | F7. Covered days that aren't settled and whose deadline is today. One reminder for all of them. | `EV-119` Catering choice reminder sent |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-CateringProvider` | Name, choice deadline in days | The deadline isn't negative. |
| `AGG-CateringOrder` | Provider, date range, covered slots, days marked as chosen, days reminded | A day is reminded at most once. Settled days are never reminded. |

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-73` | When a choice deadline is due, remind the athlete | `EV-197` Catering choice deadline due | `CMD-158` Send catering choice reminder |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-40` | Covered days: their deadline and whether they are settled | `EV-116`, `EV-117`, `EV-118`, `EV-120`, `EV-122`, `EV-124` | `POL-73`, Athlete before `CMD-157` Mark catering day chosen |

## External systems

None. The provider has no integration: the athlete enters the menu.

## Hotspots

None.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-197` | Catering choice deadline due | Clock: delivery date minus the deadline days, at the reminder time (12:00) | F7 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-155` | Save catering provider | F7, `EV-116` |
| `CMD-156` | Save catering order | F7, `EV-117` |
| `CMD-157` | Mark catering day chosen | F7, `EV-118` |
| `CMD-158` | Send catering choice reminder | F7, `EV-119` |
| `POL-73` | When a choice deadline is due, remind the athlete | `EV-197` → `CMD-158` |
| `RM-40` | Covered days | `EV-116`, `EV-117`, `EV-118`, `EV-120`, `EV-122`, `EV-124` |
| `AGG-CateringProvider` | Catering provider | `CMD-155` |
| `AGG-CateringOrder` | Catering order | `CMD-156`, `CMD-157`, `CMD-158` |
| `EV-197` | Catering choice deadline due | F7 |
