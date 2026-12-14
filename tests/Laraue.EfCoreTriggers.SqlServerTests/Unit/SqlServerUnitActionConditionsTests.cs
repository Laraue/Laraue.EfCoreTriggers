using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Unit
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerUnitActionConditionsTests : UnitActionConditionsTests
    {
        public SqlServerUnitActionConditionsTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedSeparateConditionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY ON \"SourceEntities\" AFTER Insert AS\r\n"
            + "BEGIN\r\n"
            + "  DECLARE @NewIntValue INT\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    IF (@NewIntValue > 10)\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "    IF (@NewIntValue < 5)\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "END";

        protected override string ExpectedSeveralConditionsOneActionSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY ON \"SourceEntities\" AFTER Insert AS\r\n"
            + "BEGIN\r\n"
            + "  DECLARE @NewIntValue INT\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    IF (@NewIntValue > 10 AND @NewIntValue < 20)\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "END";

        protected override string ExpectedOneConditionSeveralActionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY ON \"SourceEntities\" AFTER Insert AS\r\n"
            + "BEGIN\r\n"
            + "  DECLARE @NewIntValue INT\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    IF (@NewIntValue > 10)\r\n"
            + "    BEGIN\r\n"
            + "      INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "      INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "    END\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "END";
    }
}
