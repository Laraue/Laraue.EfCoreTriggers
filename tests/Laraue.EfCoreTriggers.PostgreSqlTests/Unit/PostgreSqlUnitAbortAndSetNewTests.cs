using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.PostgreSqlTests.Unit
{
    [Collection(CollectionNames.PostgreSql)]
    public class PostgreSqlUnitAbortAndSetNewTests : UnitAbortAndSetNewTests
    {
        public PostgreSqlUnitAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAbortSql =>
            "CREATE FUNCTION \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" < OLD.\"IntValue\" THEN \r\n"
            + "    RAISE EXCEPTION '%', 'Value can''t decrease';\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY AFTER UPDATE\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY\"();";

        protected override string ExpectedSetNewOnInsertSql =>
            "CREATE FUNCTION \"LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  NEW.\"IntValue\" := NEW.\"IntValue\" + 1;\r\n"
            + "  NEW.\"StringField\" := 'set';\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY BEFORE INSERT\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\"();";

        protected override string ExpectedSetNewOnUpdateSql =>
            "CREATE FUNCTION \"LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY\"() RETURNS trigger as $LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY$\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF NEW.\"IntValue\" = OLD.\"IntValue\" THEN \r\n"
            + "    NEW.\"IntValue\" := OLD.\"IntValue\" + 1;\r\n"
            + "  END IF;\r\n"
            + "RETURN NEW;\r\n"
            + "END;\r\n"
            + "$LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY$ LANGUAGE plpgsql;\r\n"
            + "CREATE TRIGGER LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY BEFORE UPDATE\r\n"
            + "ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW EXECUTE PROCEDURE \"LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY\"();";
    }
}
