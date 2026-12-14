using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlUnitActionConditionsTests : UnitActionConditionsTests
    {
        public PostgreSqlUnitActionConditionsTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedSeparateConditionsSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  END IF;\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" < 5 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY AFTER INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"();";

        protected override string ExpectedSeveralConditionsOneActionSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 AND NEW.\"IntValue\" < 20 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY AFTER INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"();";

        protected override string ExpectedOneConditionSeveralActionsSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY AFTER INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"();";
    }
}
