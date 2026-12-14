using System;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// The group of actions of the trigger fired before an insert or an update.
    /// Besides the common actions it can change the NEW row.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public class BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        : TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : INewTableRef<TTriggerEntity>
    {
        /// <summary>
        /// Initializes a new empty group.
        /// </summary>
        public BeforeActionsGroup()
        {
        }

        internal BeforeActionsGroup(TriggerActionsGroup source)
            : base(source)
        {
        }

        /// <inheritdoc />
        protected override TriggerActionsGroup CreateEmpty()
        {
            return new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs>();
        }

        /// <summary>
        /// Changes values of the row that is being inserted or updated.
        /// </summary>
        /// <param name="setExpression">
        /// Expression with the new values, only the assigned members are changed,
        /// e.g (tableRefs) => new Entity { Version = tableRefs.Old.Version + 1 }
        /// </param>
        /// <returns></returns>
        public BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> SetNew(
            Expression<Func<TTriggerEntityRefs, TTriggerEntity>> setExpression)
        {
            AddAction(new TriggerSetNewAction(setExpression));

            return this;
        }

        /// <inheritdoc />
        public new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Condition(
            Expression<Func<TTriggerEntityRefs, bool>> conditionalExpression)
        {
            AddCondition(CreateCondition(conditionalExpression));

            return new BeforeConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs>(this);
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> Insert<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.Insert(insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> Delete<TDeleteEntity>(
            Expression<Func<TTriggerEntityRefs, TDeleteEntity, bool>> deletePredicate)
        {
            base.Delete(deletePredicate);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> Update<TUpdateEntity>(
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, bool>> updatePredicate,
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, TUpdateEntity>> updateExpression)
        {
            base.Update(updatePredicate, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> Upsert<TUpsertEntity>(
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, bool>> upsertPredicate,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity>> insertExpression,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, TUpsertEntity>> updateExpression)
        {
            base.Upsert(upsertPredicate, insertExpression, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> InsertIfNotExists<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity, bool>> insertPredicate,
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.InsertIfNotExists(insertPredicate, insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> ExecuteRawSql(
            string sql,
            params Expression<Func<TTriggerEntityRefs, object>>[] getSqlVariable)
        {
            base.ExecuteRawSql(sql, getSqlVariable);

            return this;
        }

        /// <inheritdoc />
        public new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs> Abort(string message)
        {
            base.Abort(message);

            return this;
        }
    }
}
