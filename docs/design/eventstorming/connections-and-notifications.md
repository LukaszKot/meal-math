# CrossPeak: Design-level EventStorming: Connections and notifications

**Date**: 2026-12-28
**Status**: approved by the owner (2026-12-28)
**Pipeline stage**: 3 of 7 (`agentic-development/docs/design-pipeline.md`)
**Input**: [`big-picture.md`](big-picture.md) (phases 1, 3, 4 and 12; pivotal event `EV-157`), design spec Users, F32, F35, F36, F40, QA3, QA4, QA6; ADR-0007
**Jira**: PA-531 (epic PA-527)

Board: [`connections-and-notifications.storm`](connections-and-notifications.storm), rendered to [`connections-and-notifications.svg`](connections-and-notifications.svg).

This generic process holds what the others rely on: the tenant and its settings, devices, the intervals.icu bridge, notifications and tenant deletion. The Garmin connection is in [session-to-load](session-to-load.md).

## Flow

1. The first sign-in provisions the tenant (`POL-71`). The athlete changes settings, registers devices and connects intervals.icu.
2. Whenever a session in the next 7 days or so changes, `POL-73` updates its workout on intervals.icu, which hands it to the Garmin calendar.
3. After 2 failed runs in a row, the session is marked "not on watch". The athlete can download a FIT file instead (`CMD-163`).
4. Events on the F36 list become notifications (`POL-78`). The morning brief goes out at its own time (`POL-76`).
5. When the athlete deletes the tenant (`CMD-166`), `POL-79` deletes its data at once. The workouts on intervals.icu are deleted through an outbox (`POL-80`).

## Commands

| ID | Command | Actor / trigger | Aggregate | Preconditions and invariants | Events |
|---|---|---|---|---|---|
| `CMD-153` | Provision tenant | `POL-71` | `AGG-Tenant` | Users. Once per user. Self-service sign-up is off. Creates default settings and meal slots. | `EV-01` Tenant provisioned |
| `CMD-154` | Change settings | Athlete | `AGG-TenantSettings` | F4, F35, QA5. A number marked *(fixed)* in the spec can't be changed. | `EV-02` Settings changed |
| `CMD-155` | Register device | iOS app or browser | `AGG-Device` | F36. An existing token is updated, not added twice. | `EV-04` Device registered |
| `CMD-156` | Remove device | Athlete, or `POL-72` | `AGG-Device` | F36. | `EV-05` Device removed |
| `CMD-157` | Connect intervals.icu | Athlete | `AGG-BridgeConnection` | F32. The key works in a test call. | `EV-08` intervals.icu connected |
| `CMD-158` | Disconnect intervals.icu | Athlete | `AGG-BridgeConnection` | F32. The stored key is deleted. | `EV-151` intervals.icu disconnected |
| `CMD-159` | Record workout sync result | `POL-74` | `AGG-BridgeConnection` | F32, QA4. Fails at the second failed run in a row. The next successful run restores it. | `EV-150` intervals.icu sync failed, `EV-195` intervals.icu sync restored |
| `CMD-160` | Push workout | `POL-73` | `AGG-WatchWorkout` | F32. A run, bike or strength session with structure, in the next 7 days or so. Not for coach or Coach sessions. | `EV-40` Workout pushed |
| `CMD-161` | Update or delete pushed workout | `POL-73` | `AGG-WatchWorkout` | F32. A cancelled, skipped, ruled-out or restricted session is deleted. | `EV-41` Pushed workout changed or deleted |
| `CMD-162` | Mark session not on watch | `POL-75` | `AGG-TrainingPlan` | F32, F35. Its push failed 2 runs in a row. A later successful push clears the flag. | `EV-42` Session marked not on watch |
| `CMD-163` | Download FIT workout | Athlete | `AGG-WatchWorkout` | F32. Any session with structure. Works without intervals.icu. | `EV-43` FIT workout downloaded |
| `CMD-164` | Send morning brief | `POL-76` | `AGG-Notification` | F40. Turned on. Goes out on rest days and when data is missing, and says what is missing. | `EV-56` Morning brief sent |
| `CMD-165` | Send notification | `POL-78`, `POL-77` | `AGG-Notification` | F36, QA6. At most one per key and day. No health details in the text. | `EV-152` Notification sent, `EV-194` Push token rejected |
| `CMD-166` | Request tenant deletion | Athlete | `AGG-Tenant` | QA6. Confirmed by the athlete. Withdraws the consent. Can't be undone. | `EV-155` Tenant deletion requested |
| `CMD-167` | Delete tenant data | `POL-79` | `AGG-Tenant` | QA6, `HS-29`. In every module. Doesn't wait for intervals.icu. | `EV-157` Tenant data deleted |
| `CMD-168` | Delete bridge workouts | `POL-80` | `AGG-BridgeCleanup` | QA6, `HS-29`. Retried until every workout is gone. | `EV-156` Bridge workouts deleted |

## Aggregates

| Aggregate | Holds | Invariants |
|---|---|---|
| `AGG-Tenant` | Owner, membership, time zone, deletion status | One tenant per user. After a deletion request, no command is accepted for it. |
| `AGG-TenantSettings` | Meal slots, look-ahead, expiry window, reminder times, sleep goal, training thresholds | Every value is inside its allowed range. Slot names are unique. |
| `AGG-Device` | Platform and push token | One device per token. |
| `AGG-BridgeConnection` | Status, reference to the stored key, failed runs in a row | One per tenant. The key is never stored in the aggregate or logged. |
| `AGG-WatchWorkout` | One per pushed session: intervals.icu ID, pushed version, failed attempts | One workout per session. It never shows an older version once a newer one was pushed. |
| `AGG-Notification` | Type, dedupe key, date, channel result | At most one per key and day. The text has no health details (QA6). |
| `AGG-BridgeCleanup` | An outbox entry: intervals.icu athlete ID, workout IDs and key reference | Created in the same transaction as the deletion request. Holds only what the cleanup needs, and no health data. It and the key are removed once the cleanup is done. |

Defined in another file: `AGG-TrainingPlan` ([plan-generation](plan-generation.md)).

### Lifecycles

`AGG-BridgeConnection` has the same states as the Garmin connection: `Connected`, `Failed`, `Disconnected`. It returns to `Connected` with the next successful push run (`EV-195`).

Tenant deletion:

```mermaid
stateDiagram-v2
  [*] --> Active: CMD-153 Provision tenant / EV-01
  Active --> DeletionRequested: CMD-166 Request tenant deletion / EV-155
  DeletionRequested --> Deleted: CMD-167 Delete tenant data / EV-157
  Deleted --> [*]
```

`AGG-BridgeCleanup` runs on its own and can finish after the tenant is `Deleted`:

```mermaid
stateDiagram-v2
  [*] --> Pending: deletion requested / EV-155
  Pending --> Pending: a failed attempt, retried later
  Pending --> Done: CMD-168 Delete bridge workouts / EV-156
  Done --> [*]
```

## Notifications (F36)

| Notification | Trigger | Sent |
|---|---|---|
| Red flag | `EV-83` | At once |
| Garmin or intervals.icu sync failure, session not on watch | `EV-148`, `EV-150`, `EV-42` | At once |
| Swap proposal, readiness downgrade, avalanche "not planned", danger back within the limit | `EV-50`, `EV-46`, `EV-55`, `EV-170` | At the reminder time |
| Missed session, retest reminder, stage gate reached | `EV-74`, `EV-77`, `EV-87` | At the reminder time |
| Kitchen and catering reminders | `EV-119`, `EV-133`, `EV-134` | At the reminder time |
| Morning brief | `EV-198` | 07:30 *(default)* |

"Danger back within the limit" is new here. It follows from `HS-26` and is sent only for a session that was ruled out.

## Policies

| ID | Policy | Trigger event | Command it issues |
|---|---|---|---|
| `POL-71` | When a user signs in for the first time, provision a tenant | `EV-193` First sign-in | `CMD-153` Provision tenant |
| `POL-72` | When the push service rejects a token, remove the device | `EV-194` Push token rejected | `CMD-156` Remove device |
| `POL-73` | When a session in the push window changes, update the watch | `EV-25` Plan generated, `EV-36` Session edited by hand, `EV-46` Session downgraded, `EV-51` Swap accepted, `EV-55` Session ruled out for avalanche, `EV-73` Session skipped, `EV-75` Plan re-planned, `EV-34` Strength workout generated, `EV-84` Sport paused, `EV-165` Downgraded session restored, `EV-171` Session reinstated, `EV-169` Replacement session planned, `EV-196` Workout push due | `CMD-160` Push workout, `CMD-161` Update or delete pushed workout |
| `POL-74` | When a workout sync finishes, record its result | `EV-197` Workout sync finished | `CMD-159` Record workout sync result |
| `POL-75` | When a workout sync finishes, mark sessions that failed twice | `EV-197` Workout sync finished | `CMD-162` Mark session not on watch |
| `POL-76` | When the brief is due, send it | `EV-198` Morning brief due | `CMD-164` Send morning brief |
| `POL-77` | When something urgent happens, notify at once | `EV-42` Session marked not on watch, `EV-83` Red flag raised, `EV-148` Garmin sync failed, `EV-150` intervals.icu sync failed | `CMD-165` Send notification |
| `POL-78` | When something on the F36 list happens, notify at the reminder time | `EV-46` Session downgraded, `EV-50` Swap proposed, `EV-55` Session ruled out for avalanche, `EV-74` Session missed, `EV-77` Retest reminder sent, `EV-87` Stage gate reached, `EV-119` Catering choice reminder sent, `EV-133` Shortfall reminder sent, `EV-134` Expiry reminder sent, `EV-170` Danger found within the limit | `CMD-165` Send notification |
| `POL-79` | When deletion is requested, delete the data in every module | `EV-155` Tenant deletion requested | `CMD-167` Delete tenant data |
| `POL-80` | When deletion is requested, delete the workouts on intervals.icu | `EV-155` Tenant deletion requested | `CMD-168` Delete bridge workouts |

## Read models

| ID | Read model | Built from | Used by |
|---|---|---|---|
| `RM-39` | Push window: sessions of the next 7 days or so, with their pushed version | `EV-25`, `EV-34`, `EV-36`, `EV-40`, `EV-41`, `EV-46`, `EV-51`, `EV-75`, `EV-169` | `POL-73` |
| `RM-40` | Morning brief: session and reason, last night's sleep and any advice, conditions, nutrition target, missing data | `EV-44`, `EV-45`, `EV-46`, `EV-49`, `EV-54`, `EV-55`, `EV-75`, `EV-140`, `EV-148`, `EV-167`, `EV-168`, `EV-166` | `POL-76` |
| `RM-41` | Settings: the values in force, with defaults and allowed ranges | `EV-01`, `EV-02` | Athlete, before `CMD-154` Change settings |

## External systems

| System | Called by | For |
|---|---|---|
| Entra External ID | `CMD-153` Provision tenant | Sign-in through the shared tenant. |
| intervals.icu | `CMD-157` Connect intervals.icu, `CMD-160` Push workout, `CMD-161` Update or delete pushed workout, `CMD-168` Delete bridge workouts | Carries planned workouts to the Garmin calendar. A failed push is retried at the next run. Whether steps reach the watch is `HS-06` (PA-542). |
| APNs and Web Push | `CMD-165` Send notification, `CMD-164` Send morning brief | Sends notifications. A rejected token removes the device. |

## Hotspots

| ID | Question | Resolution (owner) |
|---|---|---|
| `HS-29` | What happens to a deleted tenant's workouts when intervals.icu can't be reached? | An outbox deletes them eventually. CrossPeak's own data doesn't wait for it (2026-12-28). Affects QA6. |

One case is left for stage 5 (PA-533): if the intervals.icu key was revoked, no retry can succeed. The solution plan must say when the outbox entry and its key are given up.

## New events

| ID | Event | Triggered by | Upstream IDs |
|---|---|---|---|
| `EV-193` | First sign-in | External: Entra External ID | Users |
| `EV-194` | Push token rejected | The push service, on `CMD-165` | F36 |
| `EV-195` | intervals.icu sync restored | `POL-74` | F32, QA4 |
| `EV-196` | Workout push due | Clock: every 3 hours, for sessions that enter the window or failed before | F32 |
| `EV-197` | Workout sync finished | External: the push job, with its result per session | F32, QA4 |
| `EV-198` | Morning brief due | Clock: 07:30 *(default)* | F40 |

## ID table

| ID | Name | Upstream IDs |
|---|---|---|
| `CMD-153` | Provision tenant | `EV-01` |
| `CMD-154` | Change settings | F4, F35, QA5, `EV-02` |
| `CMD-155` | Register device | F36, `EV-04` |
| `CMD-156` | Remove device | F36, `EV-05` |
| `CMD-157` | Connect intervals.icu | F32, `EV-08` |
| `CMD-158` | Disconnect intervals.icu | F32, `EV-151` |
| `CMD-159` | Record workout sync result | F32, QA4, `EV-150`, `EV-195` |
| `CMD-160` | Push workout | F32, `EV-40` |
| `CMD-161` | Update or delete pushed workout | F32, `EV-41` |
| `CMD-162` | Mark session not on watch | F32, F35, `EV-42` |
| `CMD-163` | Download FIT workout | F32, `EV-43` |
| `CMD-164` | Send morning brief | F40, `EV-56` |
| `CMD-165` | Send notification | F36, QA6, `EV-152`, `EV-194` |
| `CMD-166` | Request tenant deletion | QA6, `EV-155` |
| `CMD-167` | Delete tenant data | QA6, `EV-157` |
| `CMD-168` | Delete bridge workouts | QA6, `EV-156` |
| `POL-71` | When a user signs in for the first time, provision a tenant | `EV-193` → `CMD-153` |
| `POL-72` | When the push service rejects a token, remove the device | `EV-194` → `CMD-156` |
| `POL-73` | When a session in the push window changes, update the watch | `EV-25`, `EV-36`, `EV-46`, `EV-51`, `EV-55`, `EV-73`, `EV-75`, `EV-34`, `EV-84`, `EV-165`, `EV-171`, `EV-169`, `EV-196` → `CMD-160`, `CMD-161` |
| `POL-74` | When a workout sync finishes, record its result | `EV-197` → `CMD-159` |
| `POL-75` | When a workout sync finishes, mark sessions that failed twice | `EV-197` → `CMD-162` |
| `POL-76` | When the brief is due, send it | `EV-198` → `CMD-164` |
| `POL-77` | When something urgent happens, notify at once | `EV-42`, `EV-83`, `EV-148`, `EV-150` → `CMD-165` |
| `POL-78` | When something on the F36 list happens, notify at the reminder time | `EV-46`, `EV-50`, `EV-55`, `EV-74`, `EV-77`, `EV-87`, `EV-119`, `EV-133`, `EV-134`, `EV-170` → `CMD-165` |
| `POL-79` | When deletion is requested, delete the data in every module | `EV-155` → `CMD-167` |
| `POL-80` | When deletion is requested, delete the workouts on intervals.icu | `EV-155` → `CMD-168` |
| `RM-39` | Push window | `EV-25`, `EV-34`, `EV-36`, `EV-40`, `EV-41`, `EV-46`, `EV-51`, `EV-75`, `EV-169` |
| `RM-40` | Morning brief | `EV-44`, `EV-45`, `EV-46`, `EV-49`, `EV-54`, `EV-55`, `EV-75`, `EV-140`, `EV-148`, `EV-167`, `EV-168`, `EV-166` |
| `RM-41` | Settings | `EV-01`, `EV-02` |
| `AGG-Tenant` | Tenant | `CMD-153`, `CMD-166`, `CMD-167` |
| `AGG-TenantSettings` | Tenant settings | `CMD-154` |
| `AGG-Device` | Device | `CMD-155`, `CMD-156` |
| `AGG-BridgeConnection` | Bridge connection | `CMD-157`, `CMD-158`, `CMD-159` |
| `AGG-WatchWorkout` | Watch workout | `CMD-160`, `CMD-161`, `CMD-163` |
| `AGG-Notification` | Notification | `CMD-164`, `CMD-165` |
| `AGG-BridgeCleanup` | Bridge cleanup | `CMD-168` |
| `EV-193` | First sign-in | Users |
| `EV-194` | Push token rejected | F36 |
| `EV-195` | intervals.icu sync restored | F32, QA4 |
| `EV-196` | Workout push due | F32 |
| `EV-197` | Workout sync finished | F32, QA4 |
| `EV-198` | Morning brief due | F40 |
| `HS-29` | What happens to a deleted tenant's workouts when intervals.icu can't be reached? (resolved) | QA6 |
