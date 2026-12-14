#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Laraue.EfCoreTriggers.Common.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Laraue.EfCoreTriggers.SqlLite.Migrations;

/// <summary>
/// SQLite can't alter many table parts in place, so EF Core copies the rows to a new table, drops the old
/// one and renames the new one. Dropping a table drops its triggers.
/// The list is deliberately wide: a table listed without a real rebuild only gets its triggers created again.
/// </summary>
public class SqliteTableRebuildDetector : ITableRebuildDetector
{
    /// <inheritdoc />
    public IReadOnlyList<RebuiltTable> GetRebuiltTables(IEnumerable<MigrationOperation> operations)
    {
        return operations
            .Select(GetRebuiltTable)
            .OfType<RebuiltTable>()
            .Distinct()
            .ToArray();
    }

    /// <inheritdoc />
    public string GetRecreateTriggerSql(string createTriggerSql)
    {
        return CreateTriggerRegex.Replace(createTriggerSql, "CREATE TRIGGER IF NOT EXISTS ");
    }

    private static readonly Regex CreateTriggerRegex = new("^CREATE TRIGGER ", RegexOptions.Multiline);

    private static RebuiltTable? GetRebuiltTable(MigrationOperation operation)
    {
        return operation switch
        {
            AlterColumnOperation x => new RebuiltTable(x.Table, x.Schema),
            DropColumnOperation x => new RebuiltTable(x.Table, x.Schema),
            RenameColumnOperation x => new RebuiltTable(x.Table, x.Schema),
            AddColumnOperation { IsStored: true, ComputedColumnSql: not null } x => new RebuiltTable(x.Table, x.Schema),
            AddForeignKeyOperation x => new RebuiltTable(x.Table, x.Schema),
            DropForeignKeyOperation x => new RebuiltTable(x.Table, x.Schema),
            AddPrimaryKeyOperation x => new RebuiltTable(x.Table, x.Schema),
            DropPrimaryKeyOperation x => new RebuiltTable(x.Table, x.Schema),
            AddUniqueConstraintOperation x => new RebuiltTable(x.Table, x.Schema),
            DropUniqueConstraintOperation x => new RebuiltTable(x.Table, x.Schema),
            AddCheckConstraintOperation x => new RebuiltTable(x.Table, x.Schema),
            DropCheckConstraintOperation x => new RebuiltTable(x.Table, x.Schema),
            AlterTableOperation x => new RebuiltTable(x.Name, x.Schema),
            _ => null,
        };
    }
}
