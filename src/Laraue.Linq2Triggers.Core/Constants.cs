using System;
using System.Collections.Generic;
using Laraue.Linq2Triggers.Core.TriggerBuilders;

namespace Laraue.Linq2Triggers.Core
{
    /// <summary>
    /// Library constants
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// All triggers names starts with this key. Acronym from laraue core trigger.
        /// Note: if triggers already created with one prefix, it's changing will be
        /// a problem, because this prefix is used to find trigger annotations
        /// while migrations generating.
        /// The best way will be to generate a new migrations, manually fix they name
        /// to start from the new <see cref="AnnotationKey"/>, only then change the value.
        /// </summary>
        public static string AnnotationKey { get; set; } = "LC_TRIGGER_";
        
        /// <summary>
        /// The function that is used to generate trigger names.
        /// <remarks>
        ///     Trigger name always should start with an annotation key, there is no other way to find
        ///     the trigger annotations while generating migrations besides to get all annotations with prefixes.
        /// </remarks>
        /// </summary>
        public static Func<TriggerTime, TriggerEvent, Type, string> GetTriggerName { get; set; } = GetTriggerNameInternal;

        /// <summary>
        /// The function that is used to generate names of the triggers restricted to the specific members
        /// (BeforeUpdateOf, AfterUpdateOf). Receives the member names too.
        /// When it is not set, the result of <see cref="GetTriggerName"/> is used with the suffix
        /// <c>_OF_</c> and a hash of the members list.
        /// <remarks>The same restrictions as for <see cref="GetTriggerName"/> are applied.</remarks>
        /// </summary>
        public static Func<TriggerTime, TriggerEvent, Type, IReadOnlyList<string>, string>? GetTriggerNameWithMembers { get; set; }

        private static string GetTriggerNameInternal(
            TriggerTime triggerTime,
            TriggerEvent triggerEvent,
            Type triggerEntityType)
        {
            return $"{triggerTime}_{triggerEvent}_{triggerEntityType.Name}".ToUpper();
        }
    }
}