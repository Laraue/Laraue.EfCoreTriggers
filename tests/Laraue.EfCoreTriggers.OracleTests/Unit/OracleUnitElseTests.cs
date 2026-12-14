using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Unit
{
    [Collection(CollectionNames.Oracle)]
    public class OracleUnitElseTests : UnitElseTests
    {
        public OracleUnitElseTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedElseSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  ELSE\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "END;";

        protected override string ExpectedElseFollowedByConditionSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  ELSE\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 3;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 4;\r\n"
            + "  END IF;\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" < 5 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 5;\r\n"
            + "  END IF;\r\n"
            + "END;";

        protected override string ExpectedSetNewInElseSql =>
            "CREATE TRIGGER LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\r\n"
            + "BEFORE INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    :NEW.\"IntValue\" := 10;\r\n"
            + "  ELSE\r\n"
            + "    :NEW.\"IntValue\" := 0;\r\n"
            + "  END IF;\r\n"
            + "END;";
    }
}
