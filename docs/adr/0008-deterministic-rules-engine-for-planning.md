# ADR-0008: A deterministic rules engine builds and adapts the training plan

**Date**: 2026-12-24
**Status**: accepted (2026-12-24)
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-528

## Context

Training plan generation and adaptation (F19–F27, F31) combine many rules:

- periodization;
- volume caps;
- spacing and interference;
- the session budget;
- conditions;
- readiness;
- injury return protocols.

Mistakes have real costs: overload and injury, or a winter session planned against a stale avalanche bulletin. The owner must be able to see why the plan changed, and to tune any threshold, because most of them are expert opinion (see the [design spec](../design-spec.md) and the research report).

QA5 requires that the same inputs produce the same plan, and that every rule has a Given/When/Then test.

## Decision

- Planning is **pure domain code** with no I/O:
  - `PlanGenerator.Generate(inputs, parameters) → plan + trace`;
  - `PlanAdjuster.Adjust(plan, events, parameters) → changes + trace`.
  The names are provisional, for stage 5.
- Rules are **explicit, ordered and parameterized**. Every threshold is a tenant setting with a default, so a parameter change can be traced.
- Each generated or changed session carries a **reason**, taken from the rule trace (F19).
- Plans are **versioned**. An adjustment creates a new version with a reason; past sessions are never rewritten.
- Every rule has at least one Given/When/Then unit test with its default parameters (QA5).
- **No LLM decides the plan.** An optional LLM layer may later explain changes and draft race-strategy notes from the trace and derived data (F33, HS-02). It is deferred, and it can't change a plan.

## Alternatives Considered

### Alternative 1: LLM-generated plans

An LLM is flexible and needs no rule code. Against it:

- its output isn't deterministic;
- it is hard to test;
- it can't be audited rule by rule;
- it needs health data sent to a model provider (QA6), plus the Garmin licence question (HS-02).

### Alternative 2: A general rules engine (e.g. a business-rules DSL or library)

Rules could change without a deploy. But it brings a new dependency and a second language for a few dozen rules, and it is harder to unit-test in the normal way. Plain C# with parameters covers the need.

### Alternative 3: An optimization solver (constraint programming)

A solver can find the best schedule under many constraints. But its results are harder to explain, and it adds a dependency that is unproven on the scale-to-zero budget (QA1, QA7). It can be reconsidered if rule-ordered placement proves too weak.

## Consequences

### Positive

- The plan is predictable, testable and explainable; the "why" comes from the trace.
- Thresholds can be tuned per tenant without code changes.
- No health data goes to an AI provider.

### Negative

- Every rule must be written and tested by hand, and rule interactions (budget vs spacing vs conditions) need careful ordering and tests.
- Adding a sport or protocol is a code change, not a configuration change.

### Risks

- Rule conflicts may produce an empty or poor week. Stage 3 must define what happens when no valid placement exists.
- Rule ordering is expert opinion. The owner may need to tune it early.
