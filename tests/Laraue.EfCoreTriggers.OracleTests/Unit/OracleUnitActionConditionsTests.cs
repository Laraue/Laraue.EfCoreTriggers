using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Unit
{
    [Collection(CollectionNames.Oracle)]
    public class OracleUnitActionConditionsTests : UnitActionConditionsTests
    {
        public OracleUnitActionConditionsTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedSeparateConditionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  END IF;\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" < 5 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "END;";

        protected override string ExpectedSeveralConditionsOneActionSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 AND :NEW.\"IntValue\" < 20 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  END IF;\r\n"
            + "END;";

        protected override string ExpectedOneConditionSeveralActionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\r\n"
            + "AFTER INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "END;";
    }
}
