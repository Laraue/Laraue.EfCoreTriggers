using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.Oracle;

/// <inheritdoc />
public sealed class OracleTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    public OracleTriggerAbortActionVisitor(ISqlGenerator sqlGenerator)
        : base(sqlGenerator)
    {
    }

    /// <inheritdoc />
    protected override string GetAbortSql(string message, string messageSql)
    {
        return $"RAISE_APPLICATION_ERROR(-20000, {messageSql});";
    }
}
