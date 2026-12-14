using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Unit;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlLiteTests.Unit
{
    [Collection(CollectionNames.Sqlite)]
    public class SqlLiteUnitAbortAndSetNewTests : UnitAbortAndSetNewTests
    {
        public SqlLiteUnitAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>())
        {
        }

        protected override string ExpectedAbortSql =>
            "CREATE TRIGGER LC_TRIGGER_AFTER_UPDATE_SOURCEENTITY\r\n"
            + "AFTER UPDATE ON \"SourceEntities\"\r\n"
            + "FOR EACH ROW\r\n"
            + "WHEN \r\n"
            + "  \r\n"
            + "  NEW.\"IntValue\" < OLD.\"IntValue\"\r\n"
            + "BEGIN\r\n"
            + "  SELECT RAISE(ABORT, 'Value can''t decrease');\r\n"
            + "END;";

        protected override string ExpectedSetNewOnInsertSql => null;

        protected override string ExpectedSetNewOnUpdateSql => null;
    }
}
