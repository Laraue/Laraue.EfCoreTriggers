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

## Actions, groups and typed classes

- A new action: an action class in `Core/TriggerBuilders/Actions`, a fluent method on `TriggerActionsGroup<,>`,
  an abstract visitor in `Core/Visitors/TriggerVisitors` (only the dialect-specific part is abstract, e.g.
  `GetAbortSql`, `GetAssignmentSql`), a case in `TriggerActionVisitorFactory` and a registration in every
  provider's `ServiceCollectionExtensions`. A provider that can't do the action throws `NotSupportedException`
  from its visitor (`SetNew` on SQL Server and SQLite).
- Visitors build `SqlBuilder`, not strings: pass builders on and `Append` them, don't call `ToString()` in
  the middle. String literals go through `ISqlGenerator.GetSql`, which escapes quotes (MySQL also backslashes);
  don't hand-roll quoting.
- A group is a list of blocks. A `Condition` after an action starts a new block; `SplitByConditions` turns each
  block into its own group, so `ITrigger.Actions` has one group per block. A block may have else-actions
  (`ElseActionExpressions`); PostgreSQL, MySQL, Oracle and SQL Server render `IF ... ELSE ...`, SQLite has no
  ELSE and renders the else-branch as its own trigger with `WHEN NOT COALESCE(condition, 0)`
  (`SqliteTriggerActionsGroupVisitor.VisitElseBranch`).
- What the user can call depends on the type, so an action not valid in some trigger is not offered there
  instead of failing at runtime. Triggers are `BeforeTrigger` / `AfterTrigger` / `InsteadOfTrigger` (all derive
  from `Trigger<,>`, so a callback written for `Trigger<,>` still compiles through contravariance). Groups:
  `TriggerActionsGroup` -> `Condition` -> `ConditionalActionsGroup` (has `Else`) -> `Else` ->
  `ElseActionsGroup` (no `Else`), and the same chain for before-triggers (`BeforeActionsGroup`,
  `BeforeConditionalActionsGroup`, `BeforeElseActionsGroup`), which have `SetNew`. The derived groups are views
  over the same blocks (the protected constructor that takes the source group), not copies.
- A new fluent method has to be added to all six group classes as a `new` wrapper returning its own type,
  otherwise a chain loses its type and the next call (`Else`, `SetNew`) disappears. Put an action that only
  some triggers may use on the specific class, not on `TriggerActionsGroup<,>`.
- To check that something is not offered, write a throwaway file with the call and build it (`CS1061`), then
  delete it; don't commit compile-failure files.
- Changing the signature or return type of a public type is a binary break: recompile is needed, and the
  `Laraue.Linq2Triggers.*` packages need a new major version. Say so in the PR description.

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

Keys: `Postgres`, `SqlServer`, `MySql`, `Sqlite`, `Oracle`. The MySQL, SQL Server and Oracle credentials are in
each project's `appsettings.json`; start the containers with exactly those (`MYSQL_ROOT_PASSWORD`, `MSSQL_SA_PASSWORD`,
`APP_USER`/`APP_USER_PASSWORD`) and remove them afterwards. Name throwaway containers so they can't be mixed with
the developer's own. On Apple Silicon the SQL Server image runs with
`--platform linux/amd64`; Oracle works with `gvenzl/oracle-free:slim-faststart`.

Known failures, not caused by your change:

- SQLite on macOS: 9 tests in `SqlLiteNativeMathFunctionsTests` fail (SQLite math extension functions,
  not available on macOS).

CI (`.github/workflows/publish-nuget.yml`) runs unit and integration tests on every push, Oracle included.

## Backports and releases

- Changes are made on `master` (EF Core 11) first, then backported to `release/efcore-N`. Fetch first and base a
  backport on `origin/release/efcore-N`: a local `release/efcore-N` can be behind origin, and a check against it
  silently lacks features that are already there.
- Backport by cherry-picking the squash commits from `master` in order, one PR per line, titled
  `[EF Core N] Backport <what>, release <version>`. Resolve conflicts on the branch, then run every provider's
  tests there. Oracle can't be run on `master` (its test project does not build on net11), so check it on `release/efcore-10`, where its test
  project builds.
- Versions: the `Laraue.EfCoreTriggers.*` packages of a line get a new minor; `Laraue.Linq2Triggers.*` are shared,
  published from `master`, and must have the same version on every line (a breaking change: major). Bump before
  publishing, a published version can't be replaced. `dotnet pack -o <dir>` is a dry run for the packages.

## Docs

User-facing behaviour goes to `readme.md`: the table of available triggers per provider, the trigger naming
section, and provider differences. `Constants` is in `Laraue.Linq2Triggers.Core`.
