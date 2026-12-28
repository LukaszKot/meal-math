# CrossPeak: Design-level EventStorming: Connections and notifications

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 1, 3, 4 and 12; pivotal event `EV-157`), design spec Users, F32, F35, F36, F40, QA3, QA4, QA6; ADR-0007
**Jira**: PA-531 (epic PA-527)

Board: [`connections-and-notifications.storm`](connections-and-notifications.storm), rendered to [`connections-and-notifications.svg`](connections-and-notifications.svg).

This generic process holds what the others rely on: the tenant and its settings, devices, the intervals.icu bridge, notifications and tenant deletion. The Garmin connection is in [session-to-load](session-to-load.md).

## Flow

1. The first sign-in provisions the tenant (`POL-69`). The athlete changes settings, registers devices and connects intervals.icu.
2. Whenever a session in the next 7 days or so changes, `POL-71` updates its workout on intervals.icu, which hands it to the Garmin calendar.
3. After 2 failed runs in a row, the session is marked "not on watch". The athlete can download a FIT file instead (`CMD-162`).
4. Events on the F36 list become notifications (`POL-76`). The morning brief goes out at its own time (`POL-74`).
5. When the athlete deletes the tenant (`CMD-165`), `POL-77` deletes its data at once. The workouts on intervals.icu are deleted through an outbox (`POL-78`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-152` | Provision tenant | `POL-69` | `AGG-Tenant` | Users. Once per user. Self-service sign-up is off. Creates default settings and meal slots. | `EV-01` Tenant provisioned |
| `CMD-153` | Change settings | Athlete | `AGG-TenantSettings` | F4, F35, QA5. A number marked *(fixed)* in the spec can't be changed. | `EV-02` Settings changed |
| `CMD-154` | Register device | iOS app or browser | `AGG-Device` | F36. An existing token is updated, not added twice. | `EV-04` Device registered |
| `CMD-155` | Remove device | Athlete, or `POL-70` | `AGG-Device` | F36. | `EV-05` Device removed |
| `CMD-156` | Connect intervals.icu | Athlete | `AGG-BridgeConnection` | F32. The key works in a test call. | `EV-08` intervals.icu connected |
| `CMD-157` | Disconnect intervals.icu | Athlete | `AGG-BridgeConnection` | F32. The stored key is deleted. | `EV-151` intervals.icu disconnected |
| `CMD-158` | Close push run | `POL-72` | `AGG-BridgeConnection` | F32, QA4. Fails at the second failed run in a row. The next successful run restores it. | `EV-150` intervals.icu sync failed, `EV-193` intervals.icu sync restored |
| `CMD-159` | Push workout | `POL-71` | `AGG-WatchWorkout` | F32. A run, bike or strength session with structure, in the next 7 days or so. Not for coach or Coach sessions. | `EV-40` Workout pushed |
| `CMD-160` | Update or delete pushed workout | `POL-71` | `AGG-WatchWorkout` | F32. A cancelled, skipped, ruled-out or restricted session is deleted. | `EV-41` Pushed workout changed or deleted |
| `CMD-161` | Mark session not on watch | `POL-73` | `AGG-TrainingPlan` | F32, F35. Its push failed 2 runs in a row. A later successful push clears the flag. | `EV-42` Session marked not on watch |
| `CMD-162` | Download FIT workout | Athlete | `AGG-WatchWorkout` | F32. Any session with structure. Works without intervals.icu. | `EV-43` FIT workout downloaded |
| `CMD-163` | Send morning brief | `POL-74` | `AGG-Notification` | F40. Turned on. Goes out on rest days and when data is missing, and says what is missing. | `EV-56` Morning brief sent |
| `CMD-164` | Send notification | `POL-76`, `POL-75` | `AGG-Notification` | F36, QA6. At most one per key and day. No health details in the text. | `EV-152` Notification sent, `EV-192` Push token rejected |
| `CMD-165` | Request tenant deletion | Athlete | `AGG-Tenant` | QA6. Confirmed by the athlete. Withdraws the consent. Can't be undone. | `EV-155` Tenant deletion requested |
| `CMD-166` | Delete tenant data | `POL-77` | `AGG-Tenant` | QA6, `HS-29`. In every module. Doesn't wait for intervals.icu. | `EV-157` Tenant data deleted |
| `CMD-167` | Delete bridge workouts | `POL-78` | `AGG-BridgeCleanup` | QA6, `HS-29`. Retried until every workout is gone. | `EV-156` Bridge workouts deleted |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-Tenant` | Owner, membership, time zone, deletion status | One tenant per user. After a deletion request, no command is accepted for it. |
| `AGG-TenantSettings` | Meal slots, look-ahead, expiry window, reminder times, training thresholds | Every value is inside its allowed range. Slot names are unique. |
| `AGG-Device` | Platform and push token | One device per token. |
| `AGG-BridgeConnection` | Status, reference to the stored key, failed runs in a row | One per tenant. The key is never stored in the aggregate or logged. |
| `AGG-WatchWorkout` | One per pushed session: intervals.icu ID, pushed version, failed attempts | One workout per session. It never shows an older version once a newer one was pushed. |
| `AGG-Notification` | Type, dedupe key, date, channel result | At most one per key and day. The text has no health details (QA6). |
| `AGG-BridgeCleanup` | An outbox entry: intervals.icu athlete ID, workout IDs and key reference | Created in the same transaction as the deletion request. Holds only what the cleanup needs, and no health data. It and the key are removed once the cleanup is done. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

`AGG-BridgeConnection` has the same states as the Garmin connection: `Connected`, `Failed`, `Disconnected`. It returns to `Connected` with the next successful push run (`EV-193`).

Tenant deletion:

```mermaid
stateDiagram-v2
  [*] --> Active: CMD-152 Provision tenant / EV-01
  Active --> DeletionRequested: CMD-165 Request tenant deletion / EV-155
  DeletionRequested --> Deleted: CMD-166 Delete tenant data / EV-157
  Deleted --> [*]
```

`AGG-BridgeCleanup` runs on its own and can finish after the tenant is `Deleted`:

```mermaid
stateDiagram-v2
  [*] --> Pending: deletion requested / EV-155
  Pending --> Pending: a failed attempt, retried later
  Pending --> Done: CMD-167 Delete bridge workouts / EV-156
  Done --> [*]
```

## Notifications (F36)

| Notification | Trigger | Sent |
|---|---|---|
| Red flag | `EV-83` | At once |
| Garmin or intervals.icu sync failure, session not on watch | `EV-148`, `EV-150`, `EV-42` | At once |
| Swap proposal, readiness downgrade, avalanche "not planned", danger back within the limit | `EV-50`, `EV-46`, `EV-55`, `EV-168` | At the reminder time |
| Missed session, retest reminder, stage gate reached | `EV-74`, `EV-77`, `EV-87` | At the reminder time |
| Kitchen and catering reminders | `EV-119`, `EV-133`, `EV-134` | At the reminder time |
| Morning brief | `EV-196` | 07:30 *(default)* |

"Danger back within the limit" is new here. It follows from `HS-26` and is sent only for a session that was ruled out.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-69` | When a user signs in for the first time, provision a tenant | `EV-191` First sign-in | `CMD-152` Provision tenant |
| `POL-70` | When the push service rejects a token, remove the device | `EV-192` Push token rejected | `CMD-155` Remove device |
| `POL-71` | When a session in the push window changes, update the watch | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-73` Session skipped, `EV-75` Plan re-planned, `EV-34` Strength workout generated, `EV-84` Sport paused, `EV-165` Downgraded session restored, `EV-169` Session reinstated, `EV-167` Replacement session planned, `EV-194` Workout push due | `CMD-159` Push workout, `CMD-160` Update or delete pushed workout |
| `POL-72` | When a push run ends, record its result | `EV-195` Workout push run ended | `CMD-158` Close push run |
| `POL-73` | When a push run ends, mark sessions that failed twice | `EV-195` Workout push run ended | `CMD-161` Mark session not on watch |
| `POL-74` | When the brief is due, send it | `EV-196` Morning brief due | `CMD-163` Send morning brief |
| `POL-75` | When something urgent happens, notify at once | `EV-42` Session marked not on watch, `EV-83` Red flag raised, `EV-148` Garmin sync failed, `EV-150` intervals.icu sync failed | `CMD-164` Send notification |
| `POL-76` | When something on the F36 list happens, notify at the reminder time | `EV-46` Session downgraded, `EV-50` Swap proposed, `EV-55` Session ruled out for avalanche, `EV-74` Session missed, `EV-77` Retest reminder sent, `EV-87` Stage gate reached, `EV-119` Catering choice reminder sent, `EV-133` Shortfall reminder sent, `EV-134` Expiry reminder sent, `EV-168` Danger found within the limit | `CMD-164` Send notification |
| `POL-77` | When deletion is requested, delete the data in every module | `EV-155` Tenant deletion requested | `CMD-166` Delete tenant data |
| `POL-78` | When deletion is requested, delete the workouts on intervals.icu | `EV-155` Tenant deletion requested | `CMD-167` Delete bridge workouts |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-38` | Push window: sessions of the next 7 days or so, with their pushed version | `EV-25`, `EV-34`, `EV-36`, `EV-40`, `EV-41`, `EV-46`, `EV-51`, `EV-75`, `EV-167` | `POL-71` |
| `RM-39` | Morning brief: session and reason, conditions, nutrition target, missing data | `EV-45`, `EV-46`, `EV-49`, `EV-54`, `EV-55`, `EV-75`, `EV-140`, `EV-148` | `POL-74` |
| `RM-40` | Settings: the values in force, with defaults and allowed ranges | `EV-01`, `EV-02` | Athlete, before `CMD-153` Change settings |

## External systems

| System | Called by | For |
|---|---|---|
| Entra External ID | `CMD-152` Provision tenant | Sign-in through the shared tenant. |
| intervals.icu | `CMD-156` Connect intervals.icu, `CMD-159` Push workout, `CMD-160` Update or delete pushed workout, `CMD-167` Delete bridge workouts | Carries planned workouts to the Garmin calendar. A failed push is retried at the next run. Whether steps reach the watch is `HS-06` (PA-542). |
| APNs and Web Push | `CMD-164` Send notification, `CMD-163` Send morning brief | Sends notifications. A rejected token removes the device. |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-29` | What happens to a deleted tenant's workouts when intervals.icu can't be reached? | An outbox deletes them eventually. CrossPeak's own data doesn't wait for it (2026-12-28). Affects QA6. |

One case is left for stage 5 (PA-533): if the intervals.icu key was revoked, no retry can succeed. The solution plan must say when the outbox entry and its key are given up.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-191` | First sign-in | External: Entra External ID | Users |
| `EV-192` | Push token rejected | The push service, on `CMD-164` | F36 |
| `EV-193` | intervals.icu sync restored | `POL-72` | F32, QA4 |
| `EV-194` | Workout push due | Clock: every 3 hours, for sessions that enter the window or failed before | F32 |
| `EV-195` | Workout push run ended | External: the push job, with its result per session | F32, QA4 |
| `EV-196` | Morning brief due | Clock: 07:30 *(default)* | F40 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-152` | Provision tenant | `EV-01` |
| `CMD-153` | Change settings | F4, F35, QA5, `EV-02` |
| `CMD-154` | Register device | F36, `EV-04` |
| `CMD-155` | Remove device | F36, `EV-05` |
| `CMD-156` | Connect intervals.icu | F32, `EV-08` |
| `CMD-157` | Disconnect intervals.icu | F32, `EV-151` |
| `CMD-158` | Close push run | F32, QA4, `EV-150`, `EV-193` |
| `CMD-159` | Push workout | F32, `EV-40` |
| `CMD-160` | Update or delete pushed workout | F32, `EV-41` |
| `CMD-161` | Mark session not on watch | F32, F35, `EV-42` |
| `CMD-162` | Download FIT workout | F32, `EV-43` |
| `CMD-163` | Send morning brief | F40, `EV-56` |
| `CMD-164` | Send notification | F36, QA6, `EV-152`, `EV-192` |
| `CMD-165` | Request tenant deletion | QA6, `EV-155` |
| `CMD-166` | Delete tenant data | QA6, `EV-157` |
| `CMD-167` | Delete bridge workouts | QA6, `EV-156` |
| `POL-69` | When a user signs in for the first time, provision a tenant | `EV-191` → `CMD-152` |
| `POL-70` | When the push service rejects a token, remove the device | `EV-192` → `CMD-155` |
| `POL-71` | When a session in the push window changes, update the watch | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-73`, `EV-75`, `EV-34`, `EV-84`, `EV-165`, `EV-169`, `EV-167`, `EV-194` → `CMD-159`, `CMD-160` |
| `POL-72` | When a push run ends, record its result | `EV-195` → `CMD-158` |
| `POL-73` | When a push run ends, mark sessions that failed twice | `EV-195` → `CMD-161` |
| `POL-74` | When the brief is due, send it | `EV-196` → `CMD-163` |
| `POL-75` | When something urgent happens, notify at once | `EV-42`, `EV-83`, `EV-148`, `EV-150` → `CMD-164` |
| `POL-76` | When something on the F36 list happens, notify at the reminder time | `EV-46`, `EV-50`, `EV-55`, `EV-74`, `EV-77`, `EV-87`, `EV-119`, `EV-133`, `EV-134`, `EV-168` → `CMD-164` |
| `POL-77` | When deletion is requested, delete the data in every module | `EV-155` → `CMD-166` |
| `POL-78` | When deletion is requested, delete the workouts on intervals.icu | `EV-155` → `CMD-167` |
| `RM-38` | Push window | `EV-25`, `EV-34`, `EV-36`, `EV-40`, `EV-41`, `EV-46`, `EV-51`, `EV-75`, `EV-167` |
| `RM-39` | Morning brief | `EV-45`, `EV-46`, `EV-49`, `EV-54`, `EV-55`, `EV-75`, `EV-140`, `EV-148` |
| `RM-40` | Settings | `EV-01`, `EV-02` |
| `AGG-Tenant` | Tenant | `CMD-152`, `CMD-165`, `CMD-166` |
| `AGG-TenantSettings` | Tenant settings | `CMD-153` |
| `AGG-Device` | Device | `CMD-154`, `CMD-155` |
| `AGG-BridgeConnection` | Bridge connection | `CMD-156`, `CMD-157`, `CMD-158` |
| `AGG-WatchWorkout` | Watch workout | `CMD-159`, `CMD-160`, `CMD-162` |
| `AGG-Notification` | Notification | `CMD-163`, `CMD-164` |
| `AGG-BridgeCleanup` | Bridge cleanup | `CMD-167` |
| `EV-191` | First sign-in | Users |
| `EV-192` | Push token rejected | F36 |
| `EV-193` | intervals.icu sync restored | F32, QA4 |
| `EV-194` | Workout push due | F32 |
| `EV-195` | Workout push run ended | F32, QA4 |
| `EV-196` | Morning brief due | F40 |
| `HS-29` | What happens to a deleted tenant's workouts when intervals.icu can't be reached? (resolved) | QA6 |
