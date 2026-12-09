using System;
using System.Collections.Generic;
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
        public IReadOnlyList<string> UpdateOfMemberNames { get; }

        /// <inheritdoc />
        public Type TriggerEntityType => typeof(TTriggerEntity);

        /// <inheritdoc />
        public IList<TriggerActionsGroup> Actions { get; } = new List<TriggerActionsGroup>();

        /// <inheritdoc />
        public string Name { get; private set; }

        /// <summary>
        /// Initializes a new instance of <see cref="Trigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        /// <param name="triggerTime"></param>
        public Trigger(TriggerEvent triggerEvent, TriggerTime triggerTime)
            : this(triggerEvent, triggerTime, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Trigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        /// <param name="triggerTime"></param>
        /// <param name="updateOfMemberNames">
        /// Restricts the update trigger to changes of these members. Null or empty means any update.
        /// </param>
        public Trigger(
            TriggerEvent triggerEvent,
            TriggerTime triggerTime,
            IReadOnlyList<string>? updateOfMemberNames)
        {
            if (updateOfMemberNames is { Count: > 0 } && triggerEvent != TriggerEvent.Update)
            {
                throw new ArgumentException(
                    "Members can be specified only for update triggers.",
                    nameof(updateOfMemberNames));
            }

            TriggerTime = triggerTime;
            TriggerEvent = triggerEvent;
            UpdateOfMemberNames = updateOfMemberNames ?? Array.Empty<string>();

            string triggerName;

            if (UpdateOfMemberNames.Count == 0)
            {
                triggerName = Constants.GetTriggerName(triggerTime, triggerEvent, typeof(TTriggerEntity));
            }
            else if (Constants.GetTriggerNameWithMembers is { } getName)
            {
                triggerName = getName(triggerTime, triggerEvent, typeof(TTriggerEntity), UpdateOfMemberNames);
            }
            else
            {
                triggerName = AppendMembersToName(
                    Constants.GetTriggerName(triggerTime, triggerEvent, typeof(TTriggerEntity)),
                    UpdateOfMemberNames);
            }

            Name = GetFullTriggerName(triggerName);
        }
        
        /// <summary>
        /// Sets the trigger name. The full name will consist of concatenation of 
        /// <see cref="Constants.AnnotationKey"/> and this string.
        /// </summary>
        public Trigger<TTriggerEntity, TTriggerEntityRefs> SetTriggerName(string name)
        {
            Name = GetFullTriggerName(name);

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

        private string GetFullTriggerName(string triggerName)
        {
            return $"{Constants.AnnotationKey}{triggerName}";
        }
    }
}