using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlUnitUpdateOfTriggerTests : UnitUpdateOfTriggerTests
    {
        public PostgreSqlUnitUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAfterUpdateOfOneColumnSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714\"() RETURNS trigger as $LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714$\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT NEW.\"StringField\";\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714 AFTER UPDATE OF \"StringField\"\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_567E1714\"();";

        protected override string ExpectedAfterUpdateOfSeveralColumnsSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B\"() RETURNS trigger as $LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B$\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT NEW.\"StringField\";\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B AFTER UPDATE OF \"StringField\", \"IntValue\"\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_2462591B\"();";

        protected override string ExpectedAfterUpdateOfSeveralActionsSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F\"() RETURNS trigger as $LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT NEW.\"IntValue\";\r\n"
            + "  END IF;\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT OLD.\"IntValue\";\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F AFTER UPDATE OF \"IntValue\"\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY_OF_41CCFD9F\"();";

        protected override string ExpectedBeforeUpdateOfSql =>
            "CREATE FUNCTION \"LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714\"() RETURNS trigger as $LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714$\r\n"
            + "BEGIN\r\n"
            + "  INSERT INTO \"DestinationEntities\" (\"StringField\") SELECT OLD.\"StringField\";\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714 BEFORE UPDATE OF \"StringField\"\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY_OF_567E1714\"();";
    }
}
