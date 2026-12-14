using System;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.MySql;

/// <inheritdoc />
public sealed class MySqlTriggerAbortActionVisitor : TriggerAbortActionVisitor
{
    private const int MaxMessageLength = 128;

    /// <inheritdoc />
    protected override string GetAbortSql(string message)
    {
        // MESSAGE_TEXT is limited to 128 characters.
        if (message.Length > MaxMessageLength)
        {
            throw new ArgumentException(
                $"MySQL allows an error message of up to {MaxMessageLength} characters, but the message has {message.Length}.",
                nameof(message));
        }

        return $"SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = {QuoteLiteral(message.Replace("\\", "\\\\"))};";
    }
}
