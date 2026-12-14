using System;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders
{
    /// <summary>
    /// The trigger that is fired after the statement.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public class AfterTrigger<TTriggerEntity, TTriggerEntityRefs> : Trigger<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : ITableRef<TTriggerEntity>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="AfterTrigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        public AfterTrigger(TriggerEvent triggerEvent)
            : base(triggerEvent, TriggerTime.After)
        {
        }
    }
}
