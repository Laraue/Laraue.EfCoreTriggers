using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Unit
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerUnitUpdateOfTriggerTests : UnitUpdateOfTriggerTests
    {
        public SqlServerUnitUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAfterUpdateOfOneColumnSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714 ON \"SourceEntities\" AFTER Update AS\r\n"
            + "BEGIN\r\n"
            + "  IF NOT (UPDATE(\"StringField\")) RETURN;\r\n"
            + "  DECLARE @NewStringField NVARCHAR(MAX)\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT StringField FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewStringField\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT @NewStringField;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewStringField\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "END";

        protected override string ExpectedAfterUpdateOfSeveralColumnsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B ON \"SourceEntities\" AFTER Update AS\r\n"
            + "BEGIN\r\n"
            + "  IF NOT (UPDATE(\"StringField\") OR UPDATE(\"IntValue\")) RETURN;\r\n"
            + "  DECLARE @NewStringField NVARCHAR(MAX)\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT StringField FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewStringField\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT @NewStringField;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewStringField\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "END";

        protected override string ExpectedAfterUpdateOfSeveralActionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F ON \"SourceEntities\" AFTER Update AS\r\n"
            + "BEGIN\r\n"
            + "  IF NOT (UPDATE(\"IntValue\")) RETURN;\r\n"
            + "  DECLARE @NewIntValue INT, @OldIntValue INT\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  DECLARE DeletedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Deleted\r\n"
            + "  OPEN DeletedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  FETCH NEXT FROM DeletedSourceEntityCursor INTO @OldIntValue\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    IF (@NewIntValue > 10)\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT @NewIntValue;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT @OldIntValue;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  FETCH NEXT FROM DeletedSourceEntityCursor INTO @OldIntValue\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "  CLOSE DeletedSourceEntityCursor DEALLOCATE DeletedSourceEntityCursor\r\n"
            + "END";

        // SQL Server has no BEFORE triggers.
        protected override string ExpectedBeforeUpdateOfSql => null;
    }
}
