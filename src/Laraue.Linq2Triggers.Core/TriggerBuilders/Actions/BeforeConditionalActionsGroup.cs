using System;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// The group of actions of a trigger fired before an insert or an update, guarded by a condition.
    /// Besides the common actions it can start the else-branch with <see cref="Else"/>.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public sealed class BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        : BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : INewTableRef<TTriggerEntity>
    {
        internal BeforeConditionalActionsGroup(TriggerActionsGroup source)
            : base(source)
        {
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> SetNew(
            Expression<Func<TTriggerEntityRefs, TTriggerEntity>> setExpression)
        {
            base.SetNew(setExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Condition(
            Expression<Func<TTriggerEntityRefs, bool>> conditionalExpression)
        {
            AddCondition(CreateCondition(conditionalExpression));

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Insert<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.Insert(insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Delete<TDeleteEntity>(
            Expression<Func<TTriggerEntityRefs, TDeleteEntity, bool>> deletePredicate)
        {
            base.Delete(deletePredicate);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Update<TUpdateEntity>(
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, bool>> updatePredicate,
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, TUpdateEntity>> updateExpression)
        {
            base.Update(updatePredicate, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Upsert<TUpsertEntity>(
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, bool>> upsertPredicate,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity>> insertExpression,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, TUpsertEntity>> updateExpression)
        {
            base.Upsert(upsertPredicate, insertExpression, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> InsertIfNotExists<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity, bool>> insertPredicate,
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.InsertIfNotExists(insertPredicate, insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> ExecuteRawSql(
            string sql,
            params Expression<Func<TTriggerEntityRefs, object>>[] getSqlVariable)
        {
            base.ExecuteRawSql(sql, getSqlVariable);

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Abort(
            string message)
        {
            base.Abort(message);

            return this;
        }

        /// <summary>
        /// Starts the else-branch of the current condition: the actions added next are performed
        /// when the condition is not passed.
        /// </summary>
        /// <returns>The group of the else-branch.</returns>
        /// <exception cref="InvalidOperationException">There are no actions guarded by the condition yet.</exception>
        public BeforeElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Else()
        {
            AddElse();

            return new BeforeElseActionsGroup<TTriggerEntity, TTriggerEntityRefs>(this);
        }
    }
}
