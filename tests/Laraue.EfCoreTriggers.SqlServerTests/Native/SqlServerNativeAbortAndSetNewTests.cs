using Laraue.EfCoreTriggers.Tests;
using Laraue.EfCoreTriggers.Tests.Infrastructure;
using Laraue.EfCoreTriggers.Tests.Tests.Native.TriggerTests;
using Xunit;

namespace Laraue.EfCoreTriggers.SqlServerTests.Native
{
    [Collection(CollectionNames.SqlServer)]
    public class SqlServerNativeAbortAndSetNewTests : AbortAndSetNewTests
    {
        public SqlServerNativeAbortAndSetNewTests() : base(new ContextOptionsFactory<DynamicDbContext>()){}

        [Fact(Skip = "SQL Server has no BEFORE triggers")]
        public override void SetNewTrigger_ShouldChangeInsertedRow_WhenBeforeInsert()
        {
        }

        [Fact(Skip = "SQL Server has no BEFORE triggers")]
        public override void SetNewTrigger_ShouldChangeUpdatedRow_WhenBeforeUpdate()
        {
        }
    }
}
