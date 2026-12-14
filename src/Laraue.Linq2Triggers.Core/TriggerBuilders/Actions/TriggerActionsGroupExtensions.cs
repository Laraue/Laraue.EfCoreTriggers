using System;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

// The namespace of EntityTypeBuilderExtensions (BeforeInsert, ...): the users import it already,
// so the extension is visible right in the trigger configuration. It is in Core to use the internal AddAction.
namespace Laraue.EfCoreTriggers.Common.Extensions
{
    /// <summary>
    /// Actions that exist only for some kinds of triggers.
    /// </summary>
    public static class TriggerActionsGroupExtensions
    {
        /// <summary>
        /// Changes values of the row that is being inserted or updated.
        /// Available for insert and update triggers only (the delete refs have no NEW row),
        /// and the trigger should be BEFORE, otherwise the exception is thrown on adding the action.
        /// </summary>
        /// <param name="group"></param>
        /// <param name="setExpression">
        /// Expression with the new values, only the assigned members are changed,
        /// e.g (tableRefs) => new Entity { Version = tableRefs.Old.Version + 1 }
        /// </param>
        /// <returns></returns>
        public static TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> SetNew<TTriggerEntity, TTriggerEntityRefs>(
            this TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> group,
            Expression<Func<TTriggerEntityRefs, TTriggerEntity>> setExpression)
            where TTriggerEntity : class
            where TTriggerEntityRefs : INewTableRef<TTriggerEntity>
        {
            group.AddAction(new TriggerSetNewAction(setExpression));

            return group;
        }
    }
}
