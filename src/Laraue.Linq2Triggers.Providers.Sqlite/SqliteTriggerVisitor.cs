using System.Linq;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using System.Collections.Generic;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.Sqlite;

public class SqliteTriggerVisitor : BaseTriggerVisitor
{
    private readonly ITriggerActionVisitorFactory _factory;
    private readonly ISqlGenerator _sqlGenerator;
    private readonly SqliteTriggerActionsGroupVisitor _groupVisitor;

    public SqliteTriggerVisitor(
        ITriggerActionVisitorFactory factory,
        ISqlGenerator sqlGenerator,
        SqliteTriggerActionsGroupVisitor groupVisitor)
    {
        _factory = factory;
        _sqlGenerator = sqlGenerator;
        _groupVisitor = groupVisitor;
    }

    public override string GenerateCreateTriggerSql(ITrigger trigger)
    {
        var sql = new SqlBuilder();
        
        var actionsSql = GetTriggerBodies(trigger).ToArray();
        
        var actionsCount = actionsSql.Length;
        var triggerTimeName = GetTriggerTimeName(trigger.TriggerTime);
        
        // Reverse trigger actions to fire it in the order set while trigger configuring
        for (var i = actionsCount; i > 0; i--)
        {
            var postfix = actionsCount > 1 ? $"_{actionsCount - i}" : string.Empty;
            var action = actionsSql[i - 1];

            var tableName = _sqlGenerator.GetTableSql(trigger.TriggerEntityType);
            
            sql.Append($"CREATE TRIGGER {trigger.Name}{postfix}")
                .AppendNewLine($"{triggerTimeName} {GetTriggerEventSql(trigger, _sqlGenerator)} ON {tableName}")
                .Append(action)
                .AppendNewLine("END;");
        }
        
        return sql;
    }

    /// <summary>
    /// SQLite has no ELSE, so the else-branch of a group is a separate trigger.
    /// </summary>
    private IEnumerable<SqlBuilder> GetTriggerBodies(ITrigger trigger)
    {
        foreach (var action in trigger.Actions)
        {
            yield return _factory.Visit(action, new VisitedMembers());

            if (action is TriggerActionsGroup group && group.ElseActionExpressions.Any())
            {
                yield return _groupVisitor.VisitElseBranch(group, new VisitedMembers());
            }
        }
    }

    public override string GenerateDeleteTriggerSql(string triggerName, ITriggerEntityType entityType)
    {
        return SqlBuilder.FromString("PRAGMA writable_schema = 1; ")
            .AppendNewLine($"DELETE FROM sqlite_master WHERE type = 'trigger' AND name like '{triggerName}%';")
            .AppendNewLine("PRAGMA writable_schema = 0;");
    }
}