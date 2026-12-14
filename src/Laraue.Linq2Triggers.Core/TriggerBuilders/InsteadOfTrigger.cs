using System;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders
{
    /// <summary>
    /// The trigger that is fired instead of the statement.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public class InsteadOfTrigger<TTriggerEntity, TTriggerEntityRefs> : Trigger<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : ITableRef<TTriggerEntity>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="InsteadOfTrigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        public InsteadOfTrigger(TriggerEvent triggerEvent)
            : base(triggerEvent, TriggerTime.InsteadOf)
        {
        }
    }
}
