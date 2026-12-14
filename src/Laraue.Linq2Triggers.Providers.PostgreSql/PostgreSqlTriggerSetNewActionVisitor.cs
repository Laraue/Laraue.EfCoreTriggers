using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.SetExpressionVisitors;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.PostgreSql;

/// <inheritdoc />
public sealed class PostgreSqlTriggerSetNewActionVisitor : TriggerSetNewActionVisitor
{
    public PostgreSqlTriggerSetNewActionVisitor(
        IMemberInfoVisitorFactory memberInfoVisitorFactory,
        ISqlGenerator sqlGenerator)
        : base(memberInfoVisitorFactory, sqlGenerator)
    {
    }

    /// <inheritdoc />
    protected override string GetAssignmentSql(string targetSql, string valueSql)
    {
        return $"{targetSql} := {valueSql};";
    }
}
