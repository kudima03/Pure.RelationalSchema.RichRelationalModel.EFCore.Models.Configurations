# Changelog

All notable changes to Pure.RelationalSchema.RichRelationalModel.EFCore.Models.Configurations are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] — 2026-12-21

### Added

- **`IndexColumnConfiguration`** maps `IndexColumnEFCoreModel`, one column of an
  index: key (`IndexId`, `ColumnId`), a required `Position` with a unique index on
  (`IndexId`, `Position`), and a foreign key to the column.
- **`ForeignKeyColumnConfiguration`** maps `ForeignKeyColumnEFCoreModel`, one column
  pair of a foreign key: key (`ForeignKeyId`, `ReferencingColumnId`), a required
  `Position` with a unique index on (`ForeignKeyId`, `Position`), and foreign keys to
  the referencing and the referenced column.
- A test suite: metadata tests for every configuration and SQLite round-trip
  tests. CI now requires 98% line coverage and a 98% mutation score.

### Changed

- **Breaking:** Updated `Pure.RelationalSchema.RichRelationalModel.EFCore.Models` to
  `0.1.0-preview.1.0.0` and mapped its new shape. Composite index and foreign key
  column order is now stored: previously `(a, b)` could come back as `(b, a)`, and
  a composite foreign key could pair a referencing column with the wrong referenced
  column. Register the two new configurations in your `DbContext`.
  - **`ColumnConfiguration`** maps the required column `Position` with a unique
    index on (`TableId`, `Position`).
  - **`IndexConfiguration`** maps the index columns as a one-to-many relationship to
    `IndexColumnEFCoreModel` instead of a many-to-many relationship to the columns.
  - **`ForeignKeyConfiguration`** maps the column pairs as one one-to-many
    relationship to `ForeignKeyColumnEFCoreModel` instead of two many-to-many
    relationships for the referencing and the referenced columns.
- **Breaking:** Existing databases need a migration, and the generated one drops
  the old index and foreign key join tables. The old data never stored an order,
  so the order of composite index and foreign key columns cannot be recovered from
  it: re-save the schemas from their source after migrating.
- **Breaking:** **`ColumnConfiguration`** maps the column → column type foreign key
  (`TypeId`) with `DeleteBehavior.Restrict` instead of cascade delete. Deleting a
  column type that a column still uses now throws `DbUpdateException` and deletes
  nothing; previously it silently deleted every column of that type in every
  schema, and those columns from every index and foreign key. Unused column types
  can still be deleted, and deleting a schema still deletes its content. The
  migration drops this foreign key and adds it again with `ON DELETE RESTRICT`;
  data is kept.
- **Breaking:** In `Pure.RelationalSchema.RichRelationalModel.EFCore.Models`
  `0.1.0-preview.1.0.0`, `Equals`, `GetHashCode` and `ToString` throw
  `NotSupportedException` on every model: compare the `Id` values instead. A
  navigation collection passed to a model you add to the context must be a
  `List<T>`, not an array or a collection expression typed as `IEnumerable<T>`.
- **Breaking:** Updated `Pure.Primitives.Abstractions.EFCore.Converters` to
  `0.1.0-preview.1.0.0`, which brings `Pure.Primitives` 4.1.0 instead of 3.8.0.
  There, `Equals` throws `NotSupportedException` on every primitive and the
  `Current*` types read UTC.

## [0.1.0-preview.0.3.0] — 2026-11-11

### Added

- Added `net11.0` as a target framework.

### Changed

- Updated Pure.Primitives.Abstractions.EFCore.Converters, Pure.Primitives.Abstractions.EFCore.ValueComparers and Pure.RelationalSchema.RichRelationalModel.EFCore.Models to their .NET 11 releases.

## [0.1.0-preview.0.2.0] — 2026-10-22

- Maintenance release: bumped Pure.Primitives.Abstractions.EFCore.Converters to 0.1.0-preview.0.2.0, packed README into the package, and derived assembly versions from the release tag.

## [0.1.0-preview.0.1.2] — 2026-06-25

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.1] — 2026-06-07

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.0] — 2026-04-30

### Added

- **`SchemaConfiguration`** — `IEntityTypeConfiguration<SchemaEFCoreModel>` with a
  never-generated GUID key, a `Name` property (max length 64), and one-to-many
  navigations to `Tables` and `ForeignKeys`.
- **`TableConfiguration`** — `IEntityTypeConfiguration<TableEFCoreModel>` with a GUID
  key, `Name` (max length 64), a `SchemaId` foreign key, and one-to-many navigations
  to `Columns` and `Indexes`.
- **`ColumnConfiguration`** — `IEntityTypeConfiguration<ColumnEFCoreModel>` with a GUID
  key, `Name` (max length 64), `TableId` and `TypeId` foreign keys, and a many-to-one
  navigation to `ColumnType`.
- **`ColumnTypeConfiguration`** — `IEntityTypeConfiguration<ColumnTypeEFCoreModel>` with
  a GUID key and a `Name` property (max length 64, unique index).
- **`IndexConfiguration`** — `IEntityTypeConfiguration<IndexEFCoreModel>` with a GUID
  key, an `IsUnique` flag, a `TableId` foreign key, and a many-to-many navigation to
  `Columns`.
- **`ForeignKeyConfiguration`** — `IEntityTypeConfiguration<ForeignKeyEFCoreModel>` with
  a GUID key, `SchemaId`/`ReferencingTableId`/`ReferencedTableId` foreign keys, and
  many-to-many navigations to the referencing and referenced columns.

All GUID, string, and bool properties use converters and value comparers from the Pure
primitives ecosystem.
