using System;
using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.TriggerBuilders.Actions;
using Laraue.Linq2Triggers.Core.Visitors.TriggerVisitors;

namespace Laraue.Linq2Triggers.Providers.SqlServer;

/// <inheritdoc />
public sealed class SqlServerTriggerSetNewActionVisitor : ITriggerActionVisitor<TriggerSetNewAction>
{
    /// <inheritdoc />
    public SqlBuilder Visit(TriggerSetNewAction triggerAction, VisitedMembers visitedMembers)
    {
        throw new NotSupportedException("SetNew is not supported for SqlServer: SQL Server has no BEFORE triggers.");
    }
}
