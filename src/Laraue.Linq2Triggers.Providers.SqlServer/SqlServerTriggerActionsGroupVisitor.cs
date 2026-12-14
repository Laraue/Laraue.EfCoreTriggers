using System.Linq;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.SqlServer;

public sealed class SqlServerTriggerActionsGroupVisitor : BaseTriggerActionsGroupVisitor
{
    public SqlServerTriggerActionsGroupVisitor(ITriggerActionVisitorFactory factory)
        : base(factory)
    {
    }

    protected override SqlBuilder GetActionSql(
        SqlBuilder[] actionsSql,
        SqlBuilder[] conditionsSql,
        SqlBuilder[] elseActionsSql)
    {
        var sql = new SqlBuilder();
        
        if (conditionsSql.Length > 0)
        {
            sql.Append($"IF (")
                .AppendJoin(" AND ", conditionsSql.Select(x => x.ToString()))
                .Append(")")
                .AppendNewLine();
        }
        
        // ELSE after a single statement is ambiguous with the semicolons, so both branches get blocks.
        if (conditionsSql.Length > 0 && elseActionsSql.Length > 0)
        {
            sql.Append("BEGIN")
                .WithIdent(x => x.AppendViaNewLine(actionsSql))
                .AppendNewLine("END")
                .AppendNewLine("ELSE")
                .AppendNewLine("BEGIN")
                .WithIdent(x => x.AppendViaNewLine(elseActionsSql))
                .AppendNewLine("END");

            return sql;
        }

        // IF guards only the next statement, several actions need a block.
        if (conditionsSql.Length > 0 && actionsSql.Length > 1)
        {
            sql.Append("BEGIN")
                .WithIdent(x => x.AppendViaNewLine(actionsSql))
                .AppendNewLine("END");

            return sql;
        }

        return sql.AppendViaNewLine(actionsSql);
    }
}