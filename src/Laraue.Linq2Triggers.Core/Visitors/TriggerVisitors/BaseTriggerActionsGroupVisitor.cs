using System.Linq;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;

namespace Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors
{
    public abstract class BaseTriggerActionsGroupVisitor : ITriggerActionVisitor<TriggerActionsGroup>
    {
        private readonly ITriggerActionVisitorFactory _factory;

        protected BaseTriggerActionsGroupVisitor(ITriggerActionVisitorFactory factory)
        {
            _factory = factory;
        }
    
        public SqlBuilder Visit(TriggerActionsGroup triggerActionsGroup, VisitedMembers visitedMembers)
        {
            var actionsSql = triggerActionsGroup.ActionExpressions
                .Select(action => _factory.Visit(action, visitedMembers))
                .ToArray();
        
            var conditionsSql = triggerActionsGroup.ActionConditions
                .Select(actionCondition => _factory.Visit(actionCondition, visitedMembers))
                .ToArray();

            var elseActionsSql = triggerActionsGroup.ElseActionExpressions
                .Select(action => _factory.Visit(action, visitedMembers))
                .ToArray();

            return GetActionSql(actionsSql, conditionsSql, elseActionsSql);
        }

        /// <summary>
        /// Returns SQL of the group.
        /// </summary>
        /// <param name="actionsSql">Actions performed when all conditions are passed.</param>
        /// <param name="conditionsSql">Conditions of the group.</param>
        /// <param name="elseActionsSql">Actions performed when the conditions are not passed.</param>
        protected abstract SqlBuilder GetActionSql(
            SqlBuilder[] actionsSql,
            SqlBuilder[] conditionsSql,
            SqlBuilder[] elseActionsSql);
    }
}