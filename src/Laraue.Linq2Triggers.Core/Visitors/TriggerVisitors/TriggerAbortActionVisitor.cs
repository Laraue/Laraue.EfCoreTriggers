using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;

namespace Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors
{
    /// <summary>
    /// Generates SQL that aborts the statement with an error. The statement itself differs per provider.
    /// </summary>
    public abstract class TriggerAbortActionVisitor : ITriggerActionVisitor<TriggerAbortAction>
    {
        /// <inheritdoc />
        public SqlBuilder Visit(TriggerAbortAction triggerAction, VisitedMembers visitedMembers)
        {
            return new SqlBuilder().Append(GetAbortSql(triggerAction.Message));
        }

        /// <summary>
        /// Returns the statement that raises an error with the passed message.
        /// </summary>
        protected abstract string GetAbortSql(string message);

        /// <summary>
        /// Wraps the value in single quotes, doubling the quotes inside it.
        /// </summary>
        protected static string QuoteLiteral(string value)
        {
            return $"'{value.Replace("'", "''")}'";
        }
    }
}
