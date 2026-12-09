using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders
{
    /// <inheritdoc />
    public sealed class Trigger<TTriggerEntity, TTriggerEntityRefs> : ITrigger
        where TTriggerEntity : class
        where TTriggerEntityRefs : ITableRef<TTriggerEntity>
    {
        /// <inheritdoc />
        public TriggerEvent TriggerEvent { get; }

        /// <inheritdoc />
        public TriggerTime TriggerTime { get; }

        /// <inheritdoc />
        public IReadOnlyList<string> UpdateOfMemberNames { get; private set; } = Array.Empty<string>();

        /// <inheritdoc />
        public Type TriggerEntityType => typeof(TTriggerEntity);

        /// <inheritdoc />
        public IList<TriggerActionsGroup> Actions { get; } = new List<TriggerActionsGroup>();

        /// <inheritdoc />
        public string Name { get; private set; }

        private bool _isNameSetExplicitly;

        /// <summary>
        /// Initializes a new instance of <see cref="Trigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        /// <param name="triggerTime"></param>
        public Trigger(TriggerEvent triggerEvent, TriggerTime triggerTime)
        {
            TriggerTime = triggerTime;
            TriggerEvent = triggerEvent;
            Name = GetDefaultName();
        }

        /// <summary>
        /// Restricts the update trigger to changes of the passed members,
        /// like <c>x => x.Title</c> or <c>x => new { x.Title, x.Body }</c>.
        /// Unless the name was set explicitly, it is generated again taking the members into account.
        /// </summary>
        /// <exception cref="InvalidOperationException">The trigger is not an update trigger.</exception>
        /// <exception cref="ArgumentException">The expression does not select entity members.</exception>
        public Trigger<TTriggerEntity, TTriggerEntityRefs> UpdateOf(Expression<Func<TTriggerEntity, object?>> members)
        {
            if (TriggerEvent != TriggerEvent.Update)
            {
                throw new InvalidOperationException("Members can be specified only for update triggers.");
            }

            UpdateOfMemberNames = GetMemberNames(members);

            if (!_isNameSetExplicitly)
            {
                Name = GetDefaultName();
            }

            return this;
        }

        /// <summary>
        /// Sets the trigger name. The full name will consist of concatenation of 
        /// <see cref="Constants.AnnotationKey"/> and this string.
        /// </summary>
        public Trigger<TTriggerEntity, TTriggerEntityRefs> SetTriggerName(string name)
        {
            Name = GetFullTriggerName(name);
            _isNameSetExplicitly = true;

            return this;
        }

        /// <summary>
        /// Creates a new triggers action group. Each action group represents the separated trigger.
        /// </summary>
        /// <param name="triggerAction"></param>
        /// <returns></returns>
        public Trigger<TTriggerEntity, TTriggerEntityRefs> Action(
            Action<TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs>> triggerAction)
        {
            var action = new TriggerActionsGroup<TTriggerEntity, TTriggerEntityRefs>();

            triggerAction(action);
        
            Actions.Add(action);

            return this;
        }

        /// <summary>
        /// The members list is represented by its hash: the name length does not depend on the list size
        /// (databases limit identifiers and silently truncate longer names) and different lists
        /// can not get the same name.
        /// </summary>
        private static string AppendMembersToName(string triggerName, IReadOnlyList<string> memberNames)
        {
            // FNV-1a, string.GetHashCode is randomized between runs and would break migrations.
            var hash = 2166136261u;
            foreach (var c in string.Join("_", memberNames).ToUpper())
            {
                hash = (hash ^ c) * 16777619u;
            }

            return $"{triggerName}_OF_{hash:X8}";
        }

        private string GetDefaultName()
        {
            string triggerName;

            if (UpdateOfMemberNames.Count == 0)
            {
                triggerName = Constants.GetTriggerName(TriggerTime, TriggerEvent, typeof(TTriggerEntity));
            }
            else if (Constants.GetTriggerNameWithMembers is { } getName)
            {
                triggerName = getName(TriggerTime, TriggerEvent, typeof(TTriggerEntity), UpdateOfMemberNames);
            }
            else
            {
                triggerName = AppendMembersToName(
                    Constants.GetTriggerName(TriggerTime, TriggerEvent, typeof(TTriggerEntity)),
                    UpdateOfMemberNames);
            }

            return GetFullTriggerName(triggerName);
        }

        private static IReadOnlyList<string> GetMemberNames(Expression<Func<TTriggerEntity, object?>> members)
        {
            var body = members.Body;

            // Boxing of value type members.
            while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
            {
                body = unary.Operand;
            }

            var names = body switch
            {
                MemberExpression { Member: var member, Expression: ParameterExpression } => new[] { member.Name },
                NewExpression { Members: not null } newExpression when newExpression.Arguments
                    .All(x => x is MemberExpression { Expression: ParameterExpression }) =>
                    newExpression.Arguments.Select(x => ((MemberExpression)x).Member.Name).ToArray(),
                _ => throw new ArgumentException(
                    "Expression should select entity members, like x => x.Title or x => new { x.Title, x.Body }.",
                    nameof(members)),
            };

            if (names.Length == 0)
            {
                throw new ArgumentException("At least one member should be selected.", nameof(members));
            }

            return names;
        }

        private string GetFullTriggerName(string triggerName)
        {
            return $"{Constants.AnnotationKey}{triggerName}";
        }
    }
}