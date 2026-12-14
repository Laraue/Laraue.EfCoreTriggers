using System;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.TableRefs;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders
{
    /// <summary>
    /// The trigger that is fired before an insert or an update, its actions can change the NEW row.
    /// </summary>
    /// <typeparam name="TTriggerEntity">Type of the triggered entity.</typeparam>
    /// <typeparam name="TTriggerEntityRefs">Type of table references available in the current trigger.</typeparam>
    public class BeforeTrigger<TTriggerEntity, TTriggerEntityRefs> : Trigger<TTriggerEntity, TTriggerEntityRefs>
        where TTriggerEntity : class
        where TTriggerEntityRefs : INewTableRef<TTriggerEntity>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="BeforeTrigger{TTriggerEntity,TTriggerEntityRefs}"/>.
        /// </summary>
        /// <param name="triggerEvent"></param>
        public BeforeTrigger(TriggerEvent triggerEvent)
            : base(triggerEvent, TriggerTime.Before)
        {
        }

        /// <inheritdoc />
        public new BeforeTrigger<TTriggerEntity, TTriggerEntityRefs> SetTriggerName(string name)
        {
            base.SetTriggerName(name);

            return this;
        }

        /// <summary>
        /// Creates a new triggers action group. Each action group represents the separated trigger.
        /// </summary>
        /// <param name="triggerAction"></param>
        /// <returns></returns>
        public BeforeTrigger<TTriggerEntity, TTriggerEntityRefs> Action(
            Action<BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs>> triggerAction)
        {
            var action = new BeforeActionsGroup<TTriggerEntity, TTriggerEntityRefs>();

            triggerAction(action);

            AddActionsGroup(action);

            return this;
        }
    }
}
