using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.SqlServer;

/// <inheritdoc />
public sealed class SqlServerTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    /// <inheritdoc />
    protected override string GetAbortSql(string message)
    {
        return $"THROW 50000, N{QuoteLiteral(message)}, 1;";
    }
}
