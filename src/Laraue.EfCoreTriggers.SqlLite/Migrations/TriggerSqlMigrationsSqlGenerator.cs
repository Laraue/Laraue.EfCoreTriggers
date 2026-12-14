using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Laraue.EfCoreTriggers.SqlLite.Migrations;

/// <summary>
/// Decorates an <see cref="IMigrationsSqlGenerator"/> so CREATE TRIGGER statements are generated after
/// the rest of the operations. The SQLite generator moves table rebuilds (create a new table, copy rows,
/// drop the old one) to the end of its output, and dropping a table drops its triggers, so a trigger
/// created before a rebuild of its table is lost.
/// </summary>
public class TriggerSqlMigrationsSqlGenerator : IMigrationsSqlGenerator
{
    private readonly IMigrationsSqlGenerator _inner;

    /// <summary>
    /// Initializes a new instance of <see cref="TriggerSqlMigrationsSqlGenerator"/>.
    /// </summary>
    /// <param name="inner">The generator to decorate.</param>
    public TriggerSqlMigrationsSqlGenerator(IMigrationsSqlGenerator inner)
    {
        _inner = inner;
    }

    /// <inheritdoc />
    public IReadOnlyList<MigrationCommand> Generate(
        IReadOnlyList<MigrationOperation> operations,
        IModel? model = null,
        MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
    {
        var createTriggerOperations = operations.Where(IsCreateTriggerSql).ToArray();

        if (createTriggerOperations.Length == 0)
        {
            return _inner.Generate(operations, model, options);
        }

        var otherOperations = operations.Except(createTriggerOperations).ToArray();

        return _inner.Generate(otherOperations, model, options)
            .Concat(_inner.Generate(createTriggerOperations, model, options))
            .ToArray();
    }

    private static bool IsCreateTriggerSql(MigrationOperation operation)
    {
        return operation is SqlOperation { Sql: not null } sqlOperation
               && sqlOperation.Sql.TrimStart().StartsWith("CREATE TRIGGER", StringComparison.OrdinalIgnoreCase);
    }
}
