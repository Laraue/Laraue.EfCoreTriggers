using System;
using System.Collections.Generic;
using System.Linq;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;
using ITrigger = Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions.ITrigger;

namespace Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors
{
    /// <inheritdoc />
    public abstract class BaseTriggerVisitor : ITriggerVisitor
    {
        /// <summary>
        /// When the trigger can be fired in the current SQL provider.
        /// </summary>
        protected virtual IEnumerable<TriggerTime> AvailableTriggerTimes { get; } = new[]
        {
            TriggerTime.After,
            TriggerTime.Before, 
            TriggerTime.InsteadOf
        };
    
        /// <summary>
        /// How named each of <see cref="TriggerTime"/> in the current SQL provider.
        /// </summary>
        private Dictionary<TriggerTime, string> TriggerTimeNames { get; } = new()
        {
            [TriggerTime.After] = "AFTER",
            [TriggerTime.Before] = "BEFORE",
            [TriggerTime.InsteadOf] = "INSTEAD OF",
        };

        /// <summary>
        /// Return name for the passed <see cref="TriggerTime"/>.
        /// </summary>
        /// <param name="triggerTime"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        protected string GetTriggerTimeName(TriggerTime triggerTime)
        {
            if (!AvailableTriggerTimes.Contains(triggerTime) ||
                !TriggerTimeNames.TryGetValue(triggerTime, out var triggerTypeName))
            {
                throw new NotSupportedException($"Trigger time {triggerTime} is not supported for {GetType()}.");
            }

            return triggerTypeName;
        }

        /// <summary>
        /// Returns the trigger event as it is written in CREATE TRIGGER statements,
        /// like <c>UPDATE</c> or <c>UPDATE OF "Title", "Body"</c>.
        /// </summary>
        protected static string GetTriggerEventSql(ITrigger trigger, ISqlGenerator sqlGenerator)
        {
            var eventName = trigger.TriggerEvent.ToString().ToUpper();

            if (trigger is not IUpdateOfTrigger updateOfTrigger)
            {
                return eventName;
            }

            var columns = updateOfTrigger.UpdateOfMemberNames
                .Select(name => sqlGenerator.GetColumnSql(trigger.TriggerEntityType, name, ArgumentType.None));

            return $"{eventName} OF {string.Join(", ", columns)}";
        }

        /// <inheritdoc />
        public abstract string GenerateCreateTriggerSql(ITrigger trigger);

        /// <inheritdoc />
        public abstract string GenerateDeleteTriggerSql(string triggerName, ITriggerEntityType entityType);
    }
}