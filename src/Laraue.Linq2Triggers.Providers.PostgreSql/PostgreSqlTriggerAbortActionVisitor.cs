using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.PostgreSql;

/// <inheritdoc />
public sealed class PostgreSqlTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    /// <inheritdoc />
    protected override string GetAbortSql(string message)
    {
        return $"RAISE EXCEPTION '%', {QuoteLiteral(message)};";
    }
}
