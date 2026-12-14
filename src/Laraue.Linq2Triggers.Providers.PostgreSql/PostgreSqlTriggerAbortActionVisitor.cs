using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.PostgreSql;

/// <inheritdoc />
public sealed class PostgreSqlTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    public PostgreSqlTriggerAbortActionVisitor(ISqlGenerator sqlGenerator)
        : base(sqlGenerator)
    {
    }

    /// <inheritdoc />
    protected override string GetAbortSql(string message, string messageSql)
    {
        return $"RAISE EXCEPTION '%', {messageSql};";
    }
}
