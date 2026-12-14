# Entity Framework Core Triggers

EfCoreTriggers is the library to write native SQL triggers using EFCore model builder. Triggers are automatically
translating into SQL and adding to migrations.

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.Common)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.Common)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.Common)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.Common)

#### Versions compatability
Package major version matches an EF Core major version it uses. The latest major is developed on `master`, previous majors are maintained on `release/efcore-N` branches.

| Package version | Minimal required .NET version | 
|-----------------|-------------------------------|
| 11.x.x          | NET 11.0                      |
| 10.x.x          | NET 10.0                      |
| 9.x.x           | NET 8.0                       |
| 8.x.x           | NET 8.0                       |
| 7.x.x           | NET 6.0                       |
| 6.x.x           | NET 6.0                       |
| 5.x.x           | NET standard 2.1              |

Install the provider package corresponding to your target database.

```sh
dotnet add package Laraue.EfCoreTriggers.PostgreSql
dotnet add package Laraue.EfCoreTriggers.MySql
dotnet add package Laraue.EfCoreTriggers.SqlServer
dotnet add package Laraue.EfCoreTriggers.SqlLite
dotnet add package Laraue.EfCoreTriggers.Oracle
```

### Basic usage

The library has extensions for EntityBuilder to configure DbContext.

After update Transaction entity, update records in the table with UserBalance entities.

```cs
modelBuilder.Entity<Transaction>()
    .AfterUpdate(trigger => trigger
        .Action(action => action
            .Condition(tableRefs => tableRefs.Old.IsVeryfied && tableRefs.New.IsVeryfied) // Executes only if condition met 
            .Update<UserBalance>(
                (tableRefs, userBalances) => userBalances.UserId == tableRefs.Old.UserId, // Will be updated entities with matched condition
                (tableRefs, oldBalance) => new UserBalance { Balance = oldBalance.Balance + tableRefs.New.Value - tableRefs.Old.Value }))); // New values for matched entities.
```

After insert Transaction entity, upsert record in the table with UserBalance entities.

```cs
modelBuilder.Entity<Transaction>()
    .AfterDelete(trigger => trigger
        .Action(action => action
            .Condition(tableRefs => tableRefs.Old.IsVeryfied)
            .Upsert(
                (tableRefs, balances) => tableRefs.Old.UserId == balances.UserId, // If this field will match more than 0 rows, will be executed update operation for these rows else insert
                tableRefs => new UserBalance { UserId = tableRefs.Old.UserId, Balance = tableRefs.Old.Value }, // Insert, if value didn't exist
                (tableRefs, oldUserBalance) => new UserBalance { Balance = oldUserBalance.Balance + tableRefs.Old.Value }))); // Update all matched values
```

Conditions placed before the first action are combined by AND. A condition placed after an action guards only the actions that follow it:

```cs
modelBuilder.Entity<Transaction>()
    .AfterInsert(trigger => trigger
        .Action(action => action
            .Condition(tableRefs => tableRefs.New.Value > 100)
            .Insert(tableRefs => new Audit { Kind = "big" }) // Only when Value > 100
            .Condition(tableRefs => tableRefs.New.Value < 5)
            .Insert(tableRefs => new Audit { Kind = "small" }))); // Only when Value < 5
```

`Else` starts the else-branch of the condition: the actions after it are performed when the condition is not passed (also when it is NULL).
It is available only right after a condition and its actions, so `Insert(...).Else()` without a condition and a second `Else()` for the same condition do not compile:

```cs
modelBuilder.Entity<Transaction>()
    .AfterInsert(trigger => trigger
        .Action(action => action
            .Condition(tableRefs => tableRefs.New.Value > 100)
            .Insert(tableRefs => new Audit { Kind = "big" })
            .Else()
            .Insert(tableRefs => new Audit { Kind = "regular" })));
```

A condition placed after the else-branch starts a new block. SQLite has no ELSE in a trigger, so the else-branch becomes a separate trigger there.

After delete Transaction entity, execute raw SQL. Pass deleted entity fields as arguments. 

```cs
modelBuilder.Entity<Transaction>()
    .AfterDelete(trigger => trigger
        .Action(action => action
            .ExecuteRawSql("PERFORM recalc_balance({0}, {1})"), tableRefs => tableRefs.Old.UserId, tableRefs => tableRefs.Old.Amount)));
```

Also, different trigger functions can be used to generate the SQL.  
```
TriggerFunctions.GetTableName<Transaction>();
TriggerFunctions.GetColumnName<Transaction>(transaction => transaction.Value);
```

### All available triggers

| Trigger           | PostgreSql | SQL Server | SQLite | MySQL | Oracle |
|-------------------|------------|------------|--------|-------|--------|
| Before Insert     | +          | -          | +      | +     | +      |
| After Insert      | +          | +          | +      | +     | +      |
| Instead Of Insert | +          | +          | +      | -     | +      |
| Before Update     | +          | -          | +      | +     | +      |
| After Update      | +          | +          | +      | +     | +      |
| Instead Of Update | +          | +          | +      | -     | +      |
| Before Update Of  | +          | -          | +      | +     | +      |
| After Update Of   | +          | +          | +      | +     | +      |
| Before Delete     | +          | -          | +      | +     | +      |
| After Delete      | +          | +          | +      | +     | +      |
| Instead Of Delete | +          | +          | +      | -     | +      | 

### Triggers on specific columns

`BeforeUpdateOf` and `AfterUpdateOf` fire only when the listed columns are updated.

```csharp
modelBuilder.Entity<Post>()
    .AfterUpdateOf(x => new { x.Title, x.Body }, trigger => trigger
        .Action(action => action
            .Insert(refs => new PostHistory { PostId = refs.New.Id, Title = refs.New.Title })));
```

PostgreSQL, SQLite and Oracle use the native `UPDATE OF` clause.
SQL Server has no such clause, so the body runs when any of the columns is in the `SET` list (`UPDATE(column)`), even if the value is the same.
MySQL has no such clause either, so the body runs only when the value of any of the columns has actually changed.

### Available actions after trigger has worked

- Insert
- InsertIfNotExists
- Update
- Upsert
- Delete
- ExecuteRawSql
- Abort
- SetNew

### Aborting the statement and changing the new row

`Abort` raises an error with the passed message, the statement that fired the trigger is rolled back.
It works in any trigger, together with `Condition` it validates the data:

```csharp
modelBuilder.Entity<Post>()
    .AfterUpdate(trigger => trigger
        .Action(action => action
            .Condition(refs => refs.New.Version < refs.Old.Version)
            .Abort("Version can't decrease")));
```

`SetNew` changes values of the row that is being inserted or updated, only the assigned members are changed.
It is available in `BeforeInsert`, `BeforeUpdate` and `BeforeUpdateOf` triggers only: the action is not offered in other triggers (the callback of these methods is a `BeforeTrigger`, its group is a `BeforeActionsGroup`):

```csharp
modelBuilder.Entity<Post>()
    .BeforeUpdate(trigger => trigger
        .Action(action => action
            .SetNew(refs => new Post { Version = refs.Old.Version + 1, UpdatedAt = DateTime.UtcNow })));
```

`SetNew` is not supported by SQL Server (it has no BEFORE triggers) and SQLite (`NEW` is read-only in its triggers), the SQL generation throws `NotSupportedException` there.
MySQL allows an `Abort` message of up to 128 characters.

### SQLite table rebuilds

SQLite can't alter many things in place (changing a column, dropping a column, adding or dropping a foreign key, a primary key or a constraint), so EF Core copies the rows to a new table, drops the old one and renames the new one. Dropping a table drops its triggers. The SQLite provider creates the triggers of such a table again at the end of the same migration, so they survive the rebuild. They are created with `CREATE TRIGGER IF NOT EXISTS`, which makes it safe for a table that was not actually rebuilt.

## Laraue.EfCoreTriggers.PostgreSql

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.PostgreSql)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.PostgreSql)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.PostgreSql)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.PostgreSql)

### Basic usage

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseNpgsql("User ID=test;Password=test;Host=localhost;Port=5432;Database=test;")
    .UsePostgreSqlTriggers()
    .Options;

var dbContext = new TestDbContext(options);
```

## Laraue.EfCoreTriggers.MySql

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.MySql)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.MySql)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.MySql)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.MySql)

### Basic usage

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseMySql("server=localhost;user=test;password=test;database=test;", new MySqlServerVersion(new Version(8, 0, 22))))
    .UseMySqlTriggers()
    .Options;

var dbContext = new TestDbContext(options);
```

## Laraue.EfCoreTriggers.SqlServer

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.SqlServer)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.SqlServer)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.SqlServer)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.SqlServer)

### Basic usage

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseSqlServer("Data Source=(LocalDb)\\v15.0;Database=test;Integrated Security=SSPI;")
    .UseSqlServerTriggers()
    .Options;

var dbContext = new TestDbContext(options);
```
## Laraue.EfCoreTriggers.SqlLite

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.SqlLite)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.SqlLite)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.SqlLite)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.SqlLite)

### Basic usage

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseSqlite("Filename=D://test.db")
    .UseSqlLiteTriggers()
    .Options;

var dbContext = new TestDbContext(options);
```

## Laraue.EfCoreTriggers.Oracle

[![latest version](https://img.shields.io/nuget/v/Laraue.EfCoreTriggers.Oracle)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.Oracle)
[![latest version](https://img.shields.io/nuget/dt/Laraue.EfCoreTriggers.Oracle)](https://www.nuget.org/packages/Laraue.EfCoreTriggers.Oracle)

### Basic usage

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseOracle("Data Source=localhost:1521/FREEPDB1;User Id=oracle;Password=oracle;")
    .UseOracleTriggers()
    .Options;

var dbContext = new TestDbContext(options);
```

## Customization

Any service using for generation SQL can be replaced.

```cs
private class CustomDbSchemaRetriever : EfCoreDbSchemaRetriever
{
    public CustomDbSchemaRetriever(IModel model) : base(model)
    {
    }

    protected override string GetColumnName(Type type, MemberInfo memberInfo)
    {
        // Change strategy of naming some column
        return 'c_' + base.GetColumnName(type, memberInfo);
    }
}
```

Adding this service to the container

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseNpgsql("User ID=test;Password=test;Host=localhost;Port=5432;Database=test;")
    .UsePostgreSqlTriggers(services => services.AddSingleton<IDbSchemaRetriever, CustomDbSchemaRetriever>)
    .Options;

var dbContext = new TestDbContext(options);
```

### Adding translation of some custom function into SQL code

To do this thing, a custom function converter should be added to a provider

Let's image that we have an extension like

```cs
public static class StringExtensions
{
    public static bool Like(this string str, string pattern)
    {
        throw new InvalidOperationException();
    }
} 
```

Now a custom converter should be written to translate this function into SQL

```cs
public abstract class StringExtensionsLikeConverter : MethodCallConverter
{
    public override bool IsApplicable(MethodCallExpression expression)
    {
        return expression.Method.ReflectedType == typeof(StringExtensions) && MethodName == nameof(StringExtensions.Like);
    }
    
    public override SqlBuilder BuildSql(BaseExpressionProvider provider, MethodCallExpression expression)
    {
        // Generate SQL for arguments, they can be SQL expressions
        var argumentSql = provider.GetMethodCallArgumentsSql(expression)[0];

        // Generate SQL for this context, it also can be a SQL expression
        var sqlBuilder = provider.GetExpressionSql(expression.Object);
        
        // Combine SQL for object and SQL for arguments
        // Output will be like "thisValueSql LIKE 'passedArgumentValueSql'"
        return new(sqlBuilder.AffectedColumns, $"{sqlBuilder} LIKE {argumentSql}");
    }
}
```

All custom converters should be added while set up a database

```cs
var options = new DbContextOptionsBuilder<TestDbContext>()
    .UseSqlite("Filename=D://test.db")
    .UseSqlLiteTriggers(services => services.AddMethodCallConverter(converter))
    .Options;

var dbContext = new TestDbContext(options);
```

Now this function can be used in a trigger and it will be translated into SQL

```cs
modelBuilder.Entity<Transaction>()
    .AfterDelete(trigger => trigger
        .Action(action => action
            .Condition(oldTransaction => oldTransaction.Description.Like('%payment%'))
            
```

### Trigger naming strategy customization

Trigger naming strategy can be changed replacing the function:
```cs
Laraue.Linq2Triggers.Core.Constants.GetTriggerName = (
    TriggerTime triggerTime,
    TriggerEvent triggerEvent,
    Type triggerEntityType) => $"{triggerTime}_{triggerEvent}_{triggerEntityType.Name}".ToLower();
``` 
Trigger name always starts with the annotation key as soon as no other way found to determine trigger annotations.
The key can also override:
```csharp
Laraue.Linq2Triggers.Core.Constants.AnnotationKey = "lc_trigger_"
```

A single trigger can be named explicitly, this name wins over the naming strategy:
```csharp
.AfterUpdate(trigger => trigger
    .SetTriggerName("PostChanged")
    .Action(...))
```
The name is the trigger identity, names should be unique per entity. Changing it makes the migration drop and recreate the trigger.

#### Names of `BeforeUpdateOf` / `AfterUpdateOf` triggers

Such triggers are named by `Constants.GetTriggerNameWithMembers`. By default it takes the name made
by `Constants.GetTriggerName` and adds the suffix `_OF_` and a hash of the members list,
like `..._OF_3A9F21C4`. It keeps the trigger from colliding with a plain update trigger of the same entity
and with `...Of` triggers of other members. The suffix has the same length (12 characters) for any members list,
so a long list doesn't make the name longer. The whole name still has to fit the identifier limit
of the database (63 bytes in PostgreSQL), for a long entity name use `SetTriggerName`.
The hash is stable, so the name doesn't change between runs.

To build the name another way, for example from the members themselves, replace the function,
its result is used as is:
```csharp
Laraue.Linq2Triggers.Core.Constants.GetTriggerNameWithMembers = (
    TriggerTime triggerTime,
    TriggerEvent triggerEvent,
    Type triggerEntityType,
    IReadOnlyList<string> members) => $"{triggerTime}_{triggerEvent}_{triggerEntityType.Name}_{string.Join("_", members)}";
```
`SetTriggerName` skips the suffix and the strategy, so its result is used as is for a single trigger.

### Generic triggers

Define the generic trigger class inherits `GenericTrigger<BaseTriggerClass>`
```cs
// Trigger for all classes inherits class Notification
private sealed class NotificationsTriggers : GenericTrigger<Notification>
{
    public override void ApplyTrigger<TImplEntity>(EntityTypeBuilder<TImplEntity> modelBuilder)
    {
        modelBuilder
            .AfterInsert(x => x
                .Action(y => y
                    .Insert<NotificationLog>(inserted => new NotificationLog
                    {
                        Text = inserted.New.Text,
                        NotificationType = typeof(TImplEntity).ToString(),
                        OriginalId = inserted.New.Id
                    })));
    }
}
```

Registering generic trigger
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.AddGenericTrigger(new NotificationsTriggers());
}
```

## Commercial Support & Custom Development

Laraue.EfCoreTriggers is and will always be **free and open-source** for everyone, including commercial use (under MIT License).

However, if your company needs:

- A **specific new feature** that doesn’t yet exist
- A **critical bug fix** on your timeline
- **Integration assistance** or consulting
- **Priority support** for your team

You can commission me to build it. The resulting code will be **contributed back to this library** and made available
to everyone – so you help the whole community while getting exactly what you need.

### How it works
1. You describe the feature or fix you need.
2. We agree on a scope and price (fixed or hourly).
3. I develop, test, and merge the change into the public repository.
4. You get a working solution immediately, and everyone else benefits forever.

### Contact for commercial work
📧 **sales@laraue.com** – mention "EfCoreTriggers".

### Why pay?
- Faster delivery than waiting for community contributions.
- Guaranteed attention to your specific use case.
- Direct support and consultation.
- You fund the long-term maintenance of a library you rely on.