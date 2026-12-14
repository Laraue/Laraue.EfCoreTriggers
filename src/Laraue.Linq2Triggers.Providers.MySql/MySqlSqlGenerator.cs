using Laraue.Linq2Triggers.Core.SqlGeneration;
using Laraue.Linq2Triggers.Core.Visitors.ExpressionVisitors;

namespace Laraue.Linq2Triggers.Providers.MySql;

/// <inheritdoc />
public sealed class MySqlSqlGenerator : SqlGenerator
{
    /// <inheritdoc />
    public MySqlSqlGenerator(
        IDbSchemaRetriever adapter,
        SqlTypeMappings sqlTypeMappings,
        VisitingInfo visitingInfo)
        : base(adapter, sqlTypeMappings, visitingInfo)
    {
    }

    /// <inheritdoc />
    public override char GetDelimiter()
    {
        return '`';
    }

    /// <summary>
    /// A backslash is an escape character in MySQL string literals.
    /// </summary>
    protected override string EscapeString(string source)
    {
        return base.EscapeString(source.Replace("\\", "\\\\"));
    }
}
