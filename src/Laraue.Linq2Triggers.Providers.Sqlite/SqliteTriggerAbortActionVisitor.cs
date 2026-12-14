using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.Sqlite;

/// <inheritdoc />
public sealed class SqliteTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    /// <inheritdoc />
    protected override string GetAbortSql(string message)
    {
        return $"SELECT RAISE(ABORT, {QuoteLiteral(message)});";
    }
}
