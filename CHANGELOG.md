# Changelog

All notable changes to Pure.Chart.RichRelationalModel.EFCore.Models.Configurations are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.9.0.0] — 2026-12-21

### Changed

- **Breaking:** **`ChartConfiguration`** now maps the chart → chart type
  (`TypeId`), chart → X axis (`XAxisId`) and chart → Y axis (`YAxisId`) foreign
  keys with `DeleteBehavior.Restrict` instead of cascade delete. Deleting a chart
  type or an axis that a chart still uses now throws `DbUpdateException` and
  deletes nothing; previously it silently deleted every chart that used it, with
  their series. Unused chart types and axes can still be deleted, and deleting a
  chart still deletes its series.
- **Breaking:** Existing schemas need a migration: it drops the three foreign keys
  and adds them again with `ON DELETE RESTRICT`. Data is kept.
- **Breaking:** Updated `Pure.Chart.RichRelationalModel.EFCore.Models` to
  `0.1.0-preview.11.0.0`, where `Equals`, `GetHashCode` and `ToString` throw
  `NotSupportedException` on every model: compare the `Id` values instead.
- **Breaking:** Updated `Pure.Primitives.Abstractions.EFCore.Converters` to
  `0.1.0-preview.1.0.0`, which brings `Pure.Primitives` 4.1.0 instead of 3.8.0.
  There, `Equals` throws `NotSupportedException` on every primitive and the
  `Current*` types read UTC.

## [0.1.0-preview.8.0.0] — 2026-12-17

### Added

- **`ChartSeriesConfiguration`** maps the new series `Color` property as a
  required column (max length 7, a `#RRGGBB` hex color) with the Pure string
  converter and comparer.

### Changed

- Updated `Pure.Chart.RichRelationalModel.EFCore.Models` to
  `0.1.0-preview.10.0.0`, which adds `Color` to `ChartSeriesEFCoreModel`.

### Breaking Changes

- Existing schemas need a migration: the series table gains a required
  `Color` column.

## [0.1.0-preview.7.0.0] — 2026-11-21

### Changed

- **`AxisConfiguration`** no longer declares a unique index on `Legend`, so
  several axes may carry the same legend. Each chart already has its own axes
  (one-to-one per role), and the unique legend kept two charts from both
  having an axis called "Month".

### Breaking Changes

- Existing schemas need a migration: the axes table drops the
  `IX_Axes_Legend` unique index.

## [0.1.0-preview.6.1.0] — 2026-11-11

### Added

- Support for .NET 11 (`net11.0` target framework).

### Changed

- Updated `Pure.Chart.RichRelationalModel.EFCore.Models` to
  `0.1.0-preview.9.0.0`, `Pure.Primitives.Abstractions.EFCore.Converters` to
  `0.1.0-preview.0.3.0` and `Pure.Primitives.Abstractions.EFCore.ValueComparers`
  to `0.1.0-preview.0.2.0`.

## [0.1.0-preview.6.0.0] — 2026-11-03

### Fixed

- **`ChartConfiguration`** now relates a chart to its series through
  `ChartSeriesEFCoreModel.ChartId` as a required one-to-many relationship
  with cascade delete. Previously EF Core created an extra nullable
  `ChartEFCoreModelId` column for the relationship and left `ChartId`
  without a foreign key constraint.

### Breaking Changes

- Existing schemas need a migration: the series table drops the
  `ChartEFCoreModelId` column and its `FK_Series_Charts_ChartEFCoreModelId`
  foreign key, and gains `FK_Series_Charts_ChartId` with cascade delete.

## [0.1.0-preview.5.0.0] — 2026-10-23

### Added

- **`ChartSeriesConfiguration`** now maps `ChartSeriesEFCoreModel.LineType`
  as a required string column of at most 16 characters. Existing schemas
  need a migration that adds the column.

### Changed

- Requires `Pure.Chart.RichRelationalModel.EFCore.Models`
  0.1.0-preview.8.0.0.

## [0.1.0-preview.4.2.0] — 2026-10-23

- Maintenance release: bumped Pure.Primitives.Abstractions.EFCore.Converters to 0.1.0-preview.0.2.0, packed README into the package, and derived assembly versions from the release tag.

## [0.1.0-preview.4.1.1] — 2026-06-25

- Maintenance release: dependency and build updates.

## [0.1.0-preview.4.1.0] — 2026-06-07

- Maintenance release: dependency and build updates.

## [0.1.0-preview.4.0.0] — 2026-04-26

### Removed

- **`AxisConfiguration`** no longer configures a `ChartId` property. Match
  the removal of that column from the underlying `AxisEFCoreModel` in
  `Pure.Chart.RichRelationalModel.EFCore.Models`.

## [0.1.0-preview.3.0.0] — 2026-04-20

### Changed

- **`SeriesConfiguration`** renamed to **`ChartSeriesConfiguration`**,
  configuring `ChartSeriesEFCoreModel` (renamed from `SeriesEFCoreModel`),
  matching the corresponding rename in
  `Pure.Chart.RichRelationalModel.EFCore.Models`.

## [0.1.0-preview.2.0.0] — 2026-02-27

### Fixed

- **`ChartConfiguration`** — the `XAxisNavigation` and `YAxisNavigation`
  one-to-one relationships now configure their foreign key on
  `ChartEFCoreModel.XAxisId` / `ChartEFCoreModel.YAxisId` respectively,
  instead of both incorrectly pointing at `AxisEFCoreModel.ChartId`.

## [0.1.0-preview.1.0.0] — 2026-02-18

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.2.1] — 2026-02-18

### Added

- All four configurations (`ChartConfiguration`, `ChartTypeConfiguration`,
  `AxisConfiguration`, `SeriesConfiguration`) now set an explicit EF Core
  value comparer — `GuidValueComparer` or `StringValueComparer` from the
  new `Pure.Primitives.Abstractions.EFCore.ValueComparers` dependency — on
  every converted `IGuid`/`IString` property, alongside the existing value
  converters.

## [0.1.0-preview.0.2.0] — 2026-02-18

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.0] — 2026-02-16

### Added

Initial release. `IEntityTypeConfiguration<T>` implementations for the
Pure.Chart rich relational model, using converters from
`Pure.Primitives.Abstractions.EFCore.Converters`:

- **`ChartConfiguration`** — configures `ChartEFCoreModel`: GUID `Id`
  primary key, `Title` (max length 64) and `Description` string columns,
  a required `TypeId` foreign key to `ChartTypeEFCoreModel`, and one-to-one
  `XAxisNavigation`/`YAxisNavigation` relationships to `AxisEFCoreModel`.
- **`ChartTypeConfiguration`** — configures `ChartTypeEFCoreModel`: GUID
  `Id` primary key and a unique, required `Name` string column (max
  length 64).
- **`AxisConfiguration`** — configures `AxisEFCoreModel`: GUID `Id`
  primary key, a required `ChartId` GUID column, and a unique, required
  `Legend` string column (max length 64).
- **`SeriesConfiguration`** — configures `SeriesEFCoreModel`: GUID `Id`
  primary key, required `Legend` (max length 64), `XAxisSource`, and
  `YAxisSource` string columns, and a required `ChartId` GUID column.
