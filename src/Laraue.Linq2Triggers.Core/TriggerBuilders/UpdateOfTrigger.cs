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
            var triggerName = Constants.GetTriggerNameWithMembers(
                trigger.TriggerTime,
                trigger.TriggerEvent,
                trigger.TriggerEntityType,
                memberNames);

            return $"{Constants.AnnotationKey}{triggerName}";
        }
    }
}
