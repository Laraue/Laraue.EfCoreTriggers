using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.OracleTests.Unit
{
    [Collection(CollectionNames.Oracle)]
    public class OracleUnitAbortAndSetNewTests : UnitAbortAndSetNewTests
    {
        public OracleUnitAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAbortSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY\r\n"
            + "AFTER UPDATE ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" < :OLD.\"IntValue\" THEN \r\n"
            + "    RAISE_APPLICATION_ERROR(-20000, N'Value can''t decrease');\r\n"
            + "  END IF;\r\n"
            + "END;";

        protected override string ExpectedSetNewOnInsertSql =>
            "CREATE TRIGGER LC_TRIGGER_BEFORE_INSERT_SOURCEENTITY\r\n"
            + "BEFORE INSERT ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  :NEW.\"IntValue\" := :NEW.\"IntValue\" + 1;\r\n"
            + "  :NEW.\"StringField\" := N'set';\r\n"
            + "END;";

        protected override string ExpectedSetNewOnUpdateSql =>
            "CREATE TRIGGER LC_TRIGGER_BEFORE_UPDATE_SOURCEENTITY\r\n"
            + "BEFORE UPDATE ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "BEGIN\r\n"
            + "  \r\n"
            + "  IF :NEW.\"IntValue\" = :OLD.\"IntValue\" THEN \r\n"
            + "    :NEW.\"IntValue\" := :OLD.\"IntValue\" + 1;\r\n"
            + "  END IF;\r\n"
            + "END;";
    }
}
