using System;
using System.Collections.Generic;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions
{
    /// <summary>
    /// One of the database triggers.
    /// </summary>
    public interface ITrigger
    {
        /// <summary>
        /// What should be happened when trigger fires.
        /// </summary>
        IList<TriggerActionsGroup> Actions { get; }
        
        /// <summary>
        /// The action when the trigger should be fired.
        /// </summary>
        TriggerEvent TriggerEvent { get; }
        
        /// <summary>
        /// The moment to fire trigger.
        /// </summary>
        TriggerTime TriggerTime { get; }

        /// <summary>
        /// Names of the entity members the update trigger is restricted to.
        /// Empty when the trigger should fire on any update.
        /// </summary>
        IReadOnlyList<string> UpdateOfMemberNames { get; }

        /// <summary>
        /// Entity CLR type the trigger belongs to.
        /// </summary>
        Type TriggerEntityType { get; }

        /// <summary>
        /// Trigger name.
        /// </summary>
        string Name { get; }
    }
}