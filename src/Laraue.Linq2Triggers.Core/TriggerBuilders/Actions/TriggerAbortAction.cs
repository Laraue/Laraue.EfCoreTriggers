using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// Aborts the statement that fired the trigger with an error.
    /// </summary>
    public sealed class TriggerAbortAction : ITriggerAction
    {
        /// <summary>
        /// Error message returned to the client.
        /// </summary>
        public readonly string Message;

        /// <summary>
        /// Initializes a new instance of <see cref="TriggerAbortAction"/>.
        /// </summary>
        /// <param name="message"></param>
        public TriggerAbortAction(string message)
        {
            Message = message;
        }
    }
}
