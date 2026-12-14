using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.Oracle;

/// <inheritdoc />
public sealed class OracleTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    /// <inheritdoc />
    protected override string GetAbortSql(string message)
    {
        return $"RAISE_APPLICATION_ERROR(-20000, {QuoteLiteral(message)});";
    }
}
