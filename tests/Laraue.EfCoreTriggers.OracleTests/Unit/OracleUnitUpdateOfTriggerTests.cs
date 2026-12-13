using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Unit
{
    [Collection(CollectionNames.Oracle)]
    public class OracleUnitUpdateOfTriggerTests : UnitUpdateOfTriggerTests
    {
        public OracleUnitUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAfterUpdateOfOneColumnSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714\r\n"
            + "AFTER UPDATE OF \"StringField\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT :NEW.\"StringField\";\r\n"
            + "END;";

        protected override string ExpectedAfterUpdateOfSeveralColumnsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B\r\n"
            + "AFTER UPDATE OF \"StringField\", \"IntValue\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT :NEW.\"StringField\";\r\n"
            + "END;";

        protected override string ExpectedAfterUpdateOfSeveralActionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F\r\n"
            + "AFTER UPDATE OF \"IntValue\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT :NEW.\"IntValue\";\r\n"
            + "  END IF;\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT :OLD.\"IntValue\";\r\n"
            + "END;";

        protected override string ExpectedBeforeUpdateOfSql =>
            "CREATE TRIGGER LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714\r\n"
            + "BEFORE UPDATE OF \"StringField\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT :OLD.\"StringField\";\r\n"
            + "END;";
    }
}
