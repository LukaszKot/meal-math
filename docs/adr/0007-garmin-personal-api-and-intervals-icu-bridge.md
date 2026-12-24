# ADR-0007: Read Garmin through the Personal API, put workouts on the watch through intervals.icu

**Date**: 2026-12-24
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-528

## Context

CrossPeak needs two things from Garmin:

- **Read**: activities (with FIT files), sleep, HRV, Body Battery, stress, VO2max and weight (F16, F24, F25, F32).
- **Write**: planned structured workouts on the watch, so the athlete can follow them (F32).

The owner stays on the **Garmin Connect Personal API** tier. It is free, covers the owner's own data only, and is read-only. An API key is exchanged for a JWT that is valid 24 h, and the tier offers about 26 GET endpoints. It has no endpoints for workout writes, training status, readiness or load. The Training and Courses APIs need the Starter tier or above, which needs a business application. The owner rules that out.

The owner currently follows a Garmin Coach running plan. That plan lives in Garmin's calendar, which the Personal API doesn't expose.

## Decision

### Read

An Integrations module calls the Personal API from the jobs image:

- every 2–3 h during the day, plus a morning run for sleep and HRV (QA3);
- the key is kept in Key Vault;
- FIT files go to Blob Storage;
- Garmin payloads are translated at the module boundary (anti-corruption layer), so no Garmin types leak into training modules.

The connection is shared with the Nutrition weight import (F16).

### Write

The default route goes through **intervals.icu**, which is free for API use and the Garmin upload:

1. The Integrations module creates each structured planned session as an intervals.icu event (`POST /api/v1/athlete/{id}/events`).
2. intervals.icu's official Garmin link pushes the next ~7 days to the Garmin Connect calendar.
3. The watch syncs from Garmin Connect.

CrossPeak stays the source of truth. A changed or deleted session is updated or deleted in intervals.icu too.

The fallback is a downloadable `.fit` workout file, generated with the Garmin FIT C# SDK, for any session.

### Garmin Coach

The athlete enters the Coach plan’s weekly pattern by hand (F21). Completed Coach runs are matched on import. When CrossPeak’s own running planner takes over (delivery phase 5), the Coach plan is ended in Garmin, so the two plans don't collide on the watch.

## Alternatives Considered

### Alternative 1: Garmin Starter tier or Training API

This is a direct, supported workout write. But it needs a business application that the owner won't make, and it may cost money.

### Alternative 2: Unofficial Garmin Connect libraries (password login)

They can write workouts directly. Against them:

- they break the Garmin terms;
- they break whenever MFA or login changes;
- they store the owner's Garmin password.

Rejected.

### Alternative 3: Connect IQ watch app

It would show CrossPeak workouts on the watch directly. But it means a separate Monkey C codebase and sideloading or store review, for one user. It is listed as a non-goal for now.

### Alternative 4: FIT file only

It has no third party. But the athlete must copy every workout to the watch by hand, so it stays the fallback only.

## Consequences

### Positive

- No Garmin business tier and no unofficial access.
- Structured workouts reach the watch with no manual step once intervals.icu is linked.

### Negative

- A third party (intervals.icu) holds planned workouts and a Garmin link. This is the only planned-workout data that leaves the app (QA6).
- Only about 7 days ahead reach the watch, so a later week appears as days pass.
- Training status, readiness and load from Garmin aren't available. CrossPeak computes its own (F24, F25).

### Risks

- **HS-01**: the owner has not yet confirmed that intervals.icu is acceptable.
- **HS-05**: the Personal API's rate limits, and whether FIT downloads keep Garmin-proprietary fields, are unknown until a spike.
- **HS-06**: whether intervals.icu events arrive on the watch as structured steps is unknown until a spike.
- intervals.icu's free tier and AI-use terms can change. If the bridge stops working, the FIT fallback still works.
- **HS-02**: Garmin's reported licence clause on AI use of its data must be checked before any LLM layer.
