using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlUnitElseTests : UnitElseTests
    {
        public PostgreSqlUnitElseTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedElseSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "  ELSE\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY AFTER INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"();";

        protected override string ExpectedElseFollowedByConditionSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 1;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 2;\r\n"
            + "  ELSE\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 3;\r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 4;\r\n"
            + "  END IF;\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" < 5 THEN \r\n"
            + "    INSERT INTO \"DestinationEntities\" (\"IntValue\") SELECT 5;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_INSERT_SOURCEENTITY AFTER INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_INSERT_SOURCEENTITY\"();";

        protected override string ExpectedSetNewInElseSql =>
            "CREATE FUNCTION \"LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" > 10 THEN \r\n"
            + "    NEW.\"IntValue\" := 10;\r\n"
            + "  ELSE\r\n"
            + "    NEW.\"IntValue\" := 0;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY BEFORE INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\"();";
    }
}
