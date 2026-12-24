# CLAUDE.md — meal-math

This repo follows the App Portfolio cooperation rules in [`../platform/CLAUDE.md`](../platform/CLAUDE.md): the PA ticket flow and branch/commit naming, red-then-green test commits, ADRs (only the user marks them Accepted), autonomy tiers and self-merge, Terraform via CI only, and no secret values in git. Read that file first; this one only adds what's specific to meal-math.

## Jira

- Project **PA** (`https://lukaszkot03.atlassian.net`). Every meal-math epic and ticket carries the label **`meal-math`**.

## Repo-specific rules

- This repo is **public**. Anything committed is published, including history. Secrets, keys (APNs `.p8`, certificates) and personal data stay out of git; IDs that must be shared with CI go in GitHub Variables/Secrets.
- `docs/design-spec.md` is the design spec for the app (CrossPeak, design pipeline stage 1). The earlier Meal Math spec is in `docs/reference/meal-math-design-spec-2026-11-24.md`; when ADR-0001–0005 cite "design spec §N", they mean that file. Research and design notes live in `docs/reference/`.
- ADRs live in `docs/adr/` (Nygard format, numbered `0001-...`).
