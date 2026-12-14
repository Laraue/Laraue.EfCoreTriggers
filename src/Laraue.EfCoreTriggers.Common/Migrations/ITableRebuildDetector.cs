using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Laraue.EfCoreTriggers.Common.Migrations;

/// <summary>
/// Finds the tables a provider rebuilds while applying migration operations.
/// A rebuild drops the table, and with it all its triggers, so they have to be created again.
/// </summary>
public interface ITableRebuildDetector
{
    /// <summary>
    /// Get tables which the provider rebuilds when it applies <paramref name="operations"/>.
    /// </summary>
    /// <param name="operations"></param>
    /// <returns></returns>
    IReadOnlyList<RebuiltTable> GetRebuiltTables(IEnumerable<MigrationOperation> operations);

    /// <summary>
    /// Get SQL which creates the triggers of a rebuilt table again. A table which was listed by
    /// <see cref="GetRebuiltTables"/> but was not really rebuilt still has its triggers,
    /// so the SQL must not fail when they exist.
    /// </summary>
    /// <param name="createTriggerSql">SQL which creates the triggers.</param>
    /// <returns></returns>
    string GetRecreateTriggerSql(string createTriggerSql);
}
