using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// The group of actions. Transforms to SQL where all actions will be performed
    /// when all conditions will be passed.
    /// </summary>
    public abstract class TriggerActionsGroup : ITriggerAction
    {
        /// <summary>
        /// The list of all conditions in the actions group.
        /// </summary>
        public IEnumerable<ITriggerAction> ActionConditions => _blocks.SelectMany(x => x.Conditions);
    
        /// <summary>
        /// The list of all actions in the actions group.
        /// </summary>
        public IEnumerable<ITriggerAction> ActionExpressions => _blocks.SelectMany(x => x.Actions);

        /// <summary>
        /// The list of actions performed when the conditions of their block are not passed.
        /// </summary>
        public IEnumerable<ITriggerAction> ElseActionExpressions => _blocks.SelectMany(x => x.ElseActions);

        /// <summary>
        /// A condition guards the actions added after it, until the next condition that follows an action.
        /// </summary>
        private readonly List<Block> _blocks;

        private sealed class Block
        {
            public List<TriggerCondition> Conditions { get; } = new();

            public List<ITriggerAction> Actions { get; } = new();

            public List<ITriggerAction> ElseActions { get; } = new();

            public bool IsElse { get; set; }
        }

        /// <summary>
        /// Initializes a new empty group.
        /// </summary>
        protected TriggerActionsGroup()
        {
            _blocks = new List<Block> { new() };
        }

        /// <summary>
        /// Initializes a group that works with the same conditions and actions as the passed one.
        /// It is a new view of the same group, e.g. the type returned after a condition.
        /// </summary>
        /// <param name="source">The group to share the content with.</param>
        protected TriggerActionsGroup(TriggerActionsGroup source)
        {
            _blocks = source._blocks;
        }
    
        /// <summary>
        /// Adds new action to the actions groups.
        /// </summary>
        /// <param name="triggerAction"></param>
        protected void AddAction(ITriggerAction triggerAction)
        {
            var block = _blocks[^1];

            (block.IsElse ? block.ElseActions : block.Actions).Add(triggerAction);
        }

        /// <summary>
        /// Makes the actions added next to be performed when the conditions of the current block are not passed.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The block has no condition or no actions before the else-branch.
        /// </exception>
        protected void AddElse()
        {
            var block = _blocks[^1];

            if (block.Conditions.Count == 0 || block.Actions.Count == 0)
            {
                throw new InvalidOperationException(
                    "Else should follow a condition and at least one action guarded by it.");
            }

            block.IsElse = true;
        }
    
        /// <summary>
        /// Adds new condition to the actions groups. A condition added after an action
        /// starts a new block and guards only the actions added after it.
        /// </summary>
        /// <param name="triggerAction"></param>
        protected void AddCondition(TriggerCondition triggerAction)
        {
            if (_blocks[^1].Actions.Count > 0)
            {
                _blocks.Add(new Block());
            }

            _blocks[^1].Conditions.Add(triggerAction);
        }

        /// <summary>
        /// Creates an empty group of the same kind.
        /// </summary>
        protected abstract TriggerActionsGroup CreateEmpty();

        /// <summary>
        /// Splits the group into groups where each one has own conditions and actions.
        /// </summary>
        internal IReadOnlyList<TriggerActionsGroup> SplitByConditions()
        {
            if (_blocks.Count == 1)
            {
                return new[] { this };
            }

            return _blocks.Select(block =>
            {
                var group = CreateEmpty();

                foreach (var condition in block.Conditions)
                {
                    group.AddCondition(condition);
                }

                foreach (var action in block.Actions)
                {
                    group.AddAction(action);
                }

                if (block.ElseActions.Count > 0)
                {
                    group.AddElse();

                    foreach (var action in block.ElseActions)
                    {
                        group.AddAction(action);
                    }
                }

                return group;
            }).ToArray();
        }
    }

    /// <inheritdoc />
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public class TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> : TriggerActionsGroup
        where TTriggerEntity : class
        where TTriggerEntityRefs : ITableRef<TTriggerEntity>
    {
        /// <summary>
        /// Initializes a new empty group.
        /// </summary>
        public TriggerActionsGroup()
        {
        }

        /// <summary>
        /// Initializes a group that works with the same conditions and actions as the passed one.
        /// </summary>
        /// <param name="source">The group to share the content with.</param>
        protected TriggerActionsGroup(TriggerActionsGroup source)
            : base(source)
        {
        }

        /// <inheritdoc />
        protected override TriggerActionsGroup CreateEmpty()
        {
            return new TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs>();
        }

        /// <summary>
        /// Checks the condition and wraps it to the action.
        /// </summary>
        /// <exception cref="InvalidOperationException">Expression is not supported</exception>
        protected static TriggerCondition CreateCondition(
            Expression<Func<TTriggerEntityRefs, bool>> conditionalExpression)
        {
            // Throw on expressions like "_ => true"
            if (conditionalExpression.Body is ConstantExpression)
            {
                throw new InvalidOperationException("Condition with constant expression makes no sense");
            }

            return new TriggerCondition(conditionalExpression);
        }

        /// <summary>
        /// Adds the new condition to the action.
        /// The action will be fired only if all conditions passed. A condition called after an action
        /// guards only the actions called after it, e.g. <c>Condition(a).Insert(x).Condition(b).Insert(y)</c>
        /// inserts x when a is true and y when b is true.
        /// </summary>
        /// <param name="conditionalExpression">
        /// Predicate, e.g (tableRefs) => tableRefs.Old.Value == 0
        /// </param>
        /// <returns>
        /// The group where <c>Else</c> is available after the actions guarded by the condition.
        /// </returns>
        /// <exception cref="InvalidOperationException">Expression is not supported</exception>
        public ConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs> Condition(
            Expression<Func<TTriggerEntityRefs, bool>> conditionalExpression)
        {
            AddCondition(CreateCondition(conditionalExpression));
        
            return new ConditionalActionsGroup<TTriggerEntity, TTriggerEntityRefs>(this);
        }

        /// <summary>
        /// Performs inserting of the new entity in the target table.
        /// </summary>
        /// <param name="insertExpression">
        /// Expression to make the insert
        /// e.g (tableRefs) => new InsertableEntity { Value = tableRefs.Old.Value })
        /// </param>
        /// <typeparam name="TInsertEntity"></typeparam>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> Insert<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            AddAction(new TriggerInsertAction(insertExpression));

            return this;
        }
    
        /// <summary>
        /// Performs deleting of the entities from the target table satisfied to the passed predicate. 
        /// </summary>
        /// <param name="deletePredicate">
        /// Predicate to select entities should be deleted,
        /// e.g (tableRefs, entities) => tableRefs.Old.Value == entities.Value
        /// </param>
        /// <typeparam name="TDeleteEntity"></typeparam>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> Delete<TDeleteEntity>(
            Expression<Func<TTriggerEntityRefs, TDeleteEntity, bool>> deletePredicate)
        {
            AddAction(new TriggerDeleteAction(deletePredicate));

            return this;
        }
    
        /// <summary>
        /// Performs update of the entities of the target table satisfied to the passed predicate.
        /// </summary>
        /// <param name="updatePredicate">
        /// Predicate to select entities should be updated,
        /// e.g (tableRefs, entities) => tableRefs.Old.Value == entities.Value
        /// </param>
        /// <param name="updateExpression">
        /// Expression to make the update
        /// e.g (tableRefs, entities) => new UpdatableEntity { Value = tableRefs.Old.Value + 1 })
        /// </param>
        /// <typeparam name="TUpdateEntity"></typeparam>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> Update<TUpdateEntity>(
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, bool>> updatePredicate,
            Expression<Func<TTriggerEntityRefs, TUpdateEntity, TUpdateEntity>> updateExpression)
        {
            AddAction(new TriggerUpdateAction(updatePredicate, updateExpression));

            return this;
        }
    
        /// <summary>
        /// Performs upsert of the entities on the target table.
        /// </summary>
        /// <param name="upsertPredicate">
        /// Predicate to find entities should be updated,
        /// e.g (tableRefs, entities) => tableRefs.Old.Value == entities.Value
        /// </param>
        /// <param name="insertExpression">
        /// Expression to make the insert when no one entity for update was found
        /// e.g (tableRefs) => new UpsertableEntity { Value = tableRefs.Old.Value })
        /// </param>
        /// <param name="updateExpression">
        /// Expression to make the update when one or more entity for update was found
        /// e.g (tableRefs, entities) => new UpsertableEntity { Value = tableRefs.Old.Value + 1 })
        /// </param>
        /// <typeparam name="TUpsertEntity"></typeparam>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> Upsert<TUpsertEntity>(
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, bool>> upsertPredicate,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity>> insertExpression,
            Expression<Func<TTriggerEntityRefs, TUpsertEntity, TUpsertEntity>> updateExpression)
        {
            AddAction(
                new TriggerUpsertAction(
                    upsertPredicate,
                    insertExpression,
                    updateExpression));

            return this;
        }
    
        /// <summary>
        /// Performs insert of the entity to the target table if no entity exists
        /// with the passed predicate.
        /// </summary>
        /// <param name="insertPredicate">
        /// Predicate to find does the entity already exists,
        /// e.g (tableRefs, entities) => tableRefs.Old.Value == entities.Value
        /// </param>
        /// <param name="insertExpression">
        /// Expression to make the insert when an entity is not exists in DB yet.
        /// e.g (tableRefs) => new InsertableEntity { Value = tableRefs.Old.Value })
        /// </param>
        /// <typeparam name="TInsertEntity"></typeparam>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> InsertIfNotExists<TInsertEntity>(
            Expression<Func<TTriggerEntityRefs, TInsertEntity, bool>> insertPredicate,
            Expression<Func<TTriggerEntityRefs, TInsertEntity>> insertExpression)
        {
            AddAction(
                new TriggerUpsertAction(
                    insertPredicate,
                    insertExpression,
                    null));

            return this;
        }
    
        /// <summary>
        /// Aborts the statement that fired the trigger with the passed error message.
        /// </summary>
        /// <param name="message">Error message returned to the client.</param>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> Abort(string message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            AddAction(new TriggerAbortAction(message));

            return this;
        }

        /// <summary>
        /// Executes the raw sql query.
        /// </summary>
        /// <param name="sql">
        /// Sql query, can contain parameters, e.g. etc.
        /// INSERT INTO users_log VALUES ({0}, {1}).
        /// </param>
        /// <param name="getSqlVariable">
        /// Describes parameters should be inserted to the passed sql query,
        /// e.g (tableRefs) => tableRefs.New.Id,
        /// (tableRefs) => tableRefs.New.Login.
        /// </param>
        /// <returns></returns>
        public TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs> ExecuteRawSql(
            string sql,
            params Expression<Func<TTriggerEntityRefs, object>>[] getSqlVariable)
        {
            AddAction(new TriggerRawAction(sql, getSqlVariable.Cast<LambdaExpression>().ToArray()));

            return this;
        }
    }
}