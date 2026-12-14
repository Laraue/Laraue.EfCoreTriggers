using System;
using System.Linq;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.SetExpressionVisitors;

namespace Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors
{
    /// <summary>
    /// Generates SQL that assigns values to the columns of the NEW row. The assignment syntax differs per provider.
    /// </summary>
    public abstract class TriggerSetNewActionVisitor : ITriggerActionVisitor<TriggerSetNewAction>
    {
        private readonly IMemberInfoVisitorFactory _memberInfoVisitorFactory;
        private readonly ISqlGenerator _sqlGenerator;

        /// <summary>
        /// Initializes a new instance of <see cref="TriggerSetNewActionVisitor"/>.
        /// </summary>
        protected TriggerSetNewActionVisitor(
            IMemberInfoVisitorFactory memberInfoVisitorFactory,
            ISqlGenerator sqlGenerator)
        {
            _memberInfoVisitorFactory = memberInfoVisitorFactory;
            _sqlGenerator = sqlGenerator;
        }

        /// <inheritdoc />
        public SqlBuilder Visit(TriggerSetNewAction triggerAction, VisitedMembers visitedMembers)
        {
            if (triggerAction.SetExpression.Body is not MemberInitExpression)
            {
                throw new ArgumentException(
                    "Expression should be an object initializer, e.g. refs => new Entity { Value = 1 }.");
            }

            var entityType = triggerAction.SetExpression.Body.Type;

            var assignmentsSql = _memberInfoVisitorFactory
                .Visit(triggerAction.SetExpression, visitedMembers)
                .Select(assignment => new SqlBuilder().Append(GetAssignmentSql(
                    _sqlGenerator.GetColumnSql(entityType, assignment.Key.Name, ArgumentType.New),
                    assignment.Value.ToString())))
                .ToArray();

            return new SqlBuilder().AppendViaNewLine(assignmentsSql);
        }

        /// <summary>
        /// Returns the statement that assigns the value to the column of the NEW row.
        /// </summary>
        /// <param name="targetSql">The column, e.g. NEW."Version"</param>
        /// <param name="valueSql">The new value.</param>
        protected abstract string GetAssignmentSql(string targetSql, string valueSql);
    }
}
