using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Unit
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerUnitAbortAndSetNewTests : UnitAbortAndSetNewTests
    {
        public SqlServerUnitAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAbortSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY ON \"SourceEntities\" AFTER Update AS\r\n"
            + "BEGIN\r\n"
            + "  DECLARE @NewIntValue INT, @OldIntValue INT\r\n"
            + "  DECLARE InsertedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Inserted\r\n"
            + "  OPEN InsertedSourceEntityCursor\r\n"
            + "  DECLARE DeletedSourceEntityCursor CURSOR LOCAL FOR SELECT IntValue FROM Deleted\r\n"
            + "  OPEN DeletedSourceEntityCursor\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  FETCH NEXT FROM DeletedSourceEntityCursor INTO @OldIntValue\r\n"
            + "  WHILE @@FETCH_STATUS = 0\r\n"
            + "  BEGIN\r\n"
            + "    IF (@NewIntValue < @OldIntValue)\r\n"
            + "    THROW 50000, N'Value can''t decrease', 1;\r\n"
            + "  FETCH NEXT FROM InsertedSourceEntityCursor INTO @NewIntValue\r\n"
            + "  FETCH NEXT FROM DeletedSourceEntityCursor INTO @OldIntValue\r\n"
            + "  END\r\n"
            + "  CLOSE InsertedSourceEntityCursor DEALLOCATE InsertedSourceEntityCursor\r\n"
            + "  CLOSE DeletedSourceEntityCursor DEALLOCATE DeletedSourceEntityCursor\r\n"
            + "END";

        protected override string ExpectedSetNewOnInsertSql => null;

        protected override string ExpectedSetNewOnUpdateSql => null;
    }
}
