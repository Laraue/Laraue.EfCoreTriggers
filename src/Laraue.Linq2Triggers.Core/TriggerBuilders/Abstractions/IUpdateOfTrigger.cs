using System.Collections.Generic;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions
{
    /// <summary>
    /// The update trigger restricted to the specific entity members.
    /// </summary>
    public interface IUpdateOfTrigger : ITrigger
    {
        /// <summary>
        /// Names of the entity members the trigger is restricted to.
        /// </summary>
        IReadOnlyList<string> UpdateOfMemberNames { get; }
    }
}
