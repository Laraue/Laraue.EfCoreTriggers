using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;

namespace Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors
{
    /// <summary>
    /// Generates SQL that aborts the statement with an error. The statement itself differs per provider.
    /// </summary>
    public abstract class TriggerAbortActionVisitor : ITriggerActionVisitor<TriggerAbortAction>
    {
        private readonly ISqlGenerator _sqlGenerator;

        /// <summary>
        /// Initializes a new instance of <see cref="TriggerAbortActionVisitor"/>.
        /// </summary>
        protected TriggerAbortActionVisitor(ISqlGenerator sqlGenerator)
        {
            _sqlGenerator = sqlGenerator;
        }

        /// <inheritdoc />
        public SqlBuilder Visit(TriggerAbortAction triggerAction, VisitedMembers visitedMembers)
        {
            var message = triggerAction.Message;

            return new SqlBuilder().Append(GetAbortSql(message, _sqlGenerator.GetSql(message)));
        }

        /// <summary>
        /// Returns the statement that raises an error with the passed message.
        /// </summary>
        /// <param name="message">The message as it was passed.</param>
        /// <param name="messageSql">The message as an escaped string literal.</param>
        protected abstract string GetAbortSql(string message, string messageSql);
    }
}
