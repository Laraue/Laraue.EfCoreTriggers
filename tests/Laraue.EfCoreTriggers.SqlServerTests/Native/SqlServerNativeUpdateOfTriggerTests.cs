using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Native
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerNativeUpdateOfTriggerTests : UpdateOfTests
    {
        public SqlServerNativeUpdateOfTriggerTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}

        [Fact(Skip = "SQL Server has no BEFORE triggers")]
        public override void BeforeUpdateOfTrigger_ShouldInsertDataInNewTable_WhenListedColumnUpdated()
        {
        }
    }
}
