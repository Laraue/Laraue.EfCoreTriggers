using System.Linq;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.Sqlite;

public sealed class SqliteTriggerActionsGroupVisitor : BaseTriggerActionsGroupVisitor
{
    private readonly ITriggerActionVisitorFactory _factory;

    public SqliteTriggerActionsGroupVisitor(ITriggerActionVisitorFactory factory)
        : base(factory)
    {
        _factory = factory;
    }
    
    /// <inheritdoc />
    /// <remarks>
    /// The else-branch is not rendered here, SQLite has no ELSE in the trigger,
    /// <see cref="VisitElseBranch"/> renders it as the body of the separate trigger.
    /// </remarks>
    protected override SqlBuilder GetActionSql(
        SqlBuilder[] actionsSql,
        SqlBuilder[] conditionsSql,
        SqlBuilder[] elseActionsSql)
    {
        return GetTriggerBodySql(actionsSql, conditionsSql, negateConditions: false);
    }

    /// <summary>
    /// Returns the body of the trigger that performs the else-branch of the group.
    /// A NULL condition takes the else-branch, as in IF/ELSE of the other providers.
    /// </summary>
    public SqlBuilder VisitElseBranch(TriggerActionsGroup group, VisitedMembers visitedMembers)
    {
        var conditionsSql = group.ActionConditions
            .Select(condition => _factory.Visit(condition, visitedMembers))
            .ToArray();

        var elseActionsSql = group.ElseActionExpressions
            .Select(action => _factory.Visit(action, visitedMembers))
            .ToArray();

        return GetTriggerBodySql(elseActionsSql, conditionsSql, negateConditions: true);
    }

    private static SqlBuilder GetTriggerBodySql(
        SqlBuilder[] actionsSql,
        SqlBuilder[] conditionsSql,
        bool negateConditions)
    {
        var sql = new SqlBuilder()
            .AppendNewLine("FOR EACH ROW");
        
        if (conditionsSql.Length > 0)
        {
            var conditionSql = string.Join(" AND ", conditionsSql.Select(y => y.ToString()));

            sql
                .AppendNewLine("WHEN ")
                .WithIdent(x => x
                    .AppendNewLine()
                    .Append(negateConditions ? $"NOT COALESCE({conditionSql}, 0)" : conditionSql));
        }

        sql.AppendNewLine("BEGIN")
            .WithIdent(x => x.AppendViaNewLine(actionsSql));

        return sql;
    }
}