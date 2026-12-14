using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Unit
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteUnitElseTests : UnitElseTests
    {
        public SqlLiteUnitElseTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedElseSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY_0\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NOT COALESCE(NEW.\"IntValue\" > 10, 0)\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "END;CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY_1\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NEW.\"IntValue\" > 10\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "END;";

        protected override string ExpectedElseFollowedByConditionSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY_0\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NEW.\"IntValue\" < 5\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 5;\r\n"
            + "END;CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY_1\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NOT COALESCE(NEW.\"IntValue\" > 10, 0)\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 3;\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 4;\r\n"
            + "END;CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY_2\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NEW.\"IntValue\" > 10\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "END;";

        protected override string ExpectedSetNewInElseSql => null;
    }
}
