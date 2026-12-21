# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All `dotnet` commands must be run from the `./src` directory.

```bash
dotnet restore
dotnet build --no-restore -warnaserror
dotnet format --verify-no-changes             # check code style (CI enforces this)
dotnet format && csharpier format .           # auto-fix code style
dotnet test --no-build --verbosity normal     # run xUnit tests
dotnet pack --configuration Release -p:Version=<version> --output .
```

CI additionally passes `-p:AssemblyVersion` (pinned to the major) and `-p:FileVersion`; see `.github/workflows/publish-nuget.yml`.

## Architecture

This is a **configurations-only NuGet library** — no domain logic, no data access, just EF Core `IEntityTypeConfiguration<T>` implementations for the rich relational schema model.

**Eight sealed record configurations, one per entity:**

- `SchemaConfiguration` → `SchemaEFCoreModel` — configures the root schema entity with its tables and foreign keys navigations
- `TableConfiguration` → `TableEFCoreModel` — configures table entities belonging to a schema, with columns and indexes navigations
- `ColumnConfiguration` → `ColumnEFCoreModel` — configures column entities belonging to a table, with a required `Position` (unique per table) and a many-to-one type navigation whose foreign key uses `DeleteBehavior.Restrict`
- `ColumnTypeConfiguration` → `ColumnTypeEFCoreModel` — configures column type entities with a unique name index
- `IndexConfiguration` → `IndexEFCoreModel` — configures index entities with a one-to-many index columns navigation
- `IndexColumnConfiguration` → `IndexColumnEFCoreModel` — configures one column of an index: key (IndexId, ColumnId), required `Position` (unique per index), many-to-one column navigation
- `ForeignKeyConfiguration` → `ForeignKeyEFCoreModel` — configures foreign key entities with referencing/referenced table navigations and a one-to-many foreign key columns navigation
- `ForeignKeyColumnConfiguration` → `ForeignKeyColumnEFCoreModel` — configures one column pair of a foreign key: key (ForeignKeyId, ReferencingColumnId), required `Position` (unique per foreign key), referencing and referenced column navigations

Column, index and foreign key order is stored in `Position`; there are no many-to-many join tables. Column types are a shared lookup, so deleting one that is still used must fail (`Restrict`); every other relationship cascades.

All GUID and String properties go through `GuidTypeConverter`/`GuidValueComparer` and `StringTypeConverter`/`StringValueComparer` from `Pure.Primitives.Abstractions.EFCore.Converters` and `Pure.Primitives.Abstractions.EFCore.ValueComparers`. The `IsUnique` bool on `IndexConfiguration` uses the corresponding Bool converter and comparer. Every `Position` uses `IntTypeConverter` and `NumberValueComparer<int>`.

**Multi-targeting:** net7.0, net8.0, net9.0, net10.0, net11.0. `IsAotCompatible = true` — no reflection-based patterns.

**Package validation:** `EnablePackageValidation = true` with `PackageValidationBaselineVersion = 0.1.0-preview.0.3.0`. Breaking API changes fail the build.

**Publishing:** triggered by pushing a semver tag (pattern `*.*.*`). The tag name becomes the `PackageVersion`. Packages are published to both GitHub Packages and NuGet.org.

**Tests:** one xUnit test project targeting net11.0 under `./src/Tests/`: one metadata test class per configuration (a convention-free `ModelBuilder`), model tests on the full model, and SQLite in-memory round-trip tests (column, index and foreign key order, duplicate positions, delete behaviour). CI enforces 98% line coverage and a 98% Stryker mutation score.

## Code Style

Enforced via `./src/.editorconfig` and checked in CI with `dotnet format --verify-no-changes` and `csharpier check .`:

- No `var` — always use explicit types
- No expression-bodied methods or constructors; expression-bodied properties and accessors are required
- File-scoped namespace declarations (`namespace Foo.Bar;`)
- `using` directives outside the namespace
- Discard unused expression results with `_ =` rather than calling as a statement
- Private fields: `_camelCase` prefix
- No implicit `new()` when the type is not apparent from context
- Max line length: 90 characters
- `using System.*` sorted before other usings, no blank line between groups

## Commit Messages

Do not mention Claude or AI assistance in commit messages.
