# AGENTS.md

Notes for coding agents working on Laraue.EfCoreTriggers.

This is `release/efcore-5`, the EF Core 5 line (packages 5.x, netstandard2.1). The latest major is developed on
`master`; changes are made there first and backported here by cherry-picking. The `Laraue.Linq2Triggers.*`
packages (netstandard2.1) are shared by both lines and published from `master`: keep their code and versions
here identical to `master`, a different build with the same version would be skipped by NuGet.

## Layout

- `src/Laraue.Linq2Triggers.Core`: trigger model (`Trigger<,>`, `ITrigger`, `UpdateOfTrigger`), `Constants`
  (naming), `SqlBuilder`, base visitors. No EF Core dependency.
- `src/Laraue.Linq2Triggers.Providers.<Db>`: SQL generation per database (`<Db>TriggerVisitor` and action visitors).
- `src/Laraue.EfCoreTriggers.Common`: EF Core integration: `EntityTypeBuilderExtensions` (`AfterInsert`,
  `AfterUpdateOf`, ...), migrations (`TriggerModelDiffer`).
- `src/Laraue.EfCoreTriggers.<Db>`: `Use<Db>Triggers()` and `Add<Db>Services()` per provider.
- `tests/Laraue.EfCoreTriggers.Tests`: shared test library: entities (`SourceEntity`, `DestinationEntity`),
  `DynamicDbContext`, and the abstract test classes every provider inherits.
- `tests/Laraue.EfCoreTriggers.<Db>Tests`: provider test projects, `Unit/` and `Native/` folders.

## How a trigger becomes SQL

1. `entity.AfterUpdate(...)` builds an `ITrigger` and stores it as an entity annotation named `trigger.Name`
   (always prefixed with `Constants.AnnotationKey`, `LC_TRIGGER_`).
2. When migrations are diffed, `TriggerModelDiffer.ConvertTriggerAnnotationsToSql` replaces each annotation
   value with `ITriggerVisitor.GenerateCreateTriggerSql(trigger)`. The SQL string is what migrations compare,
   so any change of the generated SQL or of the name recreates the trigger in the user's next migration.
   The model is cached and shared between contexts, and on EF Core 5–8 its annotations are a `SortedDictionary`
   that EF Core enumerates directly: never write into it. The conversion builds a converted copy and swaps it in
   with one assignment (#88, concurrent `CreateTables()` threw "Collection was modified").
3. Trigger names come from `Constants.GetTriggerName`; triggers restricted to columns (`BeforeUpdateOf` /
   `AfterUpdateOf`) use `Constants.GetTriggerNameWithMembers`, which by default appends `_OF_` + an FNV-1a
   hash of the members. Defaults live in `Constants` as private `...Internal` methods; keep new naming
   defaults there too. Names must not depend on the current culture (use `ToUpperInvariant`).

## Provider differences to keep in mind

- SQL Server has no BEFORE triggers (`AvailableTriggerTimes`), its body iterates `Inserted`/`Deleted` cursors.
- MySQL has no INSTEAD OF and no `UPDATE OF`: `UpdateOf` wraps the body in `IF NOT (NEW.col <=> OLD.col) ... THEN`,
  so it fires on a changed value, while other providers fire when the column is in the `SET` list.
- SQLite creates a separate trigger per action group (name suffix `_0`, `_1`, ...).
- PostgreSQL creates a function plus a trigger; `INSTEAD OF` triggers can't have a column list.
- Oracle: the generated `INSERT ... SELECT :NEW."Col";` has no `FROM DUAL`; it works on the Oracle 23ai
  used in tests and CI, older Oracle versions may reject it.

## Tests

The rule: describe a situation once (the way a user writes the trigger) and check it on every provider,
so a provider can't be forgotten.

- **Unit tests** (`[UnitTest]`): an abstract class in `tests/Laraue.EfCoreTriggers.Tests/Tests/Unit`, like
  `UnitRawSqlTests` or `UnitUpdateOfTriggerTests`. Each scenario is a `[Fact]` in the base class with a
  `protected abstract string Expected...Sql` property; each provider project has a `<Db>Unit...Tests` subclass
  that defines the exact SQL. A new scenario fails to compile until every provider defines its SQL.
- **Integration tests** (`[IntegrationTest]`, `[Collection("IntegrationTests")]`): an abstract class in
  `tests/Laraue.EfCoreTriggers.Tests/Tests/Native/TriggerTests` (`InsertTests`, `UpdateTests`, `UpdateOfTests`)
  inheriting `BaseTriggerTests`; each provider has a `<Db>Native...Tests` subclass in `Native/`. They create the
  database, save/update entities and check the rows written by the trigger. Cover each action kind (Insert,
  Delete, Update, Upsert, InsertIfNotExists), conditions and an action sequence.
- A scenario a provider can't support: make the base `[Fact]` virtual and override it in that provider with
  `[Fact(Skip = "...")]`, or let the expected SQL be `null` and assert the exception (see
  `UnitUpdateOfTriggerTests.BeforeUpdateOf_...`).
- Compare whole values with `Assert.Equal`: the full SQL, the full trigger name, the full exception message.
  Don't use `Contains` / `DoesNotContain` / regexes, they keep passing when the output breaks.
- `SqlBuilder` joins lines with `\r\n`; write multi-line expected SQL as `"line\r\n" + "line"`. Generated SQL
  can contain trailing spaces and blank indented lines (condition blocks), keep them in the expected string.
- To get SQL for a new scenario: write the test with a placeholder, generate the SQL once, read it and check it
  is right before pasting it as expected. A snapshot of wrong SQL proves nothing.

### Pitfalls

- Don't dispose `DynamicDbContext` in unit tests: `Dispose` runs the down migration and deletes the database.
  Build the model with `new DynamicDbContext(options, setup)` and read `dbContext.Model` (EF Core 5 has no
  `IDesignTimeModel`), as `UnitUpdateOfTriggerTests` and the migration differ tests do.
- `new ModelBuilder()` has no conventions, so the entity has no properties: fine for testing expression
  parsing, wrong for anything that looks up properties. Use a provider's `ContextOptionsFactory` instead.
- Tests that change static `Constants` (naming) must restore them in `finally` and stay in the
  `IntegrationTests` collection so they don't run in parallel with trigger creation.
- `UseOracle`/`UseMySQL`/... live in the provider test projects, not in the shared `Tests` project.

## Running tests

```bash
dotnet build
dotnet test --filter 'Category!=IntegrationTest'
dotnet test --filter 'Category=IntegrationTest'
```

Integration tests need the databases from `docker-compose.yaml` (PostgreSQL, SQL Server, MySQL, Oracle).
Connection strings are in each test project's `appsettings.json` and can be overridden with environment
variables, e.g. when the default ports are taken:

```bash
ConnectionStrings__Postgres="User ID=postgres;Password=postgres;Host=localhost;Port=55432;Database=efcoretriggers;" dotnet test tests/Laraue.EfCoreTriggers.PostgreSqlTests
```

Keys: `Postgres`, `SqlServer`, `MySql`, `Sqlite`, `Oracle`. On Apple Silicon the SQL Server image runs with
`--platform linux/amd64`; Oracle works with `gvenzl/oracle-free:slim-faststart`.

Known failures, not caused by your change:

- SQLite on macOS: 9 tests in `SqlLiteNativeMathFunctionsTests` fail (SQLite math extension functions,
  not available on macOS).

CI (`.github/workflows/publish-nuget.yml`) runs unit and integration tests on every push, Oracle included.

## Docs

User-facing behaviour goes to `readme.md`: the table of available triggers per provider, the trigger naming
section, and provider differences. `Constants` is in `Laraue.Linq2Triggers.Core`.
