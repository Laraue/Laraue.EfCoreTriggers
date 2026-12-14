using System;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// The else-branch of a condition: the actions are performed when the condition is not passed.
    /// A condition added in the branch starts a new block.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public sealed class ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        : TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : ITableRef<TTriggerEntity>
    {
        internal ElseActionsGroup(TriggerActionsGroup source)
            : base(source)
        {
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Insert<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.Insert(insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Delete<TDeleteEntity>(
            Expression<Func<TTriggerEntityRefs, TDeleteEntity, bool>> deletePredicate)
        {
            base.Delete(deletePredicate);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Update<TUpdateEntity>(
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, bool>> updatePredicate,
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, TUpdateEntity>> updateExpression)
        {
            base.Update(updatePredicate, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Upsert<TUpsertEntity>(
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, bool>> upsertPredicate,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity>> insertExpression,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, TUpsertEntity>> updateExpression)
        {
            base.Upsert(upsertPredicate, insertExpression, updateExpression);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> InsertIfNotExists<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity, bool>> insertPredicate,
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            base.InsertIfNotExists(insertPredicate, insertExpression);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> ExecuteRawSql(
            string sql,
            params Expression<Func<TTriggerEntityRefs, object>>[] getSqlVariable)
        {
            base.ExecuteRawSql(sql, getSqlVariable);

            return this;
        }

        /// <inheritdoc />
        public new ElseActionsGroup<TTriggerEntity, TTriggerEntityRefs> Abort(
            string message)
        {
            base.Abort(message);

            return this;
        }
    }
}
