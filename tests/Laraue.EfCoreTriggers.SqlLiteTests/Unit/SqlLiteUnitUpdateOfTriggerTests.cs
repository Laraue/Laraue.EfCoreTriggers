using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Unit
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteUnitUpdateOfTriggerTests : UnitUpdateOfTriggerTests
    {
        public SqlLiteUnitUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAfterUpdateOfOneColumnSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714\r\n"
            + "AFTER UPDATE OF \"StringField\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT NEW.\"StringField\";\r\n"
            + "END;";

        protected override string ExpectedAfterUpdateOfSeveralColumnsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B\r\n"
            + "AFTER UPDATE OF \"StringField\", \"IntValue\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT NEW.\"StringField\";\r\n"
            + "END;";

        protected override string ExpectedAfterUpdateOfSeveralActionsSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F_0\r\n"
            + "AFTER UPDATE OF \"IntValue\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT OLD.\"IntValue\";\r\n"
            + "END;CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F_1\r\n"
            + "AFTER UPDATE OF \"IntValue\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NEW.\"IntValue\" > 10\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT NEW.\"IntValue\";\r\n"
            + "END;";

        protected override string ExpectedBeforeUpdateOfSql =>
            "CREATE TRIGGER LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714\r\n"
            + "BEFORE UPDATE OF \"StringField\" ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT OLD.\"StringField\";\r\n"
            + "END;";
    }
}
