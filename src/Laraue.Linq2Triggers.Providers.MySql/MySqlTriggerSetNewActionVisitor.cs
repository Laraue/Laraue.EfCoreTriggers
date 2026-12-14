using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.SetExpressionVisitors;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.MySql;

/// <inheritdoc />
public sealed class MySqlTriggerSetNewActionVisitor : TriggerSetNewActionVisitor
{
    public MySqlTriggerSetNewActionVisitor(
        IMemberInfoVisitorFactory memberInfoVisitorFactory,
        ISqlGenerator sqlGenerator)
        : base(memberInfoVisitorFactory, sqlGenerator)
    {
    }

    /// <inheritdoc />
    protected override string GetAssignmentSql(string targetSql, string valueSql)
    {
        return $"SET {targetSql} = {valueSql};";
    }
}
