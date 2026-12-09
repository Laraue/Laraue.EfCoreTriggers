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

            var triggerName = Constants.GetTriggerName(triggerTime, triggerEvent, typeof(TTriggerEntity));

            if (UpdateOfMemberNames.Count > 0)
            {
                triggerName = AppendMembersToName(triggerName, UpdateOfMemberNames);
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
        /// Databases limit identifiers length (63 bytes in PostgreSQL) and silently truncate longer names,
        /// so with a long members list two triggers could get the same name. In that case
        /// the name is shortened and a stable hash of the whole list is added to keep it unique.
        /// </summary>
        private static string AppendMembersToName(string triggerName, IReadOnlyList<string> memberNames)
        {
            const int maxNameLength = 63;
            const int hashLength = 8;

            var members = string.Join("_", memberNames).ToUpper();
            var fullName = $"{triggerName}_OF_{members}";

            if (Constants.AnnotationKey.Length + fullName.Length <= maxNameLength)
            {
                return fullName;
            }

            // FNV-1a, string.GetHashCode is randomized between runs and would break migrations.
            var hash = 2166136261u;
            foreach (var c in members)
            {
                hash = (hash ^ c) * 16777619u;
            }

            var suffix = $"_{hash:X8}";
            var maxPrefixLength = maxNameLength - Constants.AnnotationKey.Length - suffix.Length;

            var prefix = fullName.Length > maxPrefixLength ? fullName.Substring(0, maxPrefixLength) : fullName;

            return prefix + suffix;
        }

        private string GetFullTriggerName(string triggerName)
        {
            return $"{Constants.AnnotationKey}{triggerName}";
        }
    }
}