# ADR-0004: Commands and queries through Mediator, with handlers in Application

**Date**: 2026-12-19
**Status**: accepted (amended 2026-12-19: modules, see ADR-0005; amendment proposed 2026-12-21: expected failures as `Result`, see below)
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-59

## Context

PA-59 added the first use cases: provisioning a tenant, reading the signed-in user, and deleting the user's tenant. At first the controller and the tenant filter used `MealMathDbContext` and a `TenantProvisioner` from Infrastructure directly, and `MealMath.Application` stayed empty.

TaskHive solved the same problem in its ADR-0008 (PA-108). Meal Math follows it, so the portfolio apps share one structure. Meal Math has a single module, so it has no Contracts project. Its Application project holds both the messages and their handlers.

## Decision

### Messages and handlers

- **Use cases are commands and queries** dispatched through [Mediator](https://github.com/martinothamar/Mediator) (`Mediator.Abstractions` and `Mediator.SourceGenerator` 3.x, MIT).
- **Messages and handlers live in `MealMath.Application`,** under `Commands/` and `Queries/`. Examples are `EnsureTenantCommand` with `EnsureTenantHandler`, and `GetMeQuery` with `GetMeHandler`.
  - Messages carry primitives, not domain types.
  - Handlers are public, because the source generator runs in the API and must see them.
- **Handlers reach the database through `IMealMathDbContext`,** which Application defines: its `DbSet`s plus `IUnitOfWork`. `MealMathDbContext` in Infrastructure implements it, and `AddPersistence` registers it.
  - Application depends on EF Core, never on a database provider.
  - SQL Server error numbers are matched only in the API.
- **`TenantContext` moves to Application,** because handlers set it and the DbContext reads it.

### Unit of work

- **Handlers don't call `SaveChangesAsync`.** `UnitOfWorkBehavior` in the API is a pipeline behavior for commands only (`where TMessage : IBaseCommand`), and it saves `IUnitOfWork` after the handler returns.
- **Queries never save.**
- **A lost race on a unique key returns 409 Conflict.** `UniqueConstraintConflictHandler`, an `IExceptionHandler` in the API, turns a `DbUpdateException` caused by SQL Server errors 2601 or 2627 into 409 with a ProblemDetails body. Other database errors stay 500.
  - Today the only such race is two parallel first requests from a new user (ADR-0003, as amended). Exactly one tenant is created, and the client retries the 409.

### API

- The API references `Mediator.SourceGenerator` and calls `AddMediator` with `ServiceLifetime.Scoped`, because handlers depend on the scoped DbContext and `TenantContext`. `Assemblies` lists `MealMath.Application`.
- **Controllers and MVC filters depend on `ISender` only.** They build messages from `ApiControllerBase`'s user properties and route values. `TenantResolutionFilter` sends `EnsureTenantCommand`.
- `MealMath.Architecture.Tests` fails if anything in `MealMath.Api.Controllers` depends on `MealMath.Infrastructure`.

### Amendment: modules (2026-12-19)

With modules (ADR-0005), Meal Math now matches TaskHive's ADR-0008 exactly:

- **Messages live in each module's Contracts project.** Tenancy's are in `MealMath.Tenancy.Contracts`: `EnsureTenantCommand`, `DeleteMyTenantCommand`, `GetMeQuery` and `Me`.
- **Handlers live in the module's Application project,** against `I<Module>DbContext`. Tenancy's handlers use `ITenancyDbContext`.
- **`TenantContext`, `IUnitOfWork` and `ITenantDataEraser` live in `MealMath.SharedKernel`.**
- **`UnitOfWorkBehavior` saves every `IUnitOfWork` in the request scope,** one per module DbContext.
- **`AddMediator`'s `Assemblies` lists each module's Contracts and Application assemblies.**
- **The architecture test** fails if controllers or filters depend on any module assembly other than a Contracts one.

### Amendment: expected failures as `Result` (2026-12-21, proposed)

PA-61 added the first use cases that can fail for reasons the client must see: a value out of range, an unknown or another tenant's ingredient, or a name that's already taken.

- **A handler returns `Result` or `Result<T>` for an expected failure,** and its message declares that response, e.g. `CreateIngredientCommand : ICommand<Result<Guid>>`. Domain factories already return `Result`, so the handler passes their error through. Exceptions stay for bugs and infrastructure faults.
- **Controllers map the error to ProblemDetails** through `ApiControllerBase.Problem(Error)`. `NotFound` gives 404, `Validation` 400, `Forbidden` 403 and `Conflict` 409, with the error's description as `detail`.
- **A uniqueness rule is checked in the handler first,** so the client gets a specific message such as "An ingredient named 'Egg' already exists." The unique index stays. A lost race still reaches `UniqueConstraintConflictHandler` and returns its generic 409.
- **Another tenant's row is `NotFound`,** because the tenant filter hides it, so the API doesn't reveal that it exists.
- `UnitOfWorkBehavior` still saves after a failed command. A handler adds or changes nothing before it fails, so the save is a no-op.

## Alternatives Considered

### Alternative 1: MediatR
- **Pros**: the best-known API.
- **Cons**: since v13 it's under the Reciprocal Public License 1.5 or a commercial license.
- **Why not**: Mediator offers the same model under MIT, with compile-time dispatch.

### Alternative 2: A hand-rolled dispatcher
- **Pros**: no dependency.
- **Cons**: registration, pipeline behaviors and diagnostics would be ours to build.
- **Why not**: Mediator's source generator gives all three, and reports a message without a handler at build time.

### Alternative 3: Repositories instead of a DbContext interface
- **Pros**: Application has no EF Core dependency.
- **Cons**: a repository method per query shape.
- **Why not**: `DbSet` and LINQ already are the repository. Keeping the provider out of Application is enough.

### Alternative 4: The provisioning handler saves and recovers from the race itself
- **Pros**: every parallel first request succeeds, with no 409.
- **Cons**: one handler breaks the "handlers never save" rule, and Application would need the change tracker and a way to recognise a duplicate key.
- **Why not**: it's consistent with TaskHive, and only the first sign-in can race.

## Consequences

### Positive
- One small handler per use case, and controllers depend only on `ISender`.
- Saving, and later validation, logging and transactions, live in pipeline behaviors.
- A message without a handler fails the build.

### Negative
- One more indirection between a controller and its use case.
- Parallel first requests from a brand-new user can return 409, so the client must retry.
- `GET /api/v1/me` now returns the name stored at provisioning, not the token's current `name` claim.
