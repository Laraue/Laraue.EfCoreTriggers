using System.Linq;
using Laraue.Linq2Triggers.Core;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.MySql;

/// <inheritdoc />
public class MySqlTriggerVisitor : BaseTriggerVisitor
{
    private readonly ITriggerActionVisitorFactory _factory;
    private readonly ISqlGenerator _sqlGenerator;

    /// <inheritdoc />
    public MySqlTriggerVisitor(ITriggerActionVisitorFactory factory, ISqlGenerator sqlGenerator)
    {
        _factory = factory;
        _sqlGenerator = sqlGenerator;
    }

    /// <inheritdoc />
    public override string GenerateCreateTriggerSql(ITrigger trigger)
    {
        var triggerTimeName = GetTriggerTimeName(trigger.TriggerTime);
        
        var actionsSql = trigger.Actions
            .Select(action => _factory.Visit(action, new VisitedMembers()))
            .ToArray();
        
        var sql = SqlBuilder.FromString($"CREATE TRIGGER {trigger.Name}")
            .AppendNewLine($"{triggerTimeName} {trigger.TriggerEvent.ToString().ToUpper()} ON {_sqlGenerator.GetTableSql(trigger.TriggerEntityType)}")
            .AppendNewLine("FOR EACH ROW")
            .AppendNewLine("BEGIN")
            .WithIdent(triggerSql =>
            {
                if (trigger is not IUpdateOfTrigger updateOfTrigger)
                {
                    triggerSql.AppendViaNewLine(actionsSql);
                    return;
                }

                // MySQL has no UPDATE OF clause, so the trigger fires on every update
                // and the body is executed only when any of the columns has changed.
                var changedSql = updateOfTrigger.UpdateOfMemberNames.Select(name =>
                {
                    var newColumn = _sqlGenerator.GetColumnSql(trigger.TriggerEntityType, name, ArgumentType.New);
                    var oldColumn = _sqlGenerator.GetColumnSql(trigger.TriggerEntityType, name, ArgumentType.Old);

                    return $"NOT ({newColumn} <=> {oldColumn})";
                });

                triggerSql.Append($"IF {string.Join(" OR ", changedSql)} THEN")
                    .WithIdent(body => body.AppendViaNewLine(actionsSql))
                    .AppendNewLine("END IF;");
            })
            .AppendNewLine("END");
        
        return sql;
    }

    public override string GenerateDeleteTriggerSql(string triggerName, ITriggerEntityType entityType)
    {
        return SqlBuilder.FromString($"DROP TRIGGER {triggerName};");
    }
}