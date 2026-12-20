# ADR-0005: Modular monolith: each module has its own projects, DbContext and schema

**Date**: 2026-12-19
**Status**: accepted (amendment proposed 2026-12-20: `Nutrition` in SharedKernel, Catalog starts with Domain only, see below)
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-59

## Context

Design spec §7 proposed one `Domain`/`Application`/`Infrastructure` set for the whole backend. Meal Math covers several areas with their own rules: the account, the ingredient and recipe catalog, meal planning, the kitchen (fridge and shopping), catering, body weight, and reminders. In one set of projects, nothing in the build stops these areas from reaching into each other's internals, and they tangle over time.

TaskHive solved this in its ADR-0001 (PA-102) with a modular monolith. Meal Math follows it, so the portfolio apps share one structure. Meal Math keeps its two hosts, though: the API and the jobs image entrypoint from ADR-0001.

## Decision

### Layout

```
src/
  BuildingBlocks/
    MealMath.SharedKernel/      TenantId, MealSlotId, Nutrition, TenantContext, ITenantOwned, IUnitOfWork, ITenantDataEraser, Result (no dependencies)
    MealMath.Persistence/       TenantScopedDbContext: tenant query filter, write guard, TenantId and MealSlotId converters (EF Core)
  Hosts/
    MealMath.Api/               controllers, filters, Mediator, UnitOfWorkBehavior, data protection
    MealMath.Jobs/              migrate entrypoint, later the scheduled jobs
  Modules/<Module>/
    MealMath.<Module>.Domain          Aggregates/, Entities/, ValueObjects/; depends only on SharedKernel
    MealMath.<Module>.Contracts       commands, queries and their result types (Mediator.Abstractions)
    MealMath.<Module>.Application     handlers, I<Module>DbContext (EF Core, no provider)
    MealMath.<Module>.Infrastructure  <Module>DbContext, migrations, Add<Module>Module
    MealMath.<Module>.UnitTests       domain unit tests
tests/
  MealMath.Architecture.Tests, MealMath.IntegrationTests
```

### Planned modules

| Module | Covers |
| --- | --- |
| Tenancy | Tenant, user profile, membership, settings, meal slots |
| Catalog | Ingredients, recipes |
| Planning | Scheduled meals, cooked batches, nutrition targets, daily summaries |
| Kitchen | Inventory, shopping lists |
| Catering | Providers, orders |
| Body | Weight entries, the Garmin connection |
| Notifications | Device registrations, notification log, reminders |

PA-59 creates Tenancy. Each other module is created by the first ticket that needs it.

### Boundaries

`MealMath.Architecture.Tests` enforces these, discovering every `MealMath.<Module>.<Layer>` assembly:

- A module's Domain depends only on SharedKernel.
- A module's Application doesn't depend on its Infrastructure.
- A module reaches another module only through that module's Contracts.
- SharedKernel and Persistence depend on no module.
- Controllers and filters in the API depend on modules only through Contracts. They send messages with `ISender` (ADR-0004).

### Persistence

- **Each module owns a DbContext and a schema in the one Azure SQL database.** The DbContext derives from `TenantScopedDbContext`, and the module has its own migrations history table in that schema. Tenancy uses `tenancy`.
- **`TenantScopedDbContext` applies ADR-0003's isolation to every module:** the named `Tenant` query filter on each `ITenantOwned` entity, and the write guard in `SaveChanges`.
- **Foreign keys don't cross modules.** A table in another module carries `TenantId` without a foreign key to `tenancy.Tenants`.
- **The jobs host's `migrate` entrypoint applies every module's migrations,** one DbContext after another. A new module adds its DbContext to `DatabaseMigrator`.
- **The first module's first migration replaces the pre-module one.** Tenancy's `InitialCreate` carries the API and jobs role grants, which used to be in the old `InitialCreate`. It also drops the old `mealmath.__EFMigrationsHistory`, plus the `mealmath` schema if it's then empty. Production has only ever applied that old `InitialCreate`, which held only the grants.

### Hard delete across modules

- Every module with tenant-owned tables registers an `ITenantDataEraser`. It deletes that module's rows for the tenant.
- `DeleteMyTenantCommand`, handled in Tenancy, runs every eraser first, then deletes the `Tenant`. Within `tenancy`, the cascade from `Tenants` removes the rest.
- There's no transaction across modules. If a delete fails partway, the tenant still exists, and running the delete again finishes it.
- `TenantDeletionTests` checks every table in every schema that has a `TenantId` column. A module that forgets its eraser fails that test.

### Adding a module

A module with use cases:
- adds its Contracts and Application assemblies to `AddMediator`'s `Assemblies` in the API;
- calls `Add<Module>Module` in both hosts;
- adds its DbContext to `DatabaseMigrator`;
- registers its `ITenantDataEraser`.

### Amendment: shared nutrition and a Domain-only Catalog (2026-12-20, proposed)

PA-60 added the nutrition math. Two things follow from it:

- **`Nutrition` is in SharedKernel.** Catalog computes it for recipes. Planning will store it as the eaten snapshot and the catering values, and sum it per day. A module's Domain depends only on SharedKernel, so the type both modules use goes there, like `MealSlotId`. Ingredient units, the ingredient line, per-serving and portion math are catalog rules and stay in `MealMath.Catalog.Domain`.
- **A module can start with only its Domain and UnitTests.** Catalog has no use cases until PA-61, so it isn't added to the hosts yet. `ModuleBoundaryTests` loads every layer of each module it finds, so Catalog joins those tests when PA-61 adds its other layers and wires it into the hosts. Until then, its Domain project referencing only SharedKernel keeps the Domain rule.

## Alternatives Considered

### Alternative 1: One Domain/Application/Infrastructure set with module folders
- **Pros**: fewer projects.
- **Cons**: the boundaries are only namespaces.
- **Why not**: project references make the boundaries visible, and the build and the architecture tests enforce them.

### Alternative 2: One shared DbContext and schema
- **Pros**: foreign keys and cascades across all tables, and a single migrations history.
- **Cons**: every module's entities meet in one model, which undoes the separation.
- **Why not**: per-module erasers keep the hard delete complete without cross-module foreign keys.

### Alternative 3: Keep the `mealmath` schema and history for Tenancy
- **Pros**: nothing changes in production.
- **Cons**: one module's schema name breaks the convention every other module follows.
- **Why not**: Tenancy hasn't shipped yet, so moving it now costs one guarded cleanup step.

## Consequences

### Positive
- Each area of the app can grow without reaching into another's internals, and the tests catch it if one does.
- A module could later move into its own service, because modules already talk only through Contracts.

### Negative
- Five projects per module.
- Several migrations histories, so the migrate entrypoint has to list every module.
- No database-level referential integrity across modules. Tenant deletion relies on every module's eraser.
