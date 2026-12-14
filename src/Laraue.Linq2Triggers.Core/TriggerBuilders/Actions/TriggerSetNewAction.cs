using System.Linq.Expressions;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Abstractions;

namespace Laraue.Linq2Triggers.Core.TriggerBuilders.Actions
{
    /// <summary>
    /// Changes values of the row that is being inserted or updated. BEFORE triggers only.
    /// </summary>
    public sealed class TriggerSetNewAction : ITriggerAction
    {
        /// <summary>
        /// Expression with the new values,
        /// e.g. tableRefs => new Entity { Version = tableRefs.Old.Version + 1 }
        /// </summary>
        public readonly LambdaExpression SetExpression;

        /// <summary>
        /// Initializes a new instance of <see cref="TriggerSetNewAction"/>.
        /// </summary>
        /// <param name="setExpression"></param>
        public TriggerSetNewAction(LambdaExpression setExpression)
        {
            SetExpression = setExpression;
        }
    }
}
