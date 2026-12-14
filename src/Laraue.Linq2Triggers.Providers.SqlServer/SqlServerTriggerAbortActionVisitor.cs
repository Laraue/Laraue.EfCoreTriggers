using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.SqlServer;

/// <inheritdoc />
public sealed class SqlServerTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    public SqlServerTriggerAbortActionVisitor(ISqlGenerator sqlGenerator)
        : base(sqlGenerator)
    {
    }

    /// <inheritdoc />
    protected override string GetAbortSql(string message, string messageSql)
    {
        return $"THROW 50000, N{messageSql}, 1;";
    }
}
