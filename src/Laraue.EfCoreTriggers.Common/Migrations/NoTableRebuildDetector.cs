using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Laraue.EfCoreTriggers.Common.Migrations;

/// <summary>
/// Default detector for providers which alter tables in place.
/// </summary>
public class NoTableRebuildDetector : ITableRebuildDetector
{
    /// <inheritdoc />
    public IReadOnlyList<RebuiltTable> GetRebuiltTables(IEnumerable<MigrationOperation> operations) => [];

    /// <inheritdoc />
    public string GetRecreateTriggerSql(string createTriggerSql) => createTriggerSql;
}
