using System;
using System.Collections.Generic;
using System.Linq;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders
{
    /// <summary>
    /// Restricts the update trigger to the specific entity members. Wraps the configured trigger,
    /// so the trigger itself knows nothing about the restriction.
    /// </summary>
    public sealed class UpdateOfTrigger : IUpdateOfTrigger
    {
        private readonly ITrigger _trigger;

        /// <inheritdoc />
        public IList<TriggerActionsGroup> Actions => _trigger.Actions;

        /// <inheritdoc />
        public TriggerEvent TriggerEvent => _trigger.TriggerEvent;

        /// <inheritdoc />
        public TriggerTime TriggerTime => _trigger.TriggerTime;

        /// <inheritdoc />
        public Type TriggerEntityType => _trigger.TriggerEntityType;

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public IReadOnlyList<string> UpdateOfMemberNames { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="UpdateOfTrigger"/>.
        /// </summary>
        /// <param name="trigger">The update trigger to restrict.</param>
        /// <param name="updateOfMemberNames">Names of the members the trigger is restricted to.</param>
        /// <param name="isNameSetExplicitly">
        /// When true the name of the passed trigger is kept as is,
        /// otherwise the name is generated taking the members into account.
        /// </param>
        public UpdateOfTrigger(
            ITrigger trigger,
            IReadOnlyList<string> updateOfMemberNames,
            bool isNameSetExplicitly)
        {
            if (trigger.TriggerEvent != TriggerEvent.Update)
            {
                throw new ArgumentException("Members can be specified only for update triggers.", nameof(trigger));
            }

            if (updateOfMemberNames.Count == 0)
            {
                throw new ArgumentException("At least one member should be passed.", nameof(updateOfMemberNames));
            }

            _trigger = trigger;
            UpdateOfMemberNames = updateOfMemberNames;
            Name = isNameSetExplicitly ? trigger.Name : GetName(trigger, updateOfMemberNames);
        }

        private static string GetName(ITrigger trigger, IReadOnlyList<string> memberNames)
        {
            var triggerName = Constants.GetTriggerNameWithMembers is { } getName
                ? getName(trigger.TriggerTime, trigger.TriggerEvent, trigger.TriggerEntityType, memberNames)
                : AppendMembersToName(
                    Constants.GetTriggerName(trigger.TriggerTime, trigger.TriggerEvent, trigger.TriggerEntityType),
                    memberNames);

            return $"{Constants.AnnotationKey}{triggerName}";
        }

        /// <summary>
        /// The members list is represented by its hash: the name length does not depend on the list size
        /// (databases limit identifiers and silently truncate longer names) and different lists
        /// can not get the same name.
        /// </summary>
        private static string AppendMembersToName(string triggerName, IReadOnlyList<string> memberNames)
        {
            // FNV-1a, string.GetHashCode is randomized between runs and would break migrations.
            // Invariant upper case: the current culture would change the name on some machines (tr-TR: i -> İ).
            var hash = 2166136261u;
            foreach (var c in string.Join("_", memberNames).ToUpperInvariant())
            {
                hash = (hash ^ c) * 16777619u;
            }

            return $"{triggerName}_OF_{hash:X8}";
        }
    }
}
